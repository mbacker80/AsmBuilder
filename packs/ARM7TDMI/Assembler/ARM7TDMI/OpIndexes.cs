using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class ARM7TDMI
    {
        public static class OpIndexes
        {
            public const int ASM_ADC = 0; public const int ASM_ADD = 1; public const int ASM_AND = 2; public const int ASM_ASR = 3; public const int ASM_B = 4;
            public const int ASM_BIC = 5; public const int ASM_BL = 6; public const int ASM_BX = 7; public const int ASM_CDP = 8; public const int ASM_CMN = 9;
            public const int ASM_CMP = 10; public const int ASM_EOR = 11; public const int ASM_LDC = 12; public const int ASM_LDM = 13; public const int ASM_LDR = 14;
            public const int ASM_LDRB = 15; public const int ASM_LDRH = 16; public const int ASM_LDRSB = 17; public const int ASM_LDRSH = 18; public const int ASM_LSL = 19;
            public const int ASM_LSR = 20; public const int ASM_MCR = 21; public const int ASM_MLA = 22; public const int ASM_MOV = 23; public const int ASM_MRC = 24;
            public const int ASM_MRS = 25; public const int ASM_MSR = 26; public const int ASM_MUL = 27; public const int ASM_MVN = 28; public const int ASM_NEG = 29;
            public const int ASM_ORR = 30; public const int ASM_POP = 31; public const int ASM_PUSH = 32; public const int ASM_ROR = 33; public const int ASM_RSB = 34;
            public const int ASM_RSC = 35; public const int ASM_SBC = 36; public const int ASM_SMLAL = 37; public const int ASM_SMULL = 38; public const int ASM_STC = 39;
            public const int ASM_STM = 40; public const int ASM_STR = 41; public const int ASM_STRB = 42; public const int ASM_STRH = 43; public const int ASM_SUB = 44;
            public const int ASM_SWI = 45; public const int ASM_SWP = 46; public const int ASM_SWPB = 47; public const int ASM_TEQ = 48; public const int ASM_TST = 49;
            public const int ASM_UMLAL = 50; public const int ASM_UMULL = 51;
        }
    }
}
