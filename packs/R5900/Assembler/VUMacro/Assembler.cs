using System;
using System.Globalization;

namespace Processors
{
    public static partial class MacroAsm
    {
        // One line as Disassemble prints it: vmaddax.xyzw ACC, vf1, vf2x
        public static uint Assemble(string strInstruction)
        {
            string text = strInstruction.Trim();
            int space = text.IndexOf(' ');
            string[] name = (space < 0 ? text : text[..space]).Split('.');
            string[] args = space < 0 ? [] : text[(space + 1)..].Split(',', StringSplitOptions.TrimEntries);
            foreach (var entry in Instructions)
            {
                string syntax = entry.Syntax;
                int split = syntax.IndexOf(' ');
                string[] form = (split < 0 ? syntax : syntax[..split]).Split('.');
                if (!form[0].Equals(name[0], StringComparison.OrdinalIgnoreCase)) continue;
                string[] fields = split < 0 ? [] : syntax[(split + 1)..].Split(',', StringSplitOptions.TrimEntries);
                if (fields.Length != args.Length || name.Length > 2) return uint.MaxValue;

                uint word = entry.u32Value;
                string kind = form.Length > 1 ? form[1] : "", suffix = name.Length > 1 ? name[1].ToLowerInvariant() : "";
                if (kind == "dest")
                {
                    if (name.Length < 2) return uint.MaxValue;
                    foreach (char c in suffix)
                    {
                        int lane = "xyzw".IndexOf(c);
                        if (lane < 0) return uint.MaxValue;
                        word |= 1u << (24 - lane);
                    }
                }
                else if (kind == "i" && suffix is "" or "i") word = suffix == "i" ? word | 1 : word & ~1u;
                else if (suffix != kind) return uint.MaxValue;

                for (int i = 0; i < fields.Length; i++)
                    if (!OperandBits(fields[i], form[0], args[i], ref word)) return uint.MaxValue;
                return word;
            }
            return uint.MaxValue;
        }

        // The counterpart of OperandText.
        private static bool OperandBits(string field, string name, string arg, ref uint word)
        {
            string lanes = "";
            uint number = 0;
            bool Register(string text, string kind, uint count)
            {
                if (!text.StartsWith(kind, StringComparison.OrdinalIgnoreCase)) return false;
                int end = 2;
                while (end < text.Length && char.IsAsciiDigit(text[end])) end++;
                lanes = text[end..].ToLowerInvariant();
                return uint.TryParse(text.AsSpan(2, end - 2), out number) && number < count;
            }
            bool Value(string text, int least, int most)
            {
                bool negative = text.StartsWith('-');
                if (negative) text = text[1..];
                bool hex = text.StartsWith('$') || text.StartsWith("0x", StringComparison.OrdinalIgnoreCase);
                if (!int.TryParse(hex ? text[(text[0] == '$' ? 1 : 2)..] : text, hex ? NumberStyles.HexNumber : NumberStyles.None, null, out int value)) return false;
                if (negative) value = -value;
                number = (uint)value;
                return value >= least && value <= most;
            }
            switch (field)
            {
                case "ACCdest" or "ACCxyz": return arg.Equals("ACC", StringComparison.OrdinalIgnoreCase);
                case "I" or "Q" or "R" or "VI27": return arg.Equals(field, StringComparison.OrdinalIgnoreCase);
                case "fddest" or "fdxyz" or "fsdest" or "fsxyz" or "ftdest" or "ftxyz" or "ft":
                    if (!Register(arg, "vf", 32) || lanes != "") return false;
                    word |= number << (field[1] == 'd' ? 6 : field[1] == 's' ? 11 : 16);
                    return true;
                case "ftx" or "ftw":
                    if (!Register(arg, "vf", 32) || lanes != name[^1..]) return false;
                    word |= number << 16;
                    return true;
                case "fsfsf" or "ftftf":
                    if (!Register(arg, "vf", 32) || lanes.Length != 1) return false;
                    int lane = "xyzw".IndexOf(lanes[0]);
                    if (lane < 0) return false;
                    word |= field[1] == 's' ? number << 11 | (uint)lane << 21 : number << 16 | (uint)lane << 23;
                    return true;
                case "fd" or "id" when name is "QMFC2" or "QMTC2" or "CFC2" or "CTC2":
                    if (!Register(arg, field == "fd" ? "vf" : "vi", 32) || lanes != "") return false;
                    word |= number << 11;
                    return true;
                case "id" or "is" or "it":
                    if (!Register(arg, "vi", 16) || lanes != "") return false;
                    word |= number << (field == "id" ? 6 : field == "is" ? 11 : 16);
                    return true;
                case "rt":
                    int rt = R5900.GetEERegVal(arg);
                    word |= (uint)rt << 16;
                    return rt >= 0;
                case "Imm5":
                    if (!Value(arg, -16, 15)) return false;
                    word |= (number & 31) << 6;
                    return true;
                case "Imm15":
                    if (!Value(arg, 0, 0x3FFF8) || (number & 7) != 0) return false;
                    word |= number >> 3 << 6;
                    return true;
                case "offset":
                    if (!Value(arg, -0x8000, 0xFFFF)) return false;
                    word |= number & 0xFFFF;
                    return true;
                case "offset(base)":
                    int open = arg.IndexOf('(');
                    if (open < 0 || !arg.EndsWith(')') || !Value(arg[..open], -0x8000, 0xFFFF)) return false;
                    int from = R5900.GetEERegVal(arg[(open + 1)..^1]);
                    word |= number & 0xFFFF | (uint)from << 21;
                    return from >= 0;
                default: // (is)dest, (is++)dest, (--is)dest, and with it
                    string around = field[..^4];
                    int at = around.IndexOf('i');
                    string before = around[..at], after = around[(at + 2)..];
                    if (!arg.StartsWith(before) || !arg.EndsWith(after) || arg.Length < before.Length + after.Length) return false;
                    if (!Register(arg[before.Length..^after.Length], "vi", 16) || lanes != "") return false;
                    word |= number << (around[at + 1] == 's' ? 11 : 16);
                    return true;
            }
        }
    }
}
