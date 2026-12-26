using System.Globalization;
using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class ARMv3
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchARM(uint word)
        {
            byte condition = (byte)(word >> 28);
            if (condition == 15) return INVALID;
            int key = (int)(((word >> 16) & 0xFF0u) | ((word >> 4) & 15));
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
            icache->iIndex = 0;
            return 4;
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
                string cmd = name + kind + ConditionsText[word >> 28];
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
    }
}
