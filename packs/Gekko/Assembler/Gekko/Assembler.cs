using System;
using System.Globalization;
namespace Processors
{
    public static unsafe partial class Gekko
    {
        public static int InstrToIndex(string instruction)
        {
            int a = 0, b = Instructions.Length - 1;
            while (a <= b)
            {
                int m = (a + b) >> 1;
                int c = string.Compare(instruction, Instructions[m].Instruction, StringComparison.OrdinalIgnoreCase);
                if (c == 0) return m;
                if (c < 0) b = m - 1; else a = m + 1;
            }
            return -1;
        }
        private static bool Num(string text, out uint value)
        {
            text = text.Trim().TrimStart('#');
            if (text.StartsWith("-$")) { bool negative = uint.TryParse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value); value = 0 - value; return negative; }
            if (text.StartsWith("$")) return uint.TryParse(text.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return uint.TryParse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            bool ok = int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int x);
            value = unchecked((uint)x); return ok;
        }
        private static bool Reg(string text, out uint value)
        {
            int result = GetRegVal(text.Trim()); value = unchecked((uint)result); return result >= 0;
        }
        public static uint Assemble(string strInstruction)
        {
            if (string.IsNullOrWhiteSpace(strInstruction)) return uint.MaxValue;
            string text = strInstruction.Trim(); int space = text.IndexOf(' ');
            string name = space < 0 ? text : text.Substring(0, space); uint suffix = 0;
            int index = InstrToIndex(name);
            // Rc, OE, and a branch's LK and AA.
            if (index < 0 && name.StartsWith('B') | name.StartsWith('b'))
            {
                if (name.EndsWith("A", StringComparison.OrdinalIgnoreCase)) { suffix |= 2; name = name[..^1]; }
                if (name.EndsWith("L", StringComparison.OrdinalIgnoreCase)) { suffix |= 1; name = name[..^1]; }
                index = InstrToIndex(name);
            }
            else if (index < 0)
            {
                if (name.EndsWith('.')) { suffix |= 1; name = name[..^1]; }
                if (InstrToIndex(name) < 0 && name.EndsWith("O", StringComparison.OrdinalIgnoreCase)) { suffix |= 1024; name = name[..^1]; }
                index = InstrToIndex(name);
            }
            if (index < 0) return uint.MaxValue;
            string args = space < 0 ? "" : text.Substring(space + 1).Trim();
            for (int i = 0; i < TextForms.Length; i++)
            {
                AssemblyForm f = TextForms[i]; if (f.Index != index) continue;
                bool branch = f.Mode == "B" || f.Mode == "BC" || f.Mode == "tu";
                if (!branch && ((suffix & 1) != 0 && !f.Mode.Contains('.') || (suffix & 1024) != 0 && !f.Mode.EndsWith('o')) || f.Mode == "tu" && (suffix & 2) != 0) return uint.MaxValue;
                if (!branch && args.StartsWith("#$", StringComparison.Ordinal) && args.IndexOf(',') < 0)
                {
                    if (Num(args, out uint full) && (full & f.Mask) == f.Value && Fetch(full) == index) return full;
                    continue;
                }
                string[] parts = args.Split(','); uint result = f.Value | suffix;
                switch (f.Mode)
                {
                    case "NO": if (args.Length == 0) return result; break;
                    case "B":
                        if (parts.Length == 1 && Num(parts[0], out uint target) && (target & 3) == 0) return result | (target & 0x03FFFFFCu);
                        if (parts.Length == 2 && Num(parts[0], out uint li) && Num(parts[1], out uint flags) && (li & 3) == 0 && flags <= 3)
                        { result |= (li & 0x03FFFFFCu) | flags; if (Fetch(result) == index) return result; }
                        break;
                    case "BC":
                        if (parts.Length == 3 && Num(parts[0], out uint bco) && Num(parts[1], out uint bci) && Num(parts[2], out uint bcd) && bco < 32 && bci < 32 && (bcd & 3) == 0)
                            return result | bco << 21 | bci << 16 | (bcd & 0xFFFC);
                        if (parts.Length == 4 && Num(parts[0], out uint bo) && Num(parts[1], out uint bi) && Num(parts[2], out uint bd) && Num(parts[3], out uint bcflags) && bo < 32 && bi < 32 && (bd & 3) == 0 && bcflags < 4)
                        { result |= bo << 21 | bi << 16 | (bd & 0xFFFC) | bcflags; if (Fetch(result) == index) return result; }
                        break;
                    case "D":
                        if (parts.Length == 3 && Reg(parts[0], out uint d) && Reg(parts[1], out uint a) && Num(parts[2], out uint imm))
                        {
                            if (f.Syntax == "ORI" || f.Syntax == "ORIS" || f.Syntax == "XORI" || f.Syntax == "XORIS" || f.Syntax == "ANDI." || f.Syntax == "ANDIS.") result |= a << 21 | d << 16 | (imm & 65535);
                            else result |= d << 21 | a << 16 | (imm & 65535);
                            if (Fetch(result) == index) return result;
                        }
                        break;
                    case "MEM": case "Q":
                        {
                            int begin = args.IndexOf('('), close = args.IndexOf(')'), comma = args.IndexOf(',');
                            if (begin < 0 || close < 0 || comma < 0 || !Reg(args.Substring(0, comma), out uint reg) || !Num(args.Substring(comma + 1, begin - comma - 1), out uint off) || !Reg(args.Substring(begin + 1, close - begin - 1), out uint bas)) break;
                            if (f.Mode == "MEM")
                            { result |= reg << 21 | bas << 16 | (off & 65535); if (Fetch(result) == index) return result; }
                            else
                            {
                                string[] tail = args.Substring(close + 1).Trim().TrimStart(',').Split(',');
                                if (tail.Length != 2 || !Num(tail[0], out uint w) || !Num(tail[1], out uint gqr) || w > 1 || gqr > 7) break;
                                result |= reg << 21 | bas << 16 | (w << 15) | (gqr << 12) | (off & 4095);
                                if (Fetch(result) == index) return result;
                            }
                            break;
                        }
                    case "QX":
                        if (parts.Length == 5 && Reg(parts[0], out uint qd) && Reg(parts[1], out uint qa) && Reg(parts[2], out uint qb) && Num(parts[3], out uint qw) && Num(parts[4], out uint qi) && qw < 2 && qi < 8)
                        { result |= qd << 21 | qa << 16 | qb << 11 | qw << 10 | qi << 7; if (Fetch(result) == index) return result; }
                        break;
                    case "TWI":
                        if (parts.Length == 3 && Num(parts[0], out uint to) && Reg(parts[1], out uint ta) && Num(parts[2], out uint ti) && to < 32) return result | to << 21 | ta << 16 | (ti & 65535);
                        break;
                    case "X":
                        if (parts.Length == 3 && Reg(parts[0], out uint xd) && Reg(parts[1], out uint xa) && Reg(parts[2], out uint xb))
                        { result |= xd << 21 | xa << 16 | xb << 11; if (Fetch(result) == index) return result; }
                        break;
                    case "CMP":
                        if (f.Syntax == "MCRF")
                        {
                            if (parts.Length == 2 && Num(parts[0], out uint bf) && Num(parts[1], out uint bfa) && bf < 8 && bfa < 8)
                            { result |= bf << 23 | bfa << 18; if (Fetch(result) == index) return result; }
                        }
                        else if (f.Syntax == "CMPI" || f.Syntax == "CMPLI")
                        {
                            if (parts.Length == 3 && Num(parts[0], out uint bf) && Reg(parts[1], out uint ra) && Num(parts[2], out uint cmpImmediate) && bf < 8 && (cmpImmediate <= 0xFFFF || unchecked((int)cmpImmediate) >= -32768 && unchecked((int)cmpImmediate) < 0))
                            { result |= bf << 23 | ra << 16 | (cmpImmediate & 0xFFFF); if (Fetch(result) == index) return result; }
                        }
                        else if (parts.Length == 3 && Num(parts[0], out uint bf) && Reg(parts[1], out uint ra) && Reg(parts[2], out uint rb) && bf < 8)
                        { result |= bf << 23 | ra << 16 | rb << 11; if (Fetch(result) == index) return result; }
                        break;
                    default:
                        string fields = f.Mode.Contains('.') ? f.Mode[..f.Mode.IndexOf('.')] : f.Mode;
                        if (parts.Length != fields.Length) break;
                        bool valid = true;
                        for (int o = 0; valid && o < fields.Length; o++)
                        {
                            Field(fields[o], out string prefix, out int shift, out uint mask);
                            valid = (prefix.Length != 0 ? Reg(parts[o], out uint value) : Num(parts[o], out value)) && value <= mask;
                            if (fields[o] == 'n') value = (value & 31) << 5 | value >> 5;
                            result |= value << shift;
                        }
                        if (valid && Fetch(result) == index) return result;
                        break;
                }
            }
            return uint.MaxValue;
        }
    }
}
