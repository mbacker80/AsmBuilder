using System.Text.RegularExpressions;
using System.Text;
using System.Globalization;
using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class ARM946ES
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
            return INVALID;
        }
        private static readonly string[] ConditionsText = ["eq", "ne", "cs", "cc", "mi", "pl", "vs", "vc", "hi", "ls", "ge", "lt", "gt", "le", "", "nv"];
        private static readonly string[] ShiftText = ["lsl", "lsr", "asr", "ror"];

        private static string RegisterText(int r) => GetRegStr(r);
        private static string HexText(uint n) => "#$" + n.ToString("X", CultureInfo.InvariantCulture);
        private static string SignedText(int n) => "#" + n.ToString(CultureInfo.InvariantCulture);
        private static int SignBits(int x, int bits) => (x << (32 - bits)) >> (32 - bits);
        private static uint RotateRight(uint value, int count) => (value >> (count & 31)) | (value << ((32 - count) & 31));
        private static bool Number(string text, out uint value)
        {
            text = text.Trim().TrimStart('#');
            if (text.StartsWith("-$", StringComparison.Ordinal))
            {
                bool valid = uint.TryParse(text.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint v);
                value = unchecked(0u - v);
                return valid;
            }
            if (text.StartsWith("$", StringComparison.Ordinal)) return uint.TryParse(text.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) return uint.TryParse(text.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int signed)) { value = unchecked((uint)signed); return true; }
            value = 0; return false;
        }
        private static string[] Operands(string text)
        {
            if (text.Length == 0) return Array.Empty<string>();
            System.Collections.Generic.List<string> parts = new();
            int nesting = 0, last = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '[' || c == '{') nesting++;
                if (c == ']' || c == '}') nesting--;
                if (c == ',' && nesting == 0) { parts.Add(text.Substring(last, i - last).Trim()); last = i + 1; }
            }
            parts.Add(text.Substring(last).Trim());
            return parts.ToArray();
        }
        private static string RegisterList(uint value)
        {
            StringBuilder text = new("{");
            for (int i = 0, first = 1; i < 16; i++)
                if ((value & (1u << i)) != 0) { if (first == 0) text.Append(", "); text.Append(RegisterText(i)); first = 0; }
            return text.Append('}').ToString();
        }
        private static int CoprocessorNumber(string value, char prefix)
        {
            if (value.Length < 2 || char.ToLowerInvariant(value[0]) != prefix || !int.TryParse(value.AsSpan(1), out int number) || (uint)number > 15u) return -1;
            return number;
        }
        private static bool ParseRegisterList(string text, out uint mask)
        {
            mask = 0; text = text.Trim();
            if (!text.StartsWith("{") || !text.EndsWith("}")) return false;
            text = text.Substring(1, text.Length - 2);
            if (string.IsNullOrWhiteSpace(text)) return true;
            foreach (string part in text.Split(','))
            {
                int range = part.IndexOf('-');
                int reg = GetRegVal(range < 0 ? part : part[..range]), last = range < 0 ? reg : GetRegVal(part[(range + 1)..]);
                if (reg < 0 || last < reg) return false;
                for (; reg <= last; reg++) mask |= 1u << reg;
            }
            return true;
        }
        private static string Operand2Text(uint word)
        {
            if ((word & 0x02000000u) != 0)
            {
                uint immediate = RotateRight(word & 255u, (int)((word >> 8) & 15) * 2);
                return HexText(immediate);
            }
            string result = RegisterText((int)(word & 15));
            string shift = ShiftText[(word >> 5) & 3];
            if ((word & 16u) != 0) return result + ", " + shift + " " + RegisterText((int)((word >> 8) & 15));
            int amount = (int)((word >> 7) & 31);
            if (amount == 0 && (word & 0x60u) == 0) return result;
            if (amount == 0 && shift == "ror") return result + ", rrx";
            if (amount == 0) amount = 32;
            return result + ", " + shift + " #" + amount;
        }
        private static bool ParseOperand2(string[] fields, int first, out uint bits)
        {
            bits = 0;
            if (fields.Length <= first) return false;
            string value = fields[first];
            if (value.StartsWith("#"))
            {
                if (fields.Length != first + 1 || !Number(value, out uint number)) return false;
                for (int rotation = 0; rotation < 16; rotation++)
                {
                    uint rotated = RotateRight(number, (32 - 2 * rotation) & 31);
                    if (rotated <= 255) { bits = 0x02000000u | (uint)(rotation << 8) | rotated; return true; }
                }
                return false;
            }
            int rm = GetRegVal(value);
            if (rm < 0) return false;
            bits = (uint)rm;
            if (fields.Length == first + 1) return true;
            if (fields.Length != first + 2) return false;
            string[] pieces = fields[first + 1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (pieces.Length == 1 && pieces[0].Equals("rrx", StringComparison.OrdinalIgnoreCase)) { bits |= 0x60u; return true; }
            if (pieces.Length != 2) return false;
            int kind = Array.FindIndex(ShiftText, s => s.Equals(pieces[0], StringComparison.OrdinalIgnoreCase));
            if (kind < 0) return false;
            bits |= (uint)kind << 5;
            if (pieces[1].StartsWith("#"))
            {
                if (!Number(pieces[1], out uint amount) || amount > 32 || (amount == 32 && kind == 0)) return false;
                bits |= (amount & 31) << 7;
                return true;
            }
            int rs = GetRegVal(pieces[1]);
            if (rs < 0) return false;
            bits |= 0x10u | ((uint)rs << 8);
            return true;
        }
        private static string MemoryText(uint word, bool halfword)
        {
            int rn = (int)((word >> 16) & 15);
            bool pre = (word & 0x01000000u) != 0, up = (word & 0x00800000u) != 0, wb = (word & 0x00200000u) != 0;
            uint imm = halfword ? (((word >> 8) & 15u) << 4) | (word & 15u) : word & 4095u;
            string offset = halfword && (word & 0x00400000u) == 0 ? RegisterText((int)(word & 15)) :
                !halfword && (word & 0x02000000u) != 0 ? Operand2Text(word & ~0x02000000u) : HexText(imm);
            bool immediate = halfword ? (word & 0x00400000u) != 0 : (word & 0x02000000u) == 0;
            if (!up) offset = "-" + offset;
            string address = "[" + RegisterText(rn);
            if (pre) return address + (immediate && imm == 0 && up ? "" : ", " + offset) + "]" + (wb ? "!" : "");
            return address + "], " + offset;
        }
        private static bool ParseMemory(string source, bool halfword, out uint bits)
        {
            bits = 0;
            Match match = Regex.Match(source, @"^\[\s*(\w+)\s*(?:,\s*([\-]?(?:#\$?[0-9A-Fa-fx]+|\w+)(?:\s*,\s*(?:rrx|\w+\s+#\w+))?))?\s*\](!)?(?:\s*,\s*([\-]?(?:#\$?[0-9A-Fa-fx]+|\w+)(?:\s*,\s*(?:rrx|\w+\s+#\w+))?))?$", RegexOptions.IgnoreCase);
            if (!match.Success) return false;
            int rn = GetRegVal(match.Groups[1].Value);
            if (rn < 0) return false;
            bits = (uint)rn << 16;
            bool pre = match.Groups[4].Value.Length == 0;
            if (pre) bits |= 0x01000000u;
            if (match.Groups[3].Success) bits |= 0x00200000u;
            string off = pre ? match.Groups[2].Value : match.Groups[4].Value;
            if (!off.StartsWith("-")) bits |= 0x00800000u;
            else off = off.Substring(1);
            if (off.Length == 0) off = "#0";
            string[] shifted = off.Split(',', StringSplitOptions.TrimEntries);
            if (shifted.Length == 2)
            {
                if (halfword || !ParseOperand2(shifted, 0, out uint shift)) return false;
                bits |= 0x02000000u | shift; return true;
            }
            int rm = GetRegVal(off);
            if (rm >= 0)
            {
                if (halfword) { bits |= (uint)rm; return true; }
                bits |= 0x02000000u | (uint)rm; return true;
            }
            if (!Number(off, out uint immediate)) return false;
            if (halfword)
            {
                if (immediate > 255) return false;
                bits |= 0x00400000u | ((immediate & 240u) << 4) | (immediate & 15u);
            }
            else
            {
                if (immediate > 4095) return false;
                bits |= immediate;
            }
            return true;
        }

        public static uint Assemble(string strInstruction)
        {
            if (string.IsNullOrWhiteSpace(strInstruction)) return uint.MaxValue;
            string input = strInstruction.Trim();
            int blank = input.IndexOf(' ');
            string op = blank < 0 ? input : input.Substring(0, blank);
            string[] args = Operands(blank < 0 ? "" : input.Substring(blank + 1));
            foreach (AssemblyStruct instruction in Instructions)
            {
                string name = instruction.Instruction;
                if (!op.StartsWith(name, StringComparison.OrdinalIgnoreCase)) continue;
                string suffix = op.Substring(name.Length).ToLowerInvariant();
                string blockMode = "";
                if ((name == "LDM" || name == "STM") && suffix.Length >= 2)
                {
                    string last = suffix.Substring(suffix.Length - 2);
                    if (last == "ia" || last == "ib" || last == "da" || last == "db")
                    {
                        blockMode = last;
                        suffix = suffix.Substring(0, suffix.Length - 2);
                    }
                }
                string dspSelector = "";
                if ((name == "SMLA" || name == "SMLAL" || name == "SMUL" || name == "SMULW" || name == "SMLAW") && suffix.Length > 0)
                {
                    int count = name == "SMULW" || name == "SMLAW" ? 1 : 2;
                    if (suffix.Length >= count)
                    {
                        string trailing = suffix.Substring(suffix.Length - count);
                        if ((count == 1 ? trailing[0] == 'b' || trailing[0] == 't' : (trailing[0] == 'b' || trailing[0] == 't') && (trailing[1] == 'b' || trailing[1] == 't')))
                        {
                            dspSelector = trailing;
                            suffix = suffix.Substring(0, suffix.Length - count);
                        }
                    }
                }
                bool user = false, wide = false;
                if ((name == "LDR" || name == "STR" || name == "LDRB" || name == "STRB") && suffix.StartsWith('t'))
                {
                    user = true;
                    suffix = suffix.Substring(1);
                }
                int cond = Array.FindIndex(ConditionsText, c => c == suffix);
                if (cond < 0 && (name == "LDC" || name == "STC") && suffix.StartsWith('l'))
                {
                    wide = true;
                    cond = Array.FindIndex(ConditionsText, c => c == suffix.Substring(1));
                }
                bool setFlags = false;
                if (cond < 0 && suffix.EndsWith("s", StringComparison.Ordinal) && name != "TST" && name != "TEQ" && name != "CMP" && name != "CMN")
                {
                    cond = Array.FindIndex(ConditionsText, c => c == suffix.Substring(0, suffix.Length - 1));
                    setFlags = cond >= 0;
                }
                if (cond < 0) continue;
                foreach (AssemblyForm form in instruction.Syntaxes)
                {
                    if (form.Thumb) continue;
                    uint word = form.u32Value | ((uint)(form.Form == "PLD" || form.Form == "BRANCHX" ? 15 : cond) << 28);
                    if (setFlags) word |= 0x00100000u;
                    int rd, rn, rm, rs;
                    switch (form.Form)
                    {
                        case "DP":
                            bool test = name == "TST" || name == "TEQ" || name == "CMP" || name == "CMN";
                            bool move = name == "MOV" || name == "MVN";
                            int count = test || move ? 1 : 2;
                            if (args.Length < count + 1) break;
                            int reg0 = GetRegVal(args[0]);
                            if (reg0 < 0) break;
                            if (test) { word |= (uint)reg0 << 16; word |= 0x00100000u; }
                            else if (move) word |= (uint)reg0 << 12;
                            else { rn = GetRegVal(args[1]); if (rn < 0) break; word |= ((uint)reg0 << 12) | ((uint)rn << 16); }
                            if (!ParseOperand2(args, count, out uint operand2)) break;
                            word |= operand2;
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "BRANCH":
                            if (args.Length != 1 || !Number(args[0], out uint rel) || (rel & 3) != 0) break;
                            word |= (rel >> 2) & 0xFFFFFFu;
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "BRANCHX":
                            if (args.Length != 1 || !Number(args[0], out uint branchX) || (branchX & 1) != 0) break;
                            word = (word & 0xFE000000u) | ((branchX >> 2) & 0xFFFFFFu) | ((branchX & 2) << 23);
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "BX":
                            if (args.Length != 1 || (rm = GetRegVal(args[0])) < 0) break;
                            word |= (uint)rm;
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "SWI":
                            if (args.Length != 1 || !Number(args[0], out uint swi) || swi > 0xFFFFFF) break;
                            word |= swi;
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "MEM": case "HWD":
                            if (args.Length < 2 || args.Length > 4 || (rd = GetRegVal(args[0])) < 0 || !ParseMemory(string.Join(", ", args, 1, args.Length - 1), form.Form == "HWD", out uint addr)) break;
                            word |= (uint)rd << 12;
                            if (user && (addr & 0x01000000u) != 0) break;
                            word |= addr | (user ? 0x00200000u : 0);
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "MUL": case "MULL":
                            if (dspSelector.Length != 0) break;
                            if (args.Length != (form.Form == "MULL" || name == "MLA" ? 4 : 3)) break;
                            rd = GetRegVal(args[0]); rn = GetRegVal(args[1]); rm = GetRegVal(args[2]);
                            if (rd < 0 || rn < 0 || rm < 0) break;
                            if (form.Form == "MULL")
                            {
                                rs = GetRegVal(args[3]); if (rs < 0) break;
                                word |= ((uint)rd << 12) | ((uint)rn << 16) | (uint)rm | ((uint)rs << 8);
                            }
                            else
                            {
                                word |= ((uint)rd << 16) | (uint)rn | ((uint)rm << 8);
                                if (name == "MLA") { rs = GetRegVal(args[3]); if (rs < 0) break; word |= (uint)rs << 12; }
                            }
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "CLZ":
                            if (args.Length != 2 || (rd = GetRegVal(args[0])) < 0 || (rm = GetRegVal(args[1])) < 0) break;
                            word |= ((uint)rd << 12) | (uint)rm;
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "Q":
                            if (args.Length != 3 || (rd = GetRegVal(args[0])) < 0 || (rm = GetRegVal(args[1])) < 0 || (rn = GetRegVal(args[2])) < 0) break;
                            word |= ((uint)rd << 12) | (uint)rm | ((uint)rn << 16);
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "BKPT":
                            if (args.Length != 1 || !Number(args[0], out uint num) || num > 0xFFFF) break;
                            word |= ((num >> 4) << 8) | (num & 15);
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "BLOCK":
                            if (args.Length != 2 || blockMode.Length != 2) break;
                            bool writeback = args[0].EndsWith("!", StringComparison.Ordinal);
                            string baseText = writeback ? args[0].Substring(0, args[0].Length - 1) : args[0];
                            rn = GetRegVal(baseText);
                            if (rn < 0) break;
                            bool userBank = args[1].EndsWith("^", StringComparison.Ordinal);
                            string registerText = userBank ? args[1].Substring(0, args[1].Length - 1) : args[1];
                            if (!ParseRegisterList(registerText, out uint registerMask)) break;
                            word |= (uint)rn << 16 | registerMask;
                            if (blockMode[0] == 'i') word |= 0x00800000u;
                            if (blockMode[1] == 'b') word |= 0x01000000u;
                            if (writeback) word |= 0x00200000u;
                            if (userBank) word |= 0x00400000u;
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "MRS":
                            if (args.Length != 2 || (rd = GetRegVal(args[0])) < 0) break;
                            if (!args[1].Equals("cpsr", StringComparison.OrdinalIgnoreCase) && !args[1].Equals("spsr", StringComparison.OrdinalIgnoreCase)) break;
                            word |= (uint)rd << 12 | (args[1].Equals("spsr", StringComparison.OrdinalIgnoreCase) ? 0x00400000u : 0);
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "MSR":
                            if (args.Length != 2 || args[0].Length != 6 || args[0][4] != '_' || !Number("$" + args[0].Substring(5), out uint fields) || fields > 15) break;
                            if (!args[0].StartsWith("cpsr", StringComparison.OrdinalIgnoreCase) && !args[0].StartsWith("spsr", StringComparison.OrdinalIgnoreCase)) break;
                            if (!ParseOperand2(args, 1, out uint statusOperand)) break;
                            word |= fields << 16 | statusOperand | (args[0].StartsWith("spsr", StringComparison.OrdinalIgnoreCase) ? 0x00400000u : 0);
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "SWP":
                            if (args.Length != 3 || (rd = GetRegVal(args[0])) < 0 || (rm = GetRegVal(args[1])) < 0) break;
                            string swapAddress = args[2].Trim();
                            if (!swapAddress.StartsWith("[") || !swapAddress.EndsWith("]")) break;
                            rn = GetRegVal(swapAddress.Substring(1, swapAddress.Length - 2).Trim());
                            if (rn < 0) break;
                            word |= (uint)rd << 12 | (uint)rn << 16 | (uint)rm;
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "CPDP": case "CPMOVE": case "CPMEM":
                            if (form.Form == "CPMEM")
                            {
                                if (wide) word |= 0x00400000u;
                                if (args.Length != 3 && args.Length != 4) break;
                                int cop = CoprocessorNumber(args[0], 'p'), cd = CoprocessorNumber(args[1], 'c');
                                if (cop < 0 || cd < 0) break;
                                string address = args.Length == 4 ? args[2] + ", " + args[3] : args[2];
                                if (args.Length == 4 && args[3].StartsWith("{", StringComparison.Ordinal))
                                {
                                    string option = args[3].Trim();
                                    if (!option.EndsWith("}", StringComparison.Ordinal) || !Number(option.Substring(1, option.Length - 2), out uint number) || number > 255) break;
                                    string baseRegister = args[2].Trim();
                                    if (!baseRegister.StartsWith("[", StringComparison.Ordinal) || !baseRegister.EndsWith("]", StringComparison.Ordinal)) break;
                                    rn = GetRegVal(baseRegister.Substring(1, baseRegister.Length - 2).Trim());
                                    if (rn < 0) break;
                                    word |= (uint)cop << 8 | (uint)cd << 12 | (uint)rn << 16 | 0x00800000u | number;
                                }
                                else
                                {
                                    if (!ParseMemory(address, false, out uint cpAddress)) break;
                                    uint byteOffset = cpAddress & 0xFFFu;
                                    if (byteOffset > 1020u || (byteOffset & 3u) != 0) break;
                                    if ((cpAddress & 0x01000000u) == 0) cpAddress |= 0x00200000u;
                                    word |= (uint)cop << 8 | (uint)cd << 12 | (cpAddress & 0x01AF0000u) | (byteOffset >> 2);
                                }
                            }
                            else if (form.Form == "CPDP")
                            {
                                if (args.Length != 6) break;
                                int cop = CoprocessorNumber(args[0], 'p'), cd = CoprocessorNumber(args[2], 'c'), cn = CoprocessorNumber(args[3], 'c'), cm = CoprocessorNumber(args[4], 'c');
                                if (cop < 0 || cd < 0 || cn < 0 || cm < 0 || !Number(args[1], out uint op1) || op1 > 15 || !Number(args[5], out uint op2) || op2 > 7) break;
                                word |= (uint)cop << 8 | (uint)cd << 12 | (uint)cn << 16 | (uint)cm | op1 << 20 | op2 << 5;
                            }
                            else
                            {
                                if (args.Length != 6) break;
                                int cop = CoprocessorNumber(args[0], 'p'), cn = CoprocessorNumber(args[3], 'c'), cm = CoprocessorNumber(args[4], 'c');
                                rd = GetRegVal(args[2]);
                                if (cop < 0 || cn < 0 || cm < 0 || rd < 0 || !Number(args[1], out uint op1) || op1 > 7 || !Number(args[5], out uint op2) || op2 > 7) break;
                                word |= (uint)cop << 8 | (uint)rd << 12 | (uint)cn << 16 | (uint)cm | op1 << 21 | op2 << 5;
                            }
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "SMLA": case "SMLALXY": case "SMUL": case "SMLAW": case "SMULW":
                            if (dspSelector.Length == 0) break;
                            int wanted = form.Form == "SMLALXY" || form.Form == "SMLA" || form.Form == "SMLAW" ? 4 : 3;
                            if (args.Length != wanted) break;
                            int ar0 = GetRegVal(args[0]), ar1 = GetRegVal(args[1]), ar2 = GetRegVal(args[2]);
                            if (ar0 < 0 || ar1 < 0 || ar2 < 0) break;
                            if (form.Form == "SMLALXY")
                            {
                                int ar3 = GetRegVal(args[3]); if (ar3 < 0) break;
                                word |= (uint)ar0 << 12 | (uint)ar1 << 16 | (uint)ar2 | (uint)ar3 << 8;
                            }
                            else
                            {
                                word |= (uint)ar0 << 16 | (uint)ar1 | (uint)ar2 << 8;
                                if (wanted == 4) { int ar3 = GetRegVal(args[3]); if (ar3 < 0) break; word |= (uint)ar3 << 12; }
                            }
                            if (dspSelector[0] == 't') word |= form.Form == "SMLAW" || form.Form == "SMULW" ? 0x40u : 0x20u;
                            if (dspSelector.Length == 2 && dspSelector[1] == 't') word |= 0x40u;
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                        case "PLD":
                            if (args.Length != 1 || !ParseMemory(args[0], false, out uint pldAddress)) break;
                            word |= pldAddress;
                            if (FetchARM(word) == InstrToIndex(name)) return word;
                            break;
                    }
                }
            }
            return uint.MaxValue;
        }
        public static ushort AssembleThumb(string strInstruction)
        {
            if (string.IsNullOrWhiteSpace(strInstruction)) return ushort.MaxValue;
            string input = strInstruction.Trim();
            int blank = input.IndexOf(' ');
            string op = blank < 0 ? input : input.Substring(0, blank);
            string[] args = Operands(blank < 0 ? "" : input.Substring(blank + 1));
            string actual = op;
            if (op.Equals("BL.HI", StringComparison.OrdinalIgnoreCase) || op.Equals("BL.LO", StringComparison.OrdinalIgnoreCase)) actual = "BL";
            if (op.Equals("BLX.LO", StringComparison.OrdinalIgnoreCase)) actual = "BLX";
            int cond = -1;
            if (op.Length >= 3 && op.StartsWith("B", StringComparison.OrdinalIgnoreCase) && !op.Equals("BL", StringComparison.OrdinalIgnoreCase))
            {
                for (int i = 0; i < 14; i++)
                    if (op.Substring(1).Equals(ConditionsText[i], StringComparison.OrdinalIgnoreCase)) { cond = i; actual = "B"; break; }
            }
            int index = InstrToIndex(actual);
            if (index < 0) return ushort.MaxValue;
            foreach (AssemblyForm form in Instructions[index].Syntaxes)
            {
                if (!form.Thumb) continue;
                uint word = form.u32Value;
                int rd, rn, rs;
                uint imm;
                switch (form.Form)
                {
                    case "T_SHIFT":
                        if (args.Length != 3 || (rd = GetRegVal(args[0])) < 0 || rd > 7 || (rn = GetRegVal(args[1])) < 0 || rn > 7 || !Number(args[2], out imm) || (actual.Equals("LSL", StringComparison.OrdinalIgnoreCase) ? imm > 31 : imm - 1 > 31)) break;
                        word |= (uint)rd | ((uint)rn << 3) | ((imm & 31) << 6);
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_ADDSUB":
                        if (args.Length != 3 || (rd = GetRegVal(args[0])) < 0 || rd > 7 || (rn = GetRegVal(args[1])) < 0 || rn > 7) break;
                        if (args[2].StartsWith("#"))
                        {
                            if (!Number(args[2], out imm) || imm > 7) break;
                            word |= 0x400u | (imm << 6);
                        }
                        else { rs = GetRegVal(args[2]); if (rs < 0 || rs > 7) break; word |= (uint)rs << 6; }
                        word |= (uint)rd | ((uint)rn << 3);
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_IMM8":
                        if (args.Length != 2 || (rd = GetRegVal(args[0])) < 0 || rd > 7 || !Number(args[1], out imm) || imm > 255) break;
                        word |= ((uint)rd << 8) | imm;
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_ALU":
                        if (args.Length != 2 || (rd = GetRegVal(args[0])) < 0 || rd > 7 || (rn = GetRegVal(args[1])) < 0 || rn > 7) break;
                        word |= (uint)rd | ((uint)rn << 3);
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_HI":
                        if ((actual == "BX" && args.Length != 1) || (actual != "BX" && args.Length != 2)) break;
                        rs = GetRegVal(args[actual == "BX" ? 0 : 1]);
                        if (rs < 0) break;
                        rd = actual == "BX" ? 0 : GetRegVal(args[0]);
                        if (rd < 0) break;
                        word |= (uint)(rd & 7) | ((uint)(rs & 7) << 3) | ((uint)(rd & 8) << 4) | ((uint)(rs & 8) << 3);
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_BLXREG":
                        if (args.Length != 1 || (rs = GetRegVal(args[0])) < 0) break;
                        word |= (uint)rs << 3;
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_REGMEM": case "T_IMMMEM": case "T_HMEM":
                        if (args.Length != 2 || (rd = GetRegVal(args[0])) < 0 || rd > 7) break;
                        string[] mem = args[1].Trim().TrimStart('[').TrimEnd(']').Split(',', StringSplitOptions.TrimEntries);
                        if (mem.Length != 2 || (rn = GetRegVal(mem[0])) < 0 || rn > 7) break;
                        if (form.Form == "T_REGMEM")
                        {
                            rs = GetRegVal(mem[1]); if (rs < 0 || rs > 7) break;
                            word |= (uint)rs << 6;
                        }
                        else
                        {
                            int factor = form.Form == "T_HMEM" ? 2 : actual.EndsWith("B", StringComparison.Ordinal) ? 1 : 4;
                            if (!Number(mem[1], out imm) || imm % factor != 0 || imm / factor > 31) break;
                            word |= (imm / (uint)factor) << 6;
                        }
                        word |= (uint)rd | ((uint)rn << 3);
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_PC": case "T_SPMEM": case "T_ADDPC": case "T_ADDSP":
                        if (args.Length < 2 || (rd = GetRegVal(args[0])) < 0 || rd > 7) break;
                        string immediateText = args[args.Length - 1];
                        if (form.Form == "T_ADDPC" || form.Form == "T_ADDSP")
                        {
                            string expectedBase = form.Form == "T_ADDPC" ? "pc" : "sp";
                            if (args.Length != 3 || !args[1].Equals(expectedBase, StringComparison.OrdinalIgnoreCase)) break;
                        }
                        else if (args.Length != 2) break;
                        if (form.Form == "T_PC" || form.Form == "T_SPMEM")
                        {
                            string expectedBase = form.Form == "T_PC" ? "pc" : "sp";
                            string memText = immediateText.Trim();
                            if (!memText.StartsWith("[") || !memText.EndsWith("]")) break;
                            string[] components = memText.Substring(1, memText.Length - 2).Split(',', StringSplitOptions.TrimEntries);
                            if (components.Length != 2 || !components[0].Equals(expectedBase, StringComparison.OrdinalIgnoreCase)) break;
                            immediateText = components[1];
                        }
                        if (!Number(immediateText, out imm) || imm % 4 != 0 || imm / 4 > 255) break;
                        word |= (uint)rd << 8 | (imm / 4);
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_SPADJ":
                        if (args.Length != 2 || !args[0].Equals("sp", StringComparison.OrdinalIgnoreCase) || !Number(args[1], out imm) || imm % 4 != 0 || imm / 4 > 127) break;
                        word |= imm / 4;
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_STACK":
                        if (args.Length != 1 || !ParseRegisterList(args[0], out uint stack)) break;
                        uint high = actual == "POP" ? 1u << 15 : 1u << 14;
                        if ((stack & ~(0xFFu | high)) != 0) break;
                        word |= (stack & 255u) | ((stack & high) != 0 ? 0x100u : 0);
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_BLOCK":
                        if (args.Length != 2 || !args[0].EndsWith("!", StringComparison.Ordinal)) break;
                        rn = GetRegVal(args[0].Substring(0, args[0].Length - 1));
                        if (rn < 0 || rn > 7 || !ParseRegisterList(args[1], out uint regs) || regs > 255) break;
                        word |= (uint)rn << 8 | regs;
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_BCOND":
                        if (cond < 0 || args.Length != 1 || !Number(args[0], out imm) || (imm & 1) != 0) break;
                        word |= ((uint)cond << 8) | ((imm >> 1) & 255u);
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_B":
                        if (cond >= 0 || args.Length != 1 || !Number(args[0], out imm) || (imm & 1) != 0) break;
                        word |= (imm >> 1) & 2047u;
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_BLHI": case "T_BLLO": case "T_BLXLO":
                        if ((form.Form == "T_BLHI" && !op.Equals("BL.HI", StringComparison.OrdinalIgnoreCase)) ||
                            (form.Form == "T_BLLO" && !op.Equals("BL.LO", StringComparison.OrdinalIgnoreCase)) ||
                            (form.Form == "T_BLXLO" && !op.Equals("BLX.LO", StringComparison.OrdinalIgnoreCase))) break;
                        if (args.Length != 1 || !Number(args[0], out imm) || imm > 2047) break;
                        word |= imm;
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                    case "T_SWI": case "T_BKPT":
                        if (args.Length != 1 || !Number(args[0], out imm) || imm > 255) break;
                        word |= imm;
                        if (FetchThumb((ushort)word) == index) return (ushort)word;
                        break;
                }
            }
            return ushort.MaxValue;
        }
    }
}
