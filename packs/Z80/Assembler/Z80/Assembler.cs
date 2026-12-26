using System;
using System.Globalization;

namespace Processors
{
    public static partial class Z80
    {
        public static int InstrToIndex(string instruction)
        {
            if (string.IsNullOrWhiteSpace(instruction))
                return -1;

            string value = instruction.Trim().ToUpperInvariant();
            int index = Array.BinarySearch(OpIndexes.Instr, value, StringComparer.Ordinal);
            if (index >= 0)
                return index;

            for (int i = 0; i < Instructions.Length; i++)
            {
                foreach (AssemblyForm form in Instructions[i].Syntaxes)
                {
                    int space = form.Syntax.IndexOf(' ');
                    string mnemonic = space < 0 ? form.Syntax : form.Syntax[..space];
                    if (mnemonic == value)
                        return i;
                }
            }
            return -1;
        }

        public static uint Assemble(string strInstruction)
        {
            if (string.IsNullOrWhiteSpace(strInstruction))
                return 0;

            strInstruction = strInstruction.Trim().ToUpperInvariant();
            int space = strInstruction.IndexOfAny([' ', '\t']);
            string instruction = space < 0 ? strInstruction : strInstruction[..space];

            string operands = space < 0 ? "" : strInstruction[space..].Replace(" ", "").Replace("\t", "");
            for (int pass = 0; pass < 2; pass++)
            {
                for (int index = 0; index < Instructions.Length; index++)
                {
                    AssemblyForm[] forms = Instructions[index].Syntaxes;
                    for (int i = 0; i < forms.Length; i++)
                    {
                        AssemblyForm entry = forms[i];
                        int separator = entry.Syntax.IndexOf(' ');
                        string mnemonic = separator < 0 ? entry.Syntax : entry.Syntax[..separator];
                        if (mnemonic != instruction)
                            continue;

                        if (entry.IsOfficial != (pass == 0))
                            continue;

                        string syntax = entry.Syntax[instruction.Length..].Replace(" ", "");
                        uint bits = entry.u32Value;
                        int textPosition = 0;
                        int operandPosition = 0;
                        bool valid = true;
                        while (textPosition < syntax.Length)
                        {
                            int field = 0;
                            for (; field < entry.RegisterCount; field++)
                            {
                                if (syntax.AsSpan(textPosition).StartsWith(entry.RegOrder[field], StringComparison.Ordinal))
                                    break;
                            }
                            if (field == entry.RegisterCount)
                            {
                                if (operandPosition >= operands.Length || operands[operandPosition] != syntax[textPosition])
                                {
                                    valid = false;
                                    break;
                                }
                                textPosition++;
                                operandPosition++;
                                continue;
                            }

                            textPosition += entry.RegOrder[field].Length;
                            int end = textPosition == syntax.Length
                                ? operands.Length
                                : operands.IndexOf(syntax[textPosition], operandPosition);
                            if (end <= operandPosition)
                            {
                                valid = false;
                                break;
                            }
                            string operand = operands[operandPosition..end];
                            operandPosition = end;
                            uint mask = entry.RegMask[field];
                            uint value;
                            string[]? registers = null;
                            switch (entry.Fields[field])
                            {
                                case "R8":
                                    registers = ByteRegisters;
                                    break;
                                case "PAIR":
                                    registers = WordRegisters;
                                    break;
                                case "STACK":
                                    registers = StackRegisters;
                                    break;
                                case "COND":
                                    registers = Conditions;
                                    break;
                                case "JRCOND":
                                    registers = JRConditions;
                                    break;
                                case "R8IX":
                                    registers = ByteRegistersIX;
                                    break;
                                case "R8IY":
                                    registers = ByteRegistersIY;
                                    break;
                                case "PAIRIX":
                                    registers = WordRegistersIX;
                                    break;
                                case "PAIRIY":
                                    registers = WordRegistersIY;
                                    break;
                                case "STACKIX":
                                    registers = StackRegistersIX;
                                    break;
                                case "STACKIY":
                                    registers = StackRegistersIY;
                                    break;
                            }
                            if (registers != null)
                            {
                                int r = Array.IndexOf(registers, operand);
                                if (r < 0)
                                {
                                    valid = false;
                                    break;
                                }
                                value = (uint)r;
                            }
                            else
                            {
                                bool negative = operand.StartsWith('-');
                                bool signed = negative || operand.StartsWith('+');
                                if (signed)
                                    operand = operand[1..];
                                bool hex = operand.StartsWith('$') || operand.StartsWith("0X", StringComparison.Ordinal);
                                if (hex)
                                    operand = operand[(operand[0] == '$' ? 1 : 2)..];
                                if (!uint.TryParse(operand, hex ? NumberStyles.HexNumber : NumberStyles.None,
                                    CultureInfo.InvariantCulture, out value))
                                {
                                    valid = false;
                                    break;
                                }
                                string kind = entry.Fields[field];
                                if (kind == "SIGNED" || kind == "DISP")
                                {
                                    uint maximum = mask >> 1;
                                    if (value > maximum + (negative ? 1u : 0u))
                                    {
                                        valid = false;
                                        break;
                                    }
                                    if (negative)
                                        value = unchecked(0u - value) & mask;
                                }
                                else if (signed)
                                {
                                    valid = false;
                                    break;
                                }
                                if (kind == "RST")
                                {
                                    if (value > 56 || (value & 7) != 0)
                                    {
                                        valid = false;
                                        break;
                                    }
                                    value >>= 3;
                                }
                            }
                            if (value > mask)
                            {
                                valid = false;
                                break;
                            }
                            bits |= (uint)value << (int)entry.RegShiftAmount[field];
                        }
                        if (!valid || textPosition != syntax.Length || operandPosition != operands.Length)
                            continue;

                        int page = PrefixTable[(byte)bits];
                        byte opcode = page == 0 ? (byte)bits : (byte)(bits >> 8);
                        if (page >= 3 && opcode == 0xCB)
                        {
                            page += 2;
                            opcode = (byte)(bits >> 24);
                        }
                        int selected = Fetch(page, opcode, out DecodeEntry layout);
                        if (selected != index || layout.Width != entry.Length || FormTable[page][opcode] != i)
                            continue;

                        return bits;
                    }
                }
            }
            return 0;
        }
    }
}
