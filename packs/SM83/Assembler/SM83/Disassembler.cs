using System;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class SM83
    {
        // Streaming CPU fetch: select the existing assembly layout once, before
        // reading operands through the emulated bus (which may cross a bank).
        public static int Fetch(byte opcode, byte extension, out DecodeEntry layout)
        {
            bool prefixed = opcode == 0xCB;
            int index = prefixed ? CBOpcodeTable[extension] : OpcodeTable[opcode];
            layout = prefixed ? CBDecodeTable[extension] : DecodeTable[opcode];
            return index == 0xFF ? -1 : index;
        }

        public static void FetchRegs(uint bits, int index, in DecodeEntry layout, out ICacheEntry instruction)
        {
            instruction = new ICacheEntry
            {
                Index = (byte)index,
                Form = layout.Form,
                Width = layout.Width,
                Raw32 = bits,
                Reg0 = (bits >> layout.Shift0) & layout.Mask0,
                Reg1 = (bits >> layout.Shift1) & layout.Mask1,
                Reg2 = (bits >> layout.Shift2) & layout.Mask2,
                Reg3 = (bits >> layout.Shift3) & layout.Mask3
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(byte[] execRAM, int offset)
        {
            if (execRAM == null || (uint)offset >= (uint)execRAM.Length) return -1;
            byte opcode = execRAM[offset];
            if (opcode == 0xCB)
            {
                if (offset + 1 >= execRAM.Length) return -1;
                return CBOpcodeTable[execRAM[offset + 1]];
            }
            int index = OpcodeTable[opcode];
            return index == 0xFF ? -1 : index;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegs(byte[] execRAM, int offset, int index, ICacheEntry* icache)
        {
            if (execRAM == null || icache == null || (uint)offset >= (uint)execRAM.Length) return -1;
            if ((uint)index >= 44u) return -1;
            DecodeEntry* entry;
            if (execRAM[offset] == 0xCB)
            {
                if (offset + 1 >= execRAM.Length) return -1;
                entry = CBDecodeTablePointer + execRAM[offset + 1];
            }
            else entry = DecodeTablePointer + execRAM[offset];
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
            int index, form;
            if (opcode == 0xCB)
            {
                if (offset + 1 >= data.Length) return "truncated $cb";
                byte ext = data[offset + 1];
                index = CBOpcodeTable[ext];
                form = CBFormTable[ext];
            }
            else
            {
                index = OpcodeTable[opcode];
                form = FormTable[opcode];
            }
            if (index == 0xFF) return "illegal $" + opcode.ToString("x2");
            AssemblyForm entry = Instructions[index].Syntaxes[form];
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
                switch (field)
                {
                    case "R8REG": case "DREG": case "SREG": operand = ByteRegisters[(int)value]; break;
                    case "PAIR": operand = WordRegisters[(int)value]; break;
                    case "STACK": operand = StackRegisters[(int)value]; break;
                    case "COND": operand = Conditions[(int)value]; break;
                    case "BITSEL": operand = value.ToString(); break;
                    case "VEC": operand = (value * 8).ToString("X2") + "h"; break;
                    case "r8":
                        int relative = unchecked((sbyte)value);
                        operand = relative < 0 ? "-$" + (-relative).ToString("X2") : "+$" + relative.ToString("X2");
                        break;
                    default: operand = "$" + value.ToString(entry.RegMask[i] == 0xFFFFu ? "X4" : "X2"); break;
                }
                syntax = syntax.Replace(field, operand, StringComparison.Ordinal);
            }
            return syntax.ToLowerInvariant();
        }
    }
}
