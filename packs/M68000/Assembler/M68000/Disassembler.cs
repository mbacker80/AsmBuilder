using System;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class M68000
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(ushort opcode, out DecodeEntry layout)
        {
            int index = OpcodeTable[opcode >> 8][opcode & 255];
            layout = DecodeTable[opcode >> 8][opcode & 255];
            return index == 0xFF ? -1 : index;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void FetchRegs(UInt128 bits, int index, in DecodeEntry layout, out ICacheEntry instruction)
        {
            instruction = new ICacheEntry
            {
                Index = (byte)index,
                Form = layout.Form,
                Width = layout.Width,
                Cycles = layout.Cycles,
                Raw128 = bits,
                Reg0 = (uint)((bits >> layout.Shift0) & layout.Mask0),
                Reg1 = (uint)((bits >> layout.Shift1) & layout.Mask1),
                Reg2 = (uint)((bits >> layout.Shift2) & layout.Mask2),
                Reg3 = (uint)((bits >> layout.Shift3) & layout.Mask3)
            };
        }

        public static string Disassemble(byte[] data, int offset)
        {
            if (data == null || offset < 0 || offset > data.Length - 2)
                return "illegal";

            ushort opcode = (ushort)((data[offset] << 8) | data[offset + 1]);
            int index = Fetch(opcode, out DecodeEntry layout);
            if (index < 0)
                return "illegal $" + opcode.ToString("X4");
            if (offset > data.Length - layout.Width)
                return "truncated $" + opcode.ToString("X4");

            UInt128 bits = 0;
            for (int i = 0; i < layout.Width; i++)
                bits = (bits << 8) | data[offset + i];
            AssemblyForm entry = Instructions[index].Syntaxes[FormTable[opcode >> 8][opcode & 255]];
            string syntax = entry.Syntax;
            for (int i = 0; i < entry.RegisterCount; i++)
            {
                uint value = (uint)((bits >> (int)entry.RegShiftAmount[i]) & entry.RegMask[i]);
                string operand;
                switch (entry.Fields[i])
                {
                    case "DREG":
                        operand = DataRegisters[value];
                        break;
                    case "AREG":
                        operand = AddressRegisters[value];
                        break;
                    case "INDEXREG":
                        operand = IndexRegisters[value];
                        break;
                    case "INDEXSIZE":
                        operand = IndexSizes[value];
                        break;
                    case "QUICK":
                        operand = (value == 0 ? 8 : value).ToString();
                        break;
                    case "DEC":
                        operand = value.ToString();
                        break;
                    case "SIGNED":
                    case "DISP":
                        int shift = 32 - entry.FieldSize[i];
                        int signed = (int)(value << shift) >> shift;
                        operand = signed < 0
                            ? "-$" + (-signed).ToString("X")
                            : "+$" + signed.ToString("X");
                        break;
                    default:
                        operand = "$" + value.ToString("X" + ((entry.FieldSize[i] + 3) / 4));
                        break;
                }
                syntax = syntax.Replace(entry.RegOrder[i], operand, StringComparison.Ordinal);
            }
            return syntax.ToLowerInvariant();
        }
    }
}
