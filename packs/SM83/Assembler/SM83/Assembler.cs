using System;
using System.Globalization;

namespace Processors
{
    public static partial class SM83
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
            int index = InstrToIndex(instruction);
            if (index < 0) return 0;
            string operands = space < 0 ? "" : strInstruction.Substring(space).Replace(" ", "").Replace("\t", "").ToUpperInvariant();
            AssemblyForm[] forms = Instructions[index].Syntaxes;
            for (int i = 0; i < forms.Length; i++)
            {
                AssemblyForm entry = forms[i];
                string syntax = entry.Syntax.Substring(instruction.Length).Replace(" ", "").ToUpperInvariant();
                int s = 0, a = 0;
                uint value = entry.u32Value;
                bool valid = true;
                while (s < syntax.Length)
                {
                    int f = 0;
                    for (; f < entry.RegisterCount; f++)
                        if (syntax.AsSpan(s).StartsWith(entry.RegOrder[f], StringComparison.OrdinalIgnoreCase)) break;
                    if (f == entry.RegisterCount)
                    {
                        if (a >= operands.Length || operands[a] != syntax[s]) { valid = false; break; }
                        s++; a++;
                        continue;
                    }
                    string field = entry.RegOrder[f];
                    s += field.Length;
                    int end = s == syntax.Length ? operands.Length : operands.IndexOf(syntax[s], a);
                    if (end <= a) { valid = false; break; }
                    string text = operands.Substring(a, end - a);
                    uint number;
                    if (field is "R8REG" or "DREG" or "SREG")
                    {
                        int r = Array.IndexOf(ByteRegisters, text);
                        if (r < 0) { valid = false; break; }
                        number = (uint)r;
                    }
                    else if (field == "PAIR" || field == "STACK" || field == "COND")
                    {
                        string[] names = field == "PAIR" ? WordRegisters : field == "STACK" ? StackRegisters : Conditions;
                        int r = Array.IndexOf(names, text);
                        if (r < 0) { valid = false; break; }
                        number = (uint)r;
                    }
                    else if (field == "BITSEL")
                    {
                        if (!uint.TryParse(text, out number) || number > 7) { valid = false; break; }
                    }
                    else if (field == "VEC")
                    {
                        if (!text.EndsWith("H") || !uint.TryParse(text.AsSpan(0, text.Length - 1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out number) || number > 0x38 || (number & 7) != 0) { valid = false; break; }
                        number >>= 3;
                    }
                    else
                    {
                        bool negative = text.StartsWith("-");
                        bool signed = negative || text.StartsWith("+");
                        if (signed) text = text.Substring(1);
                        bool hex = text.StartsWith("$") || text.StartsWith("0X");
                        if (hex) text = text.Substring(text[0] == '$' ? 1 : 2);
                        if (text.Length == 0 || !uint.TryParse(text, hex ? NumberStyles.HexNumber : NumberStyles.Integer, CultureInfo.InvariantCulture, out number)) { valid = false; break; }
                        if (hex && field != "r8" && text.Length != (entry.RegMask[f] == 0xFFFFu ? 4 : 2)) { valid = false; break; }
                        if (field == "r8")
                        {
                            if (number > (negative ? 128u : 127u)) { valid = false; break; }
                            if (negative) number = unchecked(0u - number) & entry.RegMask[f];
                        }
                        else if (signed || number > entry.RegMask[f]) { valid = false; break; }
                    }
                    value |= (number & entry.RegMask[f]) << (int)entry.RegShiftAmount[f];
                    a = end;
                }
                if (valid && s == syntax.Length && a == operands.Length)
                {
                    
                    if ((byte)value == 0xCB)
                    {
                        int opcode = (int)((value >> 8) & 0xFF);
                        if (CBOpcodeTable[opcode] == index && CBFormTable[opcode] == i) return value;
                    }
                    else if (OpcodeTable[(byte)value] == index && FormTable[(byte)value] == i) return value;
                }
            }
            return 0;
        }
    }
}
