using System;
using System.Globalization;

namespace Processors
{
    public static partial class M6502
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
            int space = strInstruction.IndexOfAny([' ', '\t']);
            string instruction = (space < 0 ? strInstruction : strInstruction.Substring(0, space)).ToUpperInvariant();
            if (InstrToIndex(instruction) < 0) return 0;
            string operands = space < 0 ? "" : strInstruction.Substring(space).Replace(" ", "").Replace("\t", "").ToUpperInvariant();
            int index = InstrToIndex(instruction);
            AssemblyForm[] forms = Instructions[index].Syntaxes;
            // The documented opcodes first: several others do the same.
            for (int i = 0; i < forms.Length * 2; i++)
            {
                AssemblyForm entry = forms[i % forms.Length];
                if (entry.IsOfficial != (i < forms.Length)) continue;
                string syntax = entry.Syntax.Substring(instruction.Length).Replace(" ", "").ToUpperInvariant();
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
                    int bits = entry.FieldSize[field];
                    uint mask = entry.RegMask[field];
                    if (number.Length == 0 || !uint.TryParse(number, hex ? NumberStyles.HexNumber : NumberStyles.Integer, CultureInfo.InvariantCulture, out uint numberValue)) { valid = false; break; }
                    if (hex && name != "r8" && number.Length != bits / 4) { valid = false; break; }
                    if (name == "r8")
                    {
                        if (numberValue > (negative ? 128u : 127u)) { valid = false; break; }
                        if (negative) numberValue = unchecked(0u - numberValue) & mask;
                    }
                    else if (signed || numberValue > mask) { valid = false; break; }
                    value |= (numberValue & mask) << (int)entry.RegShiftAmount[field];
                    a = end;
                }
                if (valid && s == syntax.Length && a == operands.Length) return value;
            }
            return 0;
        }
    }
}
