using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;

namespace Processors
{
    public static partial class R5900
    {
        public static uint Assemble(string strInstruction)
        {
            string[] sp = (strInstruction + " ").Split(' ');
            if (sp[0].StartsWith("//"))
                return 0;

            if (sp[0].ToLower() == "nop")
            {
                return 0;
            }

            int index = InstrToIndex(sp[0], Instructions);
            if (index < 0)
                return MacroAsm.Assemble(strInstruction);

            var E = Instructions[index];
            if (E.RegisterCount == 0)
                return E.u32Value;
            string syntax = E.Syntax;
            int l = 0;
            while (l != syntax.Length)
            {
                l = syntax.Length;

                syntax = syntax.Replace("(", " ");
                syntax = syntax.Replace(")", " ");
                syntax = syntax.Replace(",", " ");
                syntax = syntax.Replace("  ", " ");
            }
            l = 0;
            while (l != strInstruction.Length)
            {
                l = strInstruction.Length;

                strInstruction = strInstruction.Replace("(", " ");
                strInstruction = strInstruction.Replace(")", " ");
                strInstruction = strInstruction.Replace(",", " ");
                strInstruction = strInstruction.Replace("  ", " ");
            }

            uint val = E.u32Value;
            string[] syns = syntax.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string[] args = strInstruction.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            // The longer form: jalr rd, rs; mfc0 rt, reg, sel.
            if (args.Length == syns.Length + 1 && E.Syntax2 != null)
                syns = E.Syntax2.Replace(",", " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (args.Length != syns.Length)
                return uint.MaxValue;
            // What a form leaves out is as RegDefault has it: jalr rs links to ra.
            if (E.RegDefault != null && Array.IndexOf(syns, E.RegDefault[0]) < 0)
                val |= uint.Parse(E.RegDefault[1]) << (int)E.RegShiftAmount[Array.IndexOf(E.RegOrder, E.RegDefault[0])];
            for (int s = 1; s < syns.Length; s++)
            {
                int reg = 0;
                long imm = 0;

                switch (syns[s])
                {
                    case "rs":
                    case "base":
                        reg = GetEERegVal(args[s]);
                        val |= (uint)reg << 21;
                        break;
                    case "rt":
                        reg = GetEERegVal(args[s]);
                        val |= (uint)reg << 16;
                        break;
                    case "rd":
                        reg = GetEERegVal(args[s]);
                        val |= (uint)reg << 11;
                        break;
                    case "reg":
                        reg = GetCOP0RegVal(args[s]);
                        val |= (uint)reg << 11;
                        break;
                    case "fd":
                        reg = GetCOP1RegVal(args[s]);
                        val |= (uint)reg << 6;
                        break;
                    case "fs":
                        reg = GetCOP1RegVal(args[s]);
                        val |= (uint)reg << 11;
                        break;
                    case "ft":
                        reg = GetCOP1RegVal(args[s]);
                        val |= (uint)reg << 16;
                        break;
                    case "sel":
                        if (!Number(args[s], 0, 7, out imm)) return uint.MaxValue;
                        val |= (uint)imm;
                        break;
                    case "sa":
                        if (!Number(args[s], 0, 31, out imm)) return uint.MaxValue;
                        val |= (uint)imm << 6;
                        break;
                    case "cvar":
                    case "hint":
                        if (syns[s] == "cvar" && GetCACHEVarVal(args[s]) >= 0) imm = GetCACHEVarVal(args[s]);
                        else if (!Number(args[s], 0, 31, out imm)) return uint.MaxValue;
                        val |= (uint)imm << 16;
                        break;
                    case "immediate":
                    case "offset":
                        if (!Number(args[s], -0x8000, 0xFFFF, out imm)) return uint.MaxValue;
                        val |= (uint)imm & 0xFFFF;
                        break;
                    case "code":
                        if (!Number(args[s], 0, syns.Length > 2 ? 0x3FF : 0xFFFFF, out imm)) return uint.MaxValue;
                        val |= (uint)imm << 6;
                        break;
                    case "target":
                        if (!Number(args[s], 0, uint.MaxValue, out imm) || (imm & 3) != 0) return uint.MaxValue;
                        val |= (uint)imm / 4 & 0x03FFFFFF;
                        break;
                    default:
                        break;
                }
                if ((uint)reg > 31)
                    return uint.MaxValue;
            }

            return val;
        }
        private static bool Number(string text, long least, long most, out long value)
        {
            bool negative = text.StartsWith('-');
            if (negative) text = text.Substring(1);
            bool hex = text.StartsWith('$') || text.StartsWith("0x", StringComparison.OrdinalIgnoreCase);
            bool valid = hex ? long.TryParse(text.Substring(text[0] == '$' ? 1 : 2), System.Globalization.NumberStyles.HexNumber, null, out value) : long.TryParse(text, out value);
            if (negative) value = -value;
            return valid && value >= least && value <= most;
        }
        public static int InstrToIndex(string Instruction, AssemblyStruct[] asmOps)
        {
            string strIn = Instruction.ToUpper();
            int low = 0;
            int high = asmOps.Length - 1;

            while (low <= high)
            {
                int i = (low + high) / 2;
                switch (strIn.CompareTo(asmOps[i].Instruction))
                {
                    case -1:
                        high = i - 1;
                        break;
                    case 0:
                        return i;
                    case 1:
                        low = i + 1;
                        break;
                }
            }

            return -1;
        }
    }
}
