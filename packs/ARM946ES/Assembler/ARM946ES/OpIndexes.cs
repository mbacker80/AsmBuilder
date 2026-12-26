using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class ARM946ES
    {
        public static class OpIndexes
        {
            public const int ASM_ADC = 0; public const int ASM_ADD = 1; public const int ASM_AND = 2; public const int ASM_ASR = 3; public const int ASM_B = 4;
            public const int ASM_BIC = 5; public const int ASM_BKPT = 6; public const int ASM_BL = 7; public const int ASM_BLX = 8; public const int ASM_BX = 9;
            public const int ASM_CDP = 10; public const int ASM_CLZ = 11; public const int ASM_CMN = 12; public const int ASM_CMP = 13; public const int ASM_EOR = 14;
            public const int ASM_LDC = 15; public const int ASM_LDM = 16; public const int ASM_LDR = 17; public const int ASM_LDRB = 18; public const int ASM_LDRD = 19;
            public const int ASM_LDRH = 20; public const int ASM_LDRSB = 21; public const int ASM_LDRSH = 22; public const int ASM_LSL = 23; public const int ASM_LSR = 24;
            public const int ASM_MCR = 25; public const int ASM_MLA = 26; public const int ASM_MOV = 27; public const int ASM_MRC = 28; public const int ASM_MRS = 29;
            public const int ASM_MSR = 30; public const int ASM_MUL = 31; public const int ASM_MVN = 32; public const int ASM_NEG = 33; public const int ASM_ORR = 34;
            public const int ASM_PLD = 35; public const int ASM_POP = 36; public const int ASM_PUSH = 37; public const int ASM_QADD = 38; public const int ASM_QDADD = 39;
            public const int ASM_QDSUB = 40; public const int ASM_QSUB = 41; public const int ASM_ROR = 42; public const int ASM_RSB = 43; public const int ASM_RSC = 44;
            public const int ASM_SBC = 45; public const int ASM_SMLA = 46; public const int ASM_SMLAL = 47; public const int ASM_SMLAW = 48; public const int ASM_SMUL = 49;
            public const int ASM_SMULL = 50; public const int ASM_SMULW = 51; public const int ASM_STC = 52; public const int ASM_STM = 53; public const int ASM_STR = 54;
            public const int ASM_STRB = 55; public const int ASM_STRD = 56; public const int ASM_STRH = 57; public const int ASM_SUB = 58; public const int ASM_SWI = 59;
            public const int ASM_SWP = 60; public const int ASM_SWPB = 61; public const int ASM_TEQ = 62; public const int ASM_TST = 63; public const int ASM_UMLAL = 64;
            public const int ASM_UMULL = 65;
        }
    }
}
