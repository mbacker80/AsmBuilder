using System.Globalization;

namespace Processors
{
    public static partial class SH4
    {
        public static int InstrToIndex(string instruction)
        {
            if (instruction == null)
                return -1;
            int index = Array.BinarySearch(OpIndexes.Instr, instruction.ToUpperInvariant(), StringComparer.Ordinal);
            return index < 0 ? -1 : index;
        }

        public static uint Assemble(string instruction)
        {
            if (string.IsNullOrWhiteSpace(instruction))
                return 0;

            instruction = instruction.Trim().ToUpperInvariant();
            int space = instruction.IndexOfAny([' ', '\t']);
            string mnemonic = space < 0 ? instruction : instruction[..space];
            int index = InstrToIndex(mnemonic);
            if (index < 0)
                return 0;

            string operands = space < 0 ? string.Empty : instruction[space..].Replace(" ", "").Replace("\t", "");
            foreach (AssemblyForm entry in Instructions[index].Syntaxes)
            {
                string syntax = entry.Syntax[mnemonic.Length..].Replace(" ", "").ToUpperInvariant();
                uint word = entry.u32Value;
                int s = 0;
                int a = 0;
                bool valid = true;
                while (s < syntax.Length)
                {
                    int field = 0;
                    while (field < entry.RegisterCount && !syntax.AsSpan(s).StartsWith(entry.RegOrder[field], StringComparison.OrdinalIgnoreCase))
                        field++;
                    if (field == entry.RegisterCount)
                    {
                        if (a >= operands.Length || syntax[s] != operands[a])
                        {
                            valid = false;
                            break;
                        }
                        s++;
                        a++;
                        continue;
                    }

                    s += entry.RegOrder[field].Length;
                    int end = s == syntax.Length ? operands.Length : operands.IndexOf(syntax[s], a);
                    if (end <= a)
                    {
                        valid = false;
                        break;
                    }

                    string token = operands[a..end];
                    string type = entry.Fields[field];
                    int number;
                    int scale = 1;
                    switch (type)
                    {
                        case "R":
                        case "BANK":
                        case "FR":
                        case "DR":
                        case "FV":
                        {
                            string prefix = type == "BANK" ? "R" : type;
                            if (!token.StartsWith(prefix, StringComparison.Ordinal))
                            {
                                valid = false;
                                break;
                            }
                            token = token[prefix.Length..];
                            if (type == "BANK")
                            {
                                if (!token.EndsWith("_BANK", StringComparison.Ordinal))
                                {
                                    valid = false;
                                    break;
                                }
                                token = token[..^5];
                            }
                            scale = type == "DR" ? 2 : type == "FV" ? 4 : 1;
                            if (!int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out number) || number < 0 || number % scale != 0 || (uint)(number / scale) > entry.RegMask[field])
                            {
                                valid = false;
                                break;
                            }
                            word |= (uint)(number / scale) << (int)entry.RegShiftAmount[field];
                            break;
                        }
                        default:
                        {
                            bool negative = token.StartsWith("-", StringComparison.Ordinal);
                            if (negative || token.StartsWith("+", StringComparison.Ordinal))
                                token = token[1..];
                            bool hex = token.StartsWith("$", StringComparison.Ordinal) || token.StartsWith("0X", StringComparison.Ordinal);
                            if (hex)
                                token = token[(token[0] == '$' ? 1 : 2)..];
                            if (!int.TryParse(token, hex ? NumberStyles.AllowHexSpecifier : NumberStyles.None, CultureInfo.InvariantCulture, out number) || number < 0)
                            {
                                valid = false;
                                break;
                            }
                            if (negative)
                                number = -number;
                            scale = type[1] - '0';
                            if (number % scale != 0)
                            {
                                valid = false;
                                break;
                            }
                            number /= scale;
                            int bits = entry.FieldSize[field];
                            int minimum = type[0] == 'S' ? -(1 << (bits - 1)) : 0;
                            int maximum = type[0] == 'S' ? (1 << (bits - 1)) - 1 : (int)entry.RegMask[field];
                            if (number < minimum || number > maximum)
                            {
                                valid = false;
                                break;
                            }
                            word |= ((uint)number & entry.RegMask[field]) << (int)entry.RegShiftAmount[field];
                            break;
                        }
                    }
                    if (!valid)
                        break;
                    a = end;
                }
                if (valid && a == operands.Length && s == syntax.Length)
                    return word;
            }
            return 0;
        }
    }
}
