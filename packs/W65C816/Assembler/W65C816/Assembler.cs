using System;
using System.Globalization;

namespace Processors
{
    public static partial class W65C816
    {
        public static int InstrToIndex(string instruction)
        {
            if (instruction == null) return -1;
            string value = instruction.ToUpperInvariant();
            int low = 0, high = OpIndexes.Instr.Length;
            while (low < high)
            {
                int mid = (low + high) >> 1;
                if (string.CompareOrdinal(OpIndexes.Instr[mid], value) < 0) low = mid + 1;
                else high = mid;
            }
            return low < OpIndexes.Instr.Length && OpIndexes.Instr[low] == value ? low : -1;
        }

        public static int InstrToIndex(string instruction, AssemblyStruct[] asmOps)
            => ReferenceEquals(asmOps, Instructions) ? InstrToIndex(instruction) : -1;

        public static uint Assemble(string strInstruction)
        {
            if (string.IsNullOrWhiteSpace(strInstruction)) return 0;
            strInstruction = strInstruction.Trim();
            if (strInstruction.StartsWith("//", StringComparison.Ordinal)) return 0;

            int space = strInstruction.IndexOfAny([' ', '\t']);
            string instruction = (space < 0 ? strInstruction : strInstruction.Substring(0, space)).ToUpperInvariant();
            int index = InstrToIndex(instruction);
            if (index < 0) return 0;

            string operands = space < 0 ? "" : strInstruction.Substring(space).Replace(" ", "").Replace("\t", "").ToUpperInvariant();
            AssemblyForm[] forms = Instructions[index].Syntaxes;
            for (int i = 0; i < forms.Length; i++)
            {
                AssemblyForm entry = forms[i];
                string syntax = entry.Syntax.Substring(instruction.Length).Trim().Replace(" ", "").ToUpperInvariant();
                uint value = entry.u32Value;
                int s = 0, a = 0;
                bool valid = true;

                while (s < syntax.Length)
                {
                    int field = 0;
                    for (; field < entry.RegisterCount; field++)
                        if (syntax.AsSpan(s).StartsWith(entry.RegOrder[field], StringComparison.OrdinalIgnoreCase)) break;

                    if (field == entry.RegisterCount)
                    {
                        if (a >= operands.Length || operands[a] != syntax[s]) { valid = false; break; }
                        s++; a++;
                        continue;
                    }

                    string name = entry.RegOrder[field];
                    s += name.Length;
                    int end = s == syntax.Length ? operands.Length : operands.IndexOf(syntax[s], a);
                    if (end <= a) { valid = false; break; }

                    string number = operands.Substring(a, end - a);
                    bool negative = number.StartsWith("-", StringComparison.Ordinal);
                    bool signed = negative || number.StartsWith("+", StringComparison.Ordinal);
                    if (signed) number = number.Substring(1);
                    bool hex = number.StartsWith("$", StringComparison.Ordinal) || number.StartsWith("0X", StringComparison.Ordinal);
                    if (hex) number = number.Substring(number[0] == '$' ? 1 : 2);

                    int bits = entry.FieldSize[field] < 0 ? 16 : entry.FieldSize[field];
                    uint mask = entry.RegMask[field];
                    if (number.Length == 0 || !uint.TryParse(number, hex ? NumberStyles.HexNumber : NumberStyles.None, CultureInfo.InvariantCulture, out uint operand)) { valid = false; break; }
                    if (hex && (name == "dp" || name == "addr16" || name == "addr24") && number.Length > bits / 4) { valid = false; break; }
                    if (signed)
                    {
                        if (!name.StartsWith("offset", StringComparison.Ordinal) || operand > (1u << (bits - 1)) - (negative ? 0u : 1u)) { valid = false; break; }
                        if (negative) operand = unchecked(0u - operand) & mask;
                    }
                    else if (operand > mask) { valid = false; break; }

                    value |= (operand & mask) << (int)entry.RegShiftAmount[field];
                    a = end;
                }

                if (valid && s == syntax.Length && a == operands.Length) return value;
            }

            return 0;
        }
    }
}
