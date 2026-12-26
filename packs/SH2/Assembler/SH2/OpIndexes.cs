namespace Processors
{
    public static partial class SH2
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
            public const int ASM_CLRT = 14;
            public const int ASM_CMP_EQ = 15;
            public const int ASM_CMP_GE = 16;
            public const int ASM_CMP_GT = 17;
            public const int ASM_CMP_HI = 18;
            public const int ASM_CMP_HS = 19;
            public const int ASM_CMP_PL = 20;
            public const int ASM_CMP_PZ = 21;
            public const int ASM_CMP_STR = 22;
            public const int ASM_DIV0S = 23;
            public const int ASM_DIV0U = 24;
            public const int ASM_DIV1 = 25;
            public const int ASM_DMULS_L = 26;
            public const int ASM_DMULU_L = 27;
            public const int ASM_DT = 28;
            public const int ASM_EXTS_B = 29;
            public const int ASM_EXTS_W = 30;
            public const int ASM_EXTU_B = 31;
            public const int ASM_EXTU_W = 32;
            public const int ASM_JMP = 33;
            public const int ASM_JSR = 34;
            public const int ASM_LDC = 35;
            public const int ASM_LDC_L = 36;
            public const int ASM_LDS = 37;
            public const int ASM_LDS_L = 38;
            public const int ASM_MAC_L = 39;
            public const int ASM_MAC_W = 40;
            public const int ASM_MOV = 41;
            public const int ASM_MOV_B = 42;
            public const int ASM_MOV_L = 43;
            public const int ASM_MOV_W = 44;
            public const int ASM_MOVA = 45;
            public const int ASM_MOVT = 46;
            public const int ASM_MUL_L = 47;
            public const int ASM_MULS_W = 48;
            public const int ASM_MULU_W = 49;
            public const int ASM_NEG = 50;
            public const int ASM_NEGC = 51;
            public const int ASM_NOP = 52;
            public const int ASM_NOT = 53;
            public const int ASM_OR = 54;
            public const int ASM_OR_B = 55;
            public const int ASM_ROTCL = 56;
            public const int ASM_ROTCR = 57;
            public const int ASM_ROTL = 58;
            public const int ASM_ROTR = 59;
            public const int ASM_RTE = 60;
            public const int ASM_RTS = 61;
            public const int ASM_SETT = 62;
            public const int ASM_SHAL = 63;
            public const int ASM_SHAR = 64;
            public const int ASM_SHLL = 65;
            public const int ASM_SHLL16 = 66;
            public const int ASM_SHLL2 = 67;
            public const int ASM_SHLL8 = 68;
            public const int ASM_SHLR = 69;
            public const int ASM_SHLR16 = 70;
            public const int ASM_SHLR2 = 71;
            public const int ASM_SHLR8 = 72;
            public const int ASM_SLEEP = 73;
            public const int ASM_STC = 74;
            public const int ASM_STC_L = 75;
            public const int ASM_STS = 76;
            public const int ASM_STS_L = 77;
            public const int ASM_SUB = 78;
            public const int ASM_SUBC = 79;
            public const int ASM_SUBV = 80;
            public const int ASM_SWAP_B = 81;
            public const int ASM_SWAP_W = 82;
            public const int ASM_TAS_B = 83;
            public const int ASM_TRAPA = 84;
            public const int ASM_TST = 85;
            public const int ASM_TST_B = 86;
            public const int ASM_XOR = 87;
            public const int ASM_XOR_B = 88;
            public const int ASM_XTRCT = 89;

            public static readonly string[] Instr =
            [
                "ADD", "ADDC", "ADDV", "AND", "AND.B", "BF", "BF/S", "BRA",
                "BRAF", "BSR", "BSRF", "BT", "BT/S", "CLRMAC", "CLRT", "CMP/EQ",
                "CMP/GE", "CMP/GT", "CMP/HI", "CMP/HS", "CMP/PL", "CMP/PZ", "CMP/STR", "DIV0S",
                "DIV0U", "DIV1", "DMULS.L", "DMULU.L", "DT", "EXTS.B", "EXTS.W", "EXTU.B",
                "EXTU.W", "JMP", "JSR", "LDC", "LDC.L", "LDS", "LDS.L", "MAC.L",
                "MAC.W", "MOV", "MOV.B", "MOV.L", "MOV.W", "MOVA", "MOVT", "MUL.L",
                "MULS.W", "MULU.W", "NEG", "NEGC", "NOP", "NOT", "OR", "OR.B",
                "ROTCL", "ROTCR", "ROTL", "ROTR", "RTE", "RTS", "SETT", "SHAL",
                "SHAR", "SHLL", "SHLL16", "SHLL2", "SHLL8", "SHLR", "SHLR16", "SHLR2",
                "SHLR8", "SLEEP", "STC", "STC.L", "STS", "STS.L", "SUB", "SUBC",
                "SUBV", "SWAP.B", "SWAP.W", "TAS.B", "TRAPA", "TST", "TST.B", "XOR",
                "XOR.B", "XTRCT",
            ];
        }
    }
}
