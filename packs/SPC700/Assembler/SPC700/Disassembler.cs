using System;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class SPC700
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(byte opcode)
        {
            int index = OpcodeTable[opcode];
            return index == 0xFF ? -1 : index;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegs(byte[] execRAM, int offset, int index, ICacheEntry* icache)
        {
            if (execRAM == null || icache == null || (uint)offset >= (uint)execRAM.Length) return -1;
            if ((uint)index >= 66u) return -1;
            DecodeEntry* entry;
            entry = DecodeTablePointer + execRAM[offset];
            int width = entry->Width;
            if (width == 0 || offset > execRAM.Length - width) return -1;
            icache->Index = (byte)index;
            icache->Form = entry->Form;
            icache->Width = (byte)width;
            icache->Raw32 = 0;
            icache->Reg0 = icache->Reg1 = icache->Reg2 = icache->Reg3 = 0;
            uint raw = execRAM[offset];
            if (width > 1) raw |= (uint)execRAM[offset + 1] << 8;
            if (width > 2) raw |= (uint)execRAM[offset + 2] << 16;
            if (width > 3) raw |= (uint)execRAM[offset + 3] << 24;
            icache->Raw32 = raw;
            int count = entry->Count;
            if (count != 0)
            {
                fixed (byte* ram = execRAM)
                {
                    byte* op = ram + offset;
                    uint bits = op[0];
                    if (width > 1) bits |= (uint)op[1] << 8;
                    if (width > 2) bits |= (uint)op[2] << 16;
                    if (width > 3) bits |= (uint)op[3] << 24;
                    icache->Reg0 = (bits >> entry->Shift0) & entry->Mask0;
                    if (count > 1) icache->Reg1 = (bits >> entry->Shift1) & entry->Mask1;
                    if (count > 2) icache->Reg2 = (bits >> entry->Shift2) & entry->Mask2;
                    if (count > 3) icache->Reg3 = (bits >> entry->Shift3) & entry->Mask3;
                }
            }
            return count;
        }

        public static string Disassemble(byte[] data, int offset)
        {
            if (data == null || (uint)offset >= (uint)data.Length) return "illegal";
            byte opcode = data[offset];
            int index = OpcodeTable[opcode];
            if (index == 0xFF) return "illegal $" + opcode.ToString("x2");
            AssemblyForm entry = Instructions[index].Syntaxes[FormTable[opcode]];
            if (offset > data.Length - entry.Length) return "truncated $" + data[offset].ToString("x2");
            string syntax = entry.Syntax;
            for (int i = 0; i < entry.RegisterCount; i++)
            {
                string field = entry.RegOrder[i];
                int shift = (int)entry.RegShiftAmount[i];
                int position = offset + (shift >> 3);
                int bits = 8 - (shift & 7);
                uint value = (uint)data[position] >> (shift & 7);
                uint mask = entry.RegMask[i];
                while ((mask >> bits) != 0) { value |= (uint)data[++position] << bits; bits += 8; }
                value &= mask;
                string operand;
                int width = entry.FieldSize[i];
                if (field == "offset8")
                {
                    int relative = unchecked((sbyte)value);
                    operand = relative < 0 ? "-$" + (-relative).ToString("X2") : "+$" + relative.ToString("X2");
                }
                else if (field == "bit" || field == "BITSEL") operand = value.ToString();
                else operand = "$" + value.ToString(width > 8 ? "X4" : "X2");
                syntax = syntax.Replace(field, operand, StringComparison.Ordinal);
            }
            return syntax.ToLowerInvariant();
        }
    }
}
