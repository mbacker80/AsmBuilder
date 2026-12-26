using System.Globalization;
using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class ARM946ES
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchARM(uint word)
        {
            byte condition = (byte)(word >> 28);
            int key = (int)(((word >> 16) & 0xFF0u) | ((word >> 4) & 15));
            if (condition == 15)
            {
                byte unconditional = ARMUnconditionalPtr[(key << 4) | (int)((word >> 12) & 15)];
                return unconditional == 0 ? INVALID : unconditional - 1;
            }
            byte instruction = ARMOpcodePtr[key];
            if (instruction >= 128)
            {
                int page = instruction & 127;
                int sub = (int)((word >> 8) & 0xFFF);
                if (ARMPageBitsPtr[page] == 16) sub = (sub << 4) | (int)(word & 15);
                instruction = ARMSecondaryPtr[ARMPageOffsetsPtr[page] + sub];
            }
            return instruction == 0 ? INVALID : instruction - 1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchThumb(ushort word)
        {
            byte index = ThumbOpcodePtr[word >> 6];
            if ((word & 0xFF00) == 0x4700 && (word & 7) != 0) return INVALID;
            return index == 0 ? INVALID : index - 1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegsARM(uint word, int index, ICacheEntry* icache)
        {
            if (icache == null || (uint)index >= (uint)InstructionCount) return -1;
            icache->Index = (ushort)index;
            icache->Width = 4;
            icache->Mode = 0;
            icache->Raw32 = word;
            icache->Immediate = word & 0xFFFu;
            icache->Operand2 = word & 0xFFFu;
            icache->Rd = (byte)((word >> 12) & 15);
            icache->Rn = (byte)((word >> 16) & 15);
            icache->Rm = (byte)(word & 15);
            icache->Rs = (byte)((word >> 8) & 15);
            icache->Condition = (byte)(word >> 28);
            icache->Flags = (byte)((word >> 20) & 0x3F);
            icache->Format = (byte)((word >> 25) & 7);
            icache->Shift = (byte)((word >> 7) & 31);
            icache->RegList = word & 0xFFFFu;
            icache->AddressOffset = word & 0xFFFFFFu;
            icache->Flags2 = word & 0x0FFFFFFFu;
            icache->Reserved = 0;
            return 4;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegsThumb(ushort word, int index, ICacheEntry* icache)
        {
            if (icache == null || (uint)index >= (uint)InstructionCount) return -1;
            icache->Index = (ushort)index;
            icache->Width = 2;
            icache->Mode = 1;
            icache->Raw32 = word;
            icache->Format = ThumbFormatPtr[word >> 6];
            icache->Immediate = word & 0xFFu;
            icache->Operand2 = word & 0x7FFu;
            icache->Rd = (byte)(word & 7);
            icache->Rn = (byte)((word >> 3) & 7);
            icache->Rm = (byte)((word >> 6) & 7);
            icache->Rs = (byte)((word >> 3) & 7);
            icache->Condition = (byte)((word >> 8) & 15);
            icache->Flags = (byte)((word >> 8) & 0xFF);
            icache->Shift = (byte)((word >> 6) & 31);
            icache->RegList = word & 0xFFu;
            icache->AddressOffset = word & 0x7FFu;
            icache->Flags2 = word;
            icache->Reserved = 0;
            switch (icache->Format)
            {
                case 43: icache->Rd = (byte)(word & 7); icache->Rn = (byte)((word >> 3) & 7); icache->Immediate = (uint)(word >> 6) & 31u; break;
                case 27: icache->Immediate = (uint)(word >> 6) & 7u; icache->Flags = (byte)((word >> 9) & 3); break;
                case 39: icache->Rd = (byte)((word >> 8) & 7); icache->Immediate = word & 255u; break;
                case 28: icache->Rd = (byte)(word & 7); icache->Rn = (byte)((word >> 3) & 7); icache->Flags = (byte)((word >> 6) & 15); break;
                case 37: icache->Rd = (byte)((word & 7) | ((word >> 4) & 8)); icache->Rn = (byte)(((word >> 3) & 7) | ((word >> 3) & 8)); icache->Flags = (byte)((word >> 8) & 3); break;
                case 36: icache->Rd = (byte)((word & 7) | ((word >> 4) & 8)); icache->Rn = (byte)(((word >> 3) & 7) | ((word >> 3) & 8)); break;
                case 41: icache->Rd = (byte)((word >> 8) & 7); icache->Rn = 15; icache->Immediate = (uint)(word & 255) << 2; break;
                case 42: icache->Flags = (byte)((word >> 9) & 7); break;
                case 40: icache->Immediate = (uint)(word >> 6) & 31u; if ((word & 0x1000) == 0) icache->Immediate <<= 2; break;
                case 38: icache->Immediate = (uint)((word >> 6) & 31) << 1; break;
                case 45: icache->Rd = (byte)((word >> 8) & 7); icache->Rn = 13; icache->Immediate = (uint)(word & 255) << 2; break;
                case 25: icache->Rd = (byte)((word >> 8) & 7); icache->Rn = 15; icache->Immediate = (uint)(word & 255) << 2; break;
                case 26: icache->Rd = (byte)((word >> 8) & 7); icache->Rn = 13; icache->Immediate = (uint)(word & 255) << 2; break;
                case 44: icache->Rd = 13; icache->Rn = 13; icache->Immediate = (uint)(word & 127) << 2; break;
                case 46: icache->RegList = (uint)(word & 255) | (((uint)word & 0x100) << (((word & 0x0800) != 0) ? 7 : 6)); break;
                case 34: icache->Rn = (byte)((word >> 8) & 7); icache->RegList = word & 255u; break;
                case 30: icache->Immediate = unchecked((uint)((sbyte)(word & 255) << 1)); break;
                case 47: icache->Immediate = word & 255u; break;
                case 29: icache->Immediate = unchecked((uint)(((short)(word << 5)) >> 4)); break;
                case 32: icache->Immediate = unchecked((uint)(((int)(word & 0x7FF) << 21) >> 9)); break;
                case 33: icache->Immediate = (uint)(word & 0x7FF) << 1; break;
                case 35: icache->Immediate = (uint)(word & 0x7FF) << 1; break;
                case 31: icache->Immediate = word & 255u; break;
            }
            return 2;
        }
        public static string Disassemble(uint word)
        {
            int index = FetchARM(word);
            if (index < 0) return "illegal";
            string name = Instructions[index].Instruction;
            foreach (AssemblyForm form in Instructions[index].Syntaxes)
            {
                if (form.Thumb || (word & form.u32Mask) != form.u32Value) continue;
                // LDRT and its like, with user mode's access: post-indexed with the write-back bit. LDCL: a long transfer.
                string kind = form.Form == "MEM" && (word & 0x01200000u) == 0x00200000u ? "T" : form.Form == "CPMEM" && (word & 0x00400000u) != 0 ? "L" : "";
                string cmd = name + kind + ((word >> 28) == 15 ? "" : ConditionsText[word >> 28]);
                string rD = RegisterText((int)((word >> 12) & 15));
                string rN = RegisterText((int)((word >> 16) & 15));
                string rM = RegisterText((int)(word & 15));
                string rS = RegisterText((int)((word >> 8) & 15));
                bool sbit = (word & 0x00100000u) != 0;
                switch (form.Form)
                {
                    case "DP":
                        bool test = name == "TST" || name == "TEQ" || name == "CMP" || name == "CMN";
                        bool move = name == "MOV" || name == "MVN";
                        if (sbit && !test) cmd += "s";
                        return cmd + " " + (test ? rN : move ? rD : rD + ", " + rN) + ", " + Operand2Text(word);
                    case "BRANCH": return cmd + " " + SignedText(SignBits((int)(word & 0xFFFFFFu), 24) << 2);
                    case "BRANCHX": return cmd + " " + SignedText((SignBits((int)(word & 0xFFFFFFu), 24) << 2) | (int)((word >> 23) & 2u));
                    case "BX": return cmd + " " + rM;
                    case "SWI": return cmd + " " + HexText(word & 0xFFFFFFu);
                    // A register shifted by a register is undefined here.
                    case "MEM" when (word & 0x02000010u) == 0x02000010u: return "illegal";
                    case "MEM": case "HWD": return cmd + " " + rD + ", " + MemoryText(word, form.Form == "HWD");
                    case "BLOCK":
                        bool pre = (word & 0x01000000u) != 0, up = (word & 0x00800000u) != 0;
                        cmd += up ? (pre ? "ib" : "ia") : (pre ? "db" : "da");
                        return cmd + " " + rN + ((word & 0x00200000u) != 0 ? "!" : "") + ", " + RegisterList(word & 0xFFFFu) + ((word & 0x00400000u) != 0 ? "^" : "");
                    case "MUL": return cmd + (sbit ? "s" : "") + " " + RegisterText((int)((word >> 16) & 15)) + ", " + rM + ", " + rS + (name == "MLA" ? ", " + rD : "");
                    case "MULL": return cmd + (sbit ? "s" : "") + " " + rD + ", " + rN + ", " + rM + ", " + rS;
                    case "SWP": return cmd + " " + rD + ", " + rM + ", [" + rN + "]";
                    case "MRS": return cmd + " " + rD + ", " + (((word >> 22) & 1) != 0 ? "spsr" : "cpsr");
                    case "CLZ": return cmd + " " + rD + ", " + rM;
                    case "Q": return cmd + " " + rD + ", " + rM + ", " + rN;
                    case "BKPT": return cmd + " " + HexText((((word >> 8) & 0xFFFu) << 4) | (word & 15u));
                    case "MSR":
                        return cmd + " " + (((word & (1u << 22)) != 0 ? "spsr" : "cpsr") + "_" + (((word >> 16) & 15u).ToString("X", CultureInfo.InvariantCulture))) + ", " + Operand2Text(word);
                    case "CPDP":
                        return cmd + " p" + ((word >> 8) & 15) + ", #" + ((word >> 20) & 15) + ", c" + ((word >> 12) & 15) + ", c" + ((word >> 16) & 15) + ", c" + (word & 15) + ", #" + ((word >> 5) & 7);
                    case "CPMOVE":
                        return cmd + " p" + ((word >> 8) & 15) + ", #" + ((word >> 21) & 7) + ", " + rD + ", c" + ((word >> 16) & 15) + ", c" + (word & 15) + ", #" + ((word >> 5) & 7);
                    case "CPMEM":
                        bool cpPre = (word & 0x01000000u) != 0, cpUp = (word & 0x00800000u) != 0, cpWrite = (word & 0x00200000u) != 0;
                        string cpOffset = (cpUp ? "" : "-") + HexText((word & 255u) << 2);
                        string cpAddress;
                        if (cpPre) cpAddress = "[" + rN + ", " + cpOffset + "]" + (cpWrite ? "!" : "");
                        else if (cpWrite) cpAddress = "[" + rN + "], " + cpOffset;
                        else if (cpUp) cpAddress = "[" + rN + "], {" + (word & 255u) + "}";
                        else return "illegal";
                        return cmd + " p" + ((word >> 8) & 15) + ", c" + ((word >> 12) & 15) + ", " + cpAddress;
                    case "PLD": return cmd + " " + MemoryText(word, false);
                    case "SMLA": case "SMLALXY": case "SMUL":
                        cmd += ((word & 0x20u) != 0 ? "t" : "b") + ((word & 0x40u) != 0 ? "t" : "b");
                        if (form.Form == "SMLALXY") return cmd + " " + rD + ", " + rN + ", " + rM + ", " + rS;
                        return cmd + " " + rN + ", " + rM + ", " + rS + (form.Form == "SMLA" ? ", " + rD : "");
                    case "SMLAW": case "SMULW":
                        cmd += (word & 0x40u) != 0 ? "t" : "b";
                        return cmd + " " + rN + ", " + rM + ", " + rS + (form.Form == "SMLAW" ? ", " + rD : "");
                    default: return "unsupported " + cmd;
                }
            }
            return "illegal";
        }
        public static string DisassembleThumb(ushort word)
        {
            int index = FetchThumb(word);
            if (index < 0) return "illegal";
            string name = Instructions[index].Instruction;
            foreach (AssemblyForm form in Instructions[index].Syntaxes)
            {
                if (!form.Thumb || (word & form.u32Mask) != form.u32Value) continue;
                int rd = word & 7, rn = (word >> 3) & 7, rs = (word >> 6) & 7, imm5 = (word >> 6) & 31;
                string rD = RegisterText(rd), rN = RegisterText(rn), rS = RegisterText(rs);
                switch (form.Form)
                {
                    // Right by 0 is by 32.
                    case "T_SHIFT": return name + " " + rD + ", " + rN + ", #" + (imm5 == 0 && name != "LSL" ? 32 : imm5);
                    case "T_ADDSUB": return name + " " + rD + ", " + rN + ", " + ((word & 0x0400) != 0 ? "#" + rs : rS);
                    case "T_IMM8": return name + " " + RegisterText((word >> 8) & 7) + ", " + HexText((uint)(word & 255));
                    case "T_ALU": return name + " " + rD + ", " + rN;
                    case "T_HI":
                        int hd = (word & 7) | ((word >> 4) & 8);
                        int hs = ((word >> 3) & 7) | ((word >> 3) & 8);
                        return name == "BX" ? name + " " + RegisterText(hs) : name + " " + RegisterText(hd) + ", " + RegisterText(hs);
                    case "T_BLXREG": return name + " " + RegisterText((word >> 3) & 15);
                    case "T_REGMEM": return name + " " + rD + ", [" + rN + ", " + rS + "]";
                    case "T_IMMMEM":
                        int scale = name.EndsWith("B", StringComparison.Ordinal) ? 1 : 4;
                        return name + " " + rD + ", [" + rN + ", " + HexText((uint)(imm5 * scale)) + "]";
                    case "T_HMEM": return name + " " + rD + ", [" + rN + ", " + HexText((uint)(imm5 * 2)) + "]";
                    case "T_PC": return name + " " + RegisterText((word >> 8) & 7) + ", [pc, " + HexText((uint)(word & 255) << 2) + "]";
                    case "T_SPMEM": return name + " " + RegisterText((word >> 8) & 7) + ", [sp, " + HexText((uint)(word & 255) << 2) + "]";
                    case "T_ADDPC": return name + " " + RegisterText((word >> 8) & 7) + ", pc, " + HexText((uint)(word & 255) << 2);
                    case "T_ADDSP": return name + " " + RegisterText((word >> 8) & 7) + ", sp, " + HexText((uint)(word & 255) << 2);
                    case "T_SPADJ": return name + " sp, " + HexText((uint)(word & 127) << 2);
                    case "T_STACK":
                        uint stack = (uint)(word & 255) | ((word & 0x100) != 0 ? (1u << (name == "POP" ? 15 : 14)) : 0);
                        return name + " " + RegisterList(stack);
                    case "T_BLOCK": return name + " " + RegisterText((word >> 8) & 7) + "!, " + RegisterList((uint)(word & 255));
                    case "T_BCOND": return "B" + ConditionsText[(word >> 8) & 15] + " " + SignedText(SignBits(word & 255, 8) << 1);
                    case "T_B": return "B " + SignedText(SignBits(word & 2047, 11) << 1);
                    case "T_SWI": case "T_BKPT": return name + " " + HexText((uint)(word & 255));
                    case "T_BLHI": return "BL.HI " + HexText((uint)(word & 2047));
                    case "T_BLLO": return "BL.LO " + HexText((uint)(word & 2047));
                    case "T_BLXLO": return "BLX.LO " + HexText((uint)(word & 2047));
                    default: return "unsupported " + name;
                }
            }
            return "illegal";
        }
    }
}
