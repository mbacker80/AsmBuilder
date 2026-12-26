using System;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class Z80
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(int page, byte opcode, out DecodeEntry layout)
        {
            int index = OpcodeTable[page][opcode];
            layout = DecodeTable[page][opcode];
            return index == 0xFF ? -1 : index;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void FetchRegs(uint bits, int index, in DecodeEntry layout, out ICacheEntry instruction)
        {
            instruction = new ICacheEntry
            {
                Index = (byte)index,
                Form = layout.Form,
                Width = layout.Width,
                Raw32 = bits,
                Reg0 = (uint)((bits >> layout.Shift0) & layout.Mask0),
                Reg1 = (uint)((bits >> layout.Shift1) & layout.Mask1),
                Reg2 = (uint)((bits >> layout.Shift2) & layout.Mask2),
                Reg3 = (uint)((bits >> layout.Shift3) & layout.Mask3)
            };
        }

        public static string Disassemble(byte[] data, int offset)
        {
            if (data == null || offset < 0 || (uint)offset >= (uint)data.Length)
                return "illegal";

            byte opcode = data[offset];
            byte extension = 0;
            byte indexedOpcode = 0;
            int page = PrefixTable[opcode];
            while ((page == 3 || page == 4) && offset < data.Length - 1 &&
                (data[offset + 1] == 0xDD || data[offset + 1] == 0xFD || data[offset + 1] == 0xED))
            {
                opcode = data[++offset];
                page = PrefixTable[opcode];
            }
            if (page != 0)
            {
                if (offset > data.Length - 2)
                    return "truncated $" + opcode.ToString("X2");
                extension = data[offset + 1];
                if (page >= 3 && extension == 0xCB)
                {
                    if (offset > data.Length - 4)
                        return "truncated $" + opcode.ToString("X2");
                    indexedOpcode = data[offset + 3];
                }
            }

            int key = page == 0 ? opcode : extension;
            if (page >= 3 && extension == 0xCB)
            {
                page += 2;
                key = indexedOpcode;
            }
            int index = Fetch(page, (byte)key, out DecodeEntry layout);
            if (index < 0)
                return "illegal $" + opcode.ToString("X2");
            if (offset > data.Length - layout.Width)
                return "truncated $" + opcode.ToString("X2");

            uint bits = 0;
            for (int i = 0; i < layout.Width; i++)
                bits |= (uint)data[offset + i] << (i * 8);
            AssemblyForm entry = Instructions[index].Syntaxes[FormTable[page][key]];
            string syntax = entry.Syntax;
            for (int i = 0; i < entry.RegisterCount; i++)
            {
                uint value = (uint)((bits >> (int)entry.RegShiftAmount[i]) & entry.RegMask[i]);
                string operand;
                switch (entry.Fields[i])
                {
                    case "R8":
                        operand = ByteRegisters[value];
                        break;
                    case "PAIR":
                        operand = WordRegisters[value];
                        break;
                    case "STACK":
                        operand = StackRegisters[value];
                        break;
                    case "COND":
                        operand = Conditions[value];
                        break;
                    case "JRCOND":
                        operand = JRConditions[value];
                        break;
                    case "R8IX":
                        operand = ByteRegistersIX[value];
                        break;
                    case "R8IY":
                        operand = ByteRegistersIY[value];
                        break;
                    case "PAIRIX":
                        operand = WordRegistersIX[value];
                        break;
                    case "PAIRIY":
                        operand = WordRegistersIY[value];
                        break;
                    case "STACKIX":
                        operand = StackRegistersIX[value];
                        break;
                    case "STACKIY":
                        operand = StackRegistersIY[value];
                        break;
                    case "RST":
                        operand = "$" + (value * 8).ToString("X2");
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
