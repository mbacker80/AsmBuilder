namespace Processors
{
    public static partial class SH4
    {
        public static class OpIndexes
        {
            public const int ASM_ADD = 0;
            public const int ASM_ADDC = 1;
            public const int ASM_ADDV = 2;
            public const int ASM_AND = 3;
            public const int ASM_AND_B = 4;
            public const int ASM_BF = 5;
            public const int ASM_BF_S = 6;
            public const int ASM_BRA = 7;
            public const int ASM_BRAF = 8;
            public const int ASM_BSR = 9;
            public const int ASM_BSRF = 10;
            public const int ASM_BT = 11;
            public const int ASM_BT_S = 12;
            public const int ASM_CLRMAC = 13;
            public const int ASM_CLRS = 14;
            public const int ASM_CLRT = 15;
            public const int ASM_CMP_EQ = 16;
            public const int ASM_CMP_GE = 17;
            public const int ASM_CMP_GT = 18;
            public const int ASM_CMP_HI = 19;
            public const int ASM_CMP_HS = 20;
            public const int ASM_CMP_PL = 21;
            public const int ASM_CMP_PZ = 22;
            public const int ASM_CMP_STR = 23;
            public const int ASM_DIV0S = 24;
            public const int ASM_DIV0U = 25;
            public const int ASM_DIV1 = 26;
            public const int ASM_DMULS_L = 27;
            public const int ASM_DMULU_L = 28;
            public const int ASM_DT = 29;
            public const int ASM_EXTS_B = 30;
            public const int ASM_EXTS_W = 31;
            public const int ASM_EXTU_B = 32;
            public const int ASM_EXTU_W = 33;
            public const int ASM_FABS = 34;
            public const int ASM_FADD = 35;
            public const int ASM_FCMP_EQ = 36;
            public const int ASM_FCMP_GT = 37;
            public const int ASM_FCNVDS = 38;
            public const int ASM_FCNVSD = 39;
            public const int ASM_FDIV = 40;
            public const int ASM_FIPR = 41;
            public const int ASM_FLDI0 = 42;
            public const int ASM_FLDI1 = 43;
            public const int ASM_FLDS = 44;
            public const int ASM_FLOAT = 45;
            public const int ASM_FMAC = 46;
            public const int ASM_FMOV = 47;
            public const int ASM_FMOV_S = 48;
            public const int ASM_FMUL = 49;
            public const int ASM_FNEG = 50;
            public const int ASM_FRCHG = 51;
            public const int ASM_FSCA = 52;
            public const int ASM_FSCHG = 53;
            public const int ASM_FSQRT = 54;
            public const int ASM_FSRRA = 55;
            public const int ASM_FSTS = 56;
            public const int ASM_FSUB = 57;
            public const int ASM_FTRC = 58;
            public const int ASM_FTRV = 59;
            public const int ASM_JMP = 60;
            public const int ASM_JSR = 61;
            public const int ASM_LDC = 62;
            public const int ASM_LDC_L = 63;
            public const int ASM_LDS = 64;
            public const int ASM_LDS_L = 65;
            public const int ASM_LDTLB = 66;
            public const int ASM_MAC_L = 67;
            public const int ASM_MAC_W = 68;
            public const int ASM_MOV = 69;
            public const int ASM_MOV_B = 70;
            public const int ASM_MOV_L = 71;
            public const int ASM_MOV_W = 72;
            public const int ASM_MOVA = 73;
            public const int ASM_MOVCA_L = 74;
            public const int ASM_MOVT = 75;
            public const int ASM_MUL_L = 76;
            public const int ASM_MULS_W = 77;
            public const int ASM_MULU_W = 78;
            public const int ASM_NEG = 79;
            public const int ASM_NEGC = 80;
            public const int ASM_NOP = 81;
            public const int ASM_NOT = 82;
            public const int ASM_OCBI = 83;
            public const int ASM_OCBP = 84;
            public const int ASM_OCBWB = 85;
            public const int ASM_OR = 86;
            public const int ASM_OR_B = 87;
            public const int ASM_PREF = 88;
            public const int ASM_ROTCL = 89;
            public const int ASM_ROTCR = 90;
            public const int ASM_ROTL = 91;
            public const int ASM_ROTR = 92;
            public const int ASM_RTE = 93;
            public const int ASM_RTS = 94;
            public const int ASM_SETS = 95;
            public const int ASM_SETT = 96;
            public const int ASM_SHAD = 97;
            public const int ASM_SHAL = 98;
            public const int ASM_SHAR = 99;
            public const int ASM_SHLD = 100;
            public const int ASM_SHLL = 101;
            public const int ASM_SHLL16 = 102;
            public const int ASM_SHLL2 = 103;
            public const int ASM_SHLL8 = 104;
            public const int ASM_SHLR = 105;
            public const int ASM_SHLR16 = 106;
            public const int ASM_SHLR2 = 107;
            public const int ASM_SHLR8 = 108;
            public const int ASM_SLEEP = 109;
            public const int ASM_STC = 110;
            public const int ASM_STC_L = 111;
            public const int ASM_STS = 112;
            public const int ASM_STS_L = 113;
            public const int ASM_SUB = 114;
            public const int ASM_SUBC = 115;
            public const int ASM_SUBV = 116;
            public const int ASM_SWAP_B = 117;
            public const int ASM_SWAP_W = 118;
            public const int ASM_TAS_B = 119;
            public const int ASM_TRAPA = 120;
            public const int ASM_TST = 121;
            public const int ASM_TST_B = 122;
            public const int ASM_XOR = 123;
            public const int ASM_XOR_B = 124;
            public const int ASM_XTRCT = 125;

            public static readonly string[] Instr =
            [
                "ADD", "ADDC", "ADDV", "AND", "AND.B", "BF", "BF/S", "BRA",
                "BRAF", "BSR", "BSRF", "BT", "BT/S", "CLRMAC", "CLRS", "CLRT",
                "CMP/EQ", "CMP/GE", "CMP/GT", "CMP/HI", "CMP/HS", "CMP/PL", "CMP/PZ", "CMP/STR",
                "DIV0S", "DIV0U", "DIV1", "DMULS.L", "DMULU.L", "DT", "EXTS.B", "EXTS.W",
                "EXTU.B", "EXTU.W", "FABS", "FADD", "FCMP/EQ", "FCMP/GT", "FCNVDS", "FCNVSD",
                "FDIV", "FIPR", "FLDI0", "FLDI1", "FLDS", "FLOAT", "FMAC", "FMOV",
                "FMOV.S", "FMUL", "FNEG", "FRCHG", "FSCA", "FSCHG", "FSQRT", "FSRRA",
                "FSTS", "FSUB", "FTRC", "FTRV", "JMP", "JSR", "LDC", "LDC.L",
                "LDS", "LDS.L", "LDTLB", "MAC.L", "MAC.W", "MOV", "MOV.B", "MOV.L",
                "MOV.W", "MOVA", "MOVCA.L", "MOVT", "MUL.L", "MULS.W", "MULU.W", "NEG",
                "NEGC", "NOP", "NOT", "OCBI", "OCBP", "OCBWB", "OR", "OR.B",
                "PREF", "ROTCL", "ROTCR", "ROTL", "ROTR", "RTE", "RTS", "SETS",
                "SETT", "SHAD", "SHAL", "SHAR", "SHLD", "SHLL", "SHLL16", "SHLL2",
                "SHLL8", "SHLR", "SHLR16", "SHLR2", "SHLR8", "SLEEP", "STC", "STC.L",
                "STS", "STS.L", "SUB", "SUBC", "SUBV", "SWAP.B", "SWAP.W", "TAS.B",
                "TRAPA", "TST", "TST.B", "XOR", "XOR.B", "XTRCT",
            ];
        }
    }
}
