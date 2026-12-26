using System;
using System.Globalization;

namespace Processors
{
    public static unsafe partial class GSU
    {
        public static int InstrToIndex(string instruction) => Array.BinarySearch(OpIndexes.Instr, instruction, StringComparer.OrdinalIgnoreCase);
        public static uint Assemble(string strInstruction, byte alt = 0, byte withFlag = 0)
        {
            if (string.IsNullOrWhiteSpace(strInstruction)) return uint.MaxValue;
            string text = strInstruction.Trim(); int space = text.IndexOf(' ');
            string name = space < 0 ? text : text.Substring(0, space);
            int index = InstrToIndex(name); if (index < 0) return uint.MaxValue;
            string arg = space < 0 ? "" : text.Substring(space + 1).Trim();
            for (int op = 0; op < 256; op++)
            {
                int slot = ((withFlag & 1) << 10) | ((alt & 3) << 8) | op;
                if (OpcodeTable[slot] != index) continue;
                DecodeEntry entry = DecodeTable[slot];
                if (entry.Kind == 0 && arg.Length == 0) return (uint)op;
                if (entry.Kind == 1 && GetRegVal(arg) == (op & 15)) return (uint)op;
                if (entry.Kind == 2 && Parse(arg, out uint imm4) && imm4 == (uint)(op & 15)) return (uint)op;
                if (entry.Kind == 3 && int.TryParse(arg, out int relative) && relative >= -128 && relative <= 127) return (uint)(op | ((uint)(byte)(sbyte)relative << 8));
                if (entry.Kind == 5)
                {
                    string[] parts = arg.Split(',');
                    if (parts.Length != 2 || GetRegVal(parts[0].Trim()) != (op & 15) || !Parse(parts[1], out uint imm)) continue;
                    if (imm >= (1u << ((entry.Width - 1) * 8))) continue;
                    return (uint)op | (imm << 8);
                }
            }
            return uint.MaxValue;
        }
        private static bool Parse(string text, out uint value)
        {
            text = text.Trim().TrimStart('#');
            if (text.StartsWith("$")) return uint.TryParse(text.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            return uint.TryParse(text, out value);
        }
    }
}
