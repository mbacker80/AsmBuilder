using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class RSP
    {
        public static int InstrToIndex(string instruction)
        {
            int low = 0, high = Instructions.Length - 1;
            while (low <= high)
            {
                int middle = (low + high) >> 1;
                int cmp = string.Compare(instruction, Instructions[middle].Instruction, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return middle;
                if (cmp < 0) high = middle - 1;
                else low = middle + 1;
            }
            return -1;
        }

        private static readonly string[] OperandFields = ["rs", "rt", "rd", "fd", "fs", "ft", "vd", "vs", "vt", "base", "imm", "rel", "target", "ve", "vo", "sa"];

        private static bool ParseValue(string text, out uint value)
        {
            text = text.Trim();
            if (text.StartsWith("-$", StringComparison.Ordinal))
            {
                bool valid = uint.TryParse(text.AsSpan(2), System.Globalization.NumberStyles.HexNumber, null, out uint size);
                value = 0u - size;
                return valid;
            }
            if (text.StartsWith("$", StringComparison.Ordinal)) return uint.TryParse(text.AsSpan(1), System.Globalization.NumberStyles.HexNumber, null, out value);
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return uint.TryParse(text.AsSpan(2), System.Globalization.NumberStyles.HexNumber, null, out value);
            if (int.TryParse(text, out int signed)) { value = unchecked((uint)signed); return true; }
            value = 0; return false;
        }

        public static uint Assemble(string strInstruction)
        {
            if (string.IsNullOrWhiteSpace(strInstruction)) return 0xFFFFFFFFu;
            string text = strInstruction.Trim();
            if (text.Equals("nop", StringComparison.OrdinalIgnoreCase)) return 0;
            int space = text.IndexOf(' ');
            string name = space < 0 ? text : text.Substring(0, space);
            int index = InstrToIndex(name);
            if (index < 0) return 0xFFFFFFFFu;
            for (int i = 0; i < TextForms.Length; i++)
            {
                AssemblyForm form = TextForms[i];
                if (form.Index != index) continue;
                string pattern = System.Text.RegularExpressions.Regex.Escape(form.Syntax);
                foreach (string field in OperandFields) pattern = pattern.Replace(@"\{" + field + @"\}", "(?<" + field + @">[^,\[\]\(\)\s]+)").Replace(@"\{" + field + "}", "(?<" + field + @">[^,\[\]\(\)\s]+)");
                var found = System.Text.RegularExpressions.Regex.Match(text, "^" + pattern + "$", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
                if (!found.Success) continue;
                uint word = form.Value;
                bool valid = true;
                foreach (string field in OperandFields)
                {
                    if (!found.Groups[field].Success) continue;
                    string token = found.Groups[field].Value;
                    int register = GetRegVal(token);
                    uint value;
                    if (field == "rs" || field == "rt" || field == "rd" || field == "fd" || field == "fs" || field == "ft" || field == "vd" || field == "vs" || field == "vt" || field == "base")
                    {
                        if (register < 0) { valid = false; break; }
                        // $v0 and $v1 are vector registers only where one belongs.
                        if (register < 2 && token[1] is 'v' or 'V' && field is "rs" or "rt" or "rd" or "base") register += 2;
                        value = (uint)register;
                    }
                    else if (!ParseValue(token, out value)) { valid = false; break; }
                    if (field == "vo")
                    {
                        // Bytes: a multiple of what the instruction moves.
                        int offset = (int)value, unit = VectorShift(form.Value);
                        if ((offset & ((1 << unit) - 1)) != 0 || offset >> unit is < -64 or > 63) { valid = false; break; }
                        value = (uint)(offset >> unit);
                    }
                    if (field == "target")
                    {
                        if ((value & 3) != 0) { valid = false; break; }
                        value >>= 2;
                    }
                    int shift;
                    uint mask;
                    switch (field)
                    {
                        case "rs": case "base": shift = 21; mask = 31; break;
                        case "rt": case "ft": case "vt": shift = 16; mask = 31; break;
                        case "rd": case "fs": case "vs": shift = 11; mask = 31; break;
                        case "fd": case "vd": case "sa": shift = 6; mask = 31; break;
                        case "imm": case "rel": shift = 0; mask = 0xFFFF; break;
                        case "target": shift = 0; mask = 0x03FFFFFF; break;
                        case "ve": shift = form.Kind == 2 ? 7 : 21; mask = 15; break;
                        case "vo": shift = 0; mask = 127; break;
                        default: valid = false; continue;
                    }
                    if (field != "vo" && (value & ~mask) != 0) { valid = false; break; }
                    uint variableBits = mask << shift;
                    if ((form.Mask & variableBits) != 0) { valid = false; break; }
                    word |= (value & mask) << shift;
                }
                if (valid && Fetch(word) == index) return word;
            }
            return 0xFFFFFFFFu;
        }
    }
}
