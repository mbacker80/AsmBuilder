using System;
using System.Globalization;

namespace Processors
{
    public static unsafe partial class GTE
    {
        public static int InstrToIndex(string instruction)
        {
            int low = 0, high = Instructions.Length - 1;
            while (low <= high)
            {
                int mid = (low + high) >> 1;
                int cmp = string.Compare(instruction, Instructions[mid].Instruction, StringComparison.OrdinalIgnoreCase);
                if (cmp == 0) return mid;
                if (cmp < 0) high = mid - 1; else low = mid + 1;
            }
            return -1;
        }
        private static bool Number(string s, out uint n)
        {
            s = s.Trim().TrimStart('#');
            if (s.StartsWith("$")) return uint.TryParse(s.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out n);
            if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return uint.TryParse(s.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out n);
            bool ok = int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int x);
            n = unchecked((uint)x); return ok;
        }
        public static uint Assemble(string strInstruction)
        {
            if (string.IsNullOrWhiteSpace(strInstruction)) return uint.MaxValue;
            string text = strInstruction.Trim(); int split = text.IndexOf(' ');
            string name = split < 0 ? text : text.Substring(0, split);
            int index = InstrToIndex(name); if (index < 0) return uint.MaxValue;
            string arguments = split < 0 ? "" : text.Substring(split + 1).Trim();
            if (name.Equals("LWC2", StringComparison.OrdinalIgnoreCase) || name.Equals("SWC2", StringComparison.OrdinalIgnoreCase))
            {
                int comma = arguments.IndexOf(','), paren = arguments.IndexOf('('), end = arguments.IndexOf(')');
                if (comma < 0 || paren < 0 || end < 0 || !arguments.StartsWith("r", StringComparison.OrdinalIgnoreCase)) return uint.MaxValue;
                if (!uint.TryParse(arguments.Substring(1, comma - 1), out uint rt) || rt > 31) return uint.MaxValue;
                if (!Number(arguments.Substring(comma + 1, paren - comma - 1), out uint imm)) return uint.MaxValue;
                string r = arguments.Substring(paren + 1, end - paren - 1).Trim();
                if (!r.StartsWith("r", StringComparison.OrdinalIgnoreCase) || !uint.TryParse(r.Substring(1), out uint rs) || rs > 31) return uint.MaxValue;
                return ((name.Equals("LWC2", StringComparison.OrdinalIgnoreCase) ? 0x32u : 0x3Au) << 26) | rs << 21 | rt << 16 | (imm & 65535);
            }
            if (name.Equals("BC2F", StringComparison.OrdinalIgnoreCase) || name.Equals("BC2T", StringComparison.OrdinalIgnoreCase))
            {
                if (!Number(arguments, out uint imm)) return uint.MaxValue;
                return 0x49000000u | (name.Equals("BC2T", StringComparison.OrdinalIgnoreCase) ? 0x10000u : 0) | (imm & 65535);
            }
            if (name.Equals("MFC2", StringComparison.OrdinalIgnoreCase) || name.Equals("CFC2", StringComparison.OrdinalIgnoreCase) || name.Equals("MTC2", StringComparison.OrdinalIgnoreCase) || name.Equals("CTC2", StringComparison.OrdinalIgnoreCase))
            {
                string[] values = arguments.Split(','); if (values.Length != 2) return uint.MaxValue;
                string r = values[0].Trim(); if (!r.StartsWith("r", StringComparison.OrdinalIgnoreCase) || !uint.TryParse(r.Substring(1), out uint rt) || rt > 31) return uint.MaxValue;
                bool ctrl = name.Equals("CFC2", StringComparison.OrdinalIgnoreCase) || name.Equals("CTC2", StringComparison.OrdinalIgnoreCase);
                int rd = GetRegVal(values[1].Trim(), ctrl); if (rd < 0) return uint.MaxValue;
                uint rs = name.Equals("MFC2", StringComparison.OrdinalIgnoreCase) ? 0u : name.Equals("CFC2", StringComparison.OrdinalIgnoreCase) ? 2u : name.Equals("MTC2", StringComparison.OrdinalIgnoreCase) ? 4u : 6u;
                return 0x48000000u | rs << 21 | rt << 16 | (uint)rd << 11;
            }
            if (arguments.Length > 0)
            {
                if (!Number(arguments, out uint value)) return uint.MaxValue;
                uint word = 0x4A000000u | (value & 0x01FFFFFF);
                return Fetch(word) == index ? word : uint.MaxValue;
            }
            for (int i = 0; i < CommandTable.Length; i++) if (CommandTable[i] == index + 1) return 0x4A000000u | (uint)i;
            return uint.MaxValue;
        }
    }
}
