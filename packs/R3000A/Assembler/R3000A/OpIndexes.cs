using System;
using System.Collections.Generic;
using System.Text;

namespace Processors
{
    public static partial class R3000A
    {
        public static class OpIndexes
        {
            public const int ASM_ADD = 0;
            public const int ASM_ADDI = 1; public const int ASM_ADDIU = 2; public const int ASM_ADDU = 3; public const int ASM_AND = 4; public const int ASM_ANDI = 5;
            public const int ASM_BC0F = 6; public const int ASM_BC0T = 7; public const int ASM_BEQ = 8; public const int ASM_BGEZ = 9; public const int ASM_BGEZAL = 10;
            public const int ASM_BGTZ = 11; public const int ASM_BLEZ = 12; public const int ASM_BLTZ = 13; public const int ASM_BLTZAL = 14; public const int ASM_BNE = 15;
            public const int ASM_BREAK = 16; public const int ASM_CACHE = 17; public const int ASM_DIV = 18; public const int ASM_DIVU = 19; public const int ASM_J = 20;
            public const int ASM_JAL = 21; public const int ASM_JALR = 22; public const int ASM_JR = 23; public const int ASM_LB = 24; public const int ASM_LBU = 25;
            public const int ASM_LH = 26; public const int ASM_LHU = 27; public const int ASM_LUI = 28; public const int ASM_LW = 29; public const int ASM_LWL = 30;
            public const int ASM_LWR = 31; public const int ASM_MFC0 = 32; public const int ASM_MFHI = 33; public const int ASM_MFLO = 34; public const int ASM_MTC0 = 35;
            public const int ASM_MTHI = 36; public const int ASM_MTLO = 37; public const int ASM_MULT = 38; public const int ASM_MULTU = 39; public const int ASM_NOR = 40;
            public const int ASM_OR = 41; public const int ASM_ORI = 42; public const int ASM_RFE = 43; public const int ASM_SB = 44; public const int ASM_SH = 45;
            public const int ASM_SLL = 46; public const int ASM_SLLV = 47; public const int ASM_SLT = 48; public const int ASM_SLTI = 49; public const int ASM_SLTIU = 50;
            public const int ASM_SLTU = 51; public const int ASM_SRA = 52; public const int ASM_SRAV = 53; public const int ASM_SRL = 54; public const int ASM_SRLV = 55;
            public const int ASM_SUB = 56; public const int ASM_SUBU = 57; public const int ASM_SW = 58; public const int ASM_SWL = 59; public const int ASM_SWR = 60;
            public const int ASM_SYSCALL = 61; public const int ASM_TEQ = 62; public const int ASM_TEQI = 63; public const int ASM_TGE = 64; public const int ASM_TGEI = 65;
            public const int ASM_TGEIU = 66; public const int ASM_TGEU = 67; public const int ASM_TLT = 68; public const int ASM_TLTI = 69; public const int ASM_TLTIU = 70;
            public const int ASM_TLTU = 71; public const int ASM_TNE = 72; public const int ASM_TNEI = 73; public const int ASM_XOR = 74; public const int ASM_XORI = 75;
            public static readonly string[] Instr = {
            "ADD",
            "ADDI", "ADDIU", "ADDU", "AND", "ANDI", "BC0F", "BC0T", "BEQ", "BGEZ", "BGEZAL", "BGTZ", "BLEZ", "BLTZ", "BLTZAL", "BNE", "BREAK", "CACHE", "DIV", "DIVU", "J",
            "JAL", "JALR", "JR", "LB", "LBU", "LH", "LHU", "LUI", "LW", "LWL", "LWR", "MFC0", "MFHI", "MFLO", "MTC0", "MTHI", "MTLO", "MULT", "MULTU", "NOR",
            "OR", "ORI", "RFE", "SB", "SH", "SLL", "SLLV", "SLT", "SLTI", "SLTIU", "SLTU", "SRA", "SRAV", "SRL", "SRLV", "SUB", "SUBU", "SW", "SWL", "SWR",
            "SYSCALL", "TEQ", "TEQI", "TGE", "TGEI", "TGEIU", "TGEU", "TLT", "TLTI", "TLTIU", "TLTU", "TNE", "TNEI", "XOR", "XORI", };
        }
    }
}
