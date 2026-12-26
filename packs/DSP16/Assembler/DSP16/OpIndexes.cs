namespace Processors
{
    public static unsafe partial class DSP16
    {
        public const int ExtensionCount = 25;
        public static class ExtensionOpIndexes
        {
            public const int ASM_NOP = 0;
            public const int ASM_DR = 1;
            public const int ASM_IR = 2;
            public const int ASM_NR = 3;
            public const int ASM_MV = 4;
            public const int ASM_S = 5;
            public const int ASM_SN = 6;
            public const int ASM_L = 7;
            public const int ASM_LN = 8;
            public const int ASM_LS = 9;
            public const int ASM_SL = 10;
            public const int ASM_LSN = 11;
            public const int ASM_SLN = 12;
            public const int ASM_LSM = 13;
            public const int ASM_SLM = 14;
            public const int ASM_LSNM = 15;
            public const int ASM_SLNM = 16;
            public const int ASM_LDAX = 17;
            public const int ASM_LDAXN = 18;
            public const int ASM_LDAXM = 19;
            public const int ASM_LDAXNM = 20;
            public const int ASM_LD = 21;
            public const int ASM_LDN = 22;
            public const int ASM_LDM = 23;
            public const int ASM_LDNM = 24;
        }

        public static class OpIndexes
        {
            public const int ASM_ABS = 0; public const int ASM_ADD = 1; public const int ASM_ADDARN = 2;
            public const int ASM_ADDAX = 3; public const int ASM_ADDAXL = 4; public const int ASM_ADDI = 5;
            public const int ASM_ADDIS = 6; public const int ASM_ADDP = 7; public const int ASM_ADDPAXZ = 8;
            public const int ASM_ADDR = 9; public const int ASM_ANDC = 10; public const int ASM_ANDCF = 11;
            public const int ASM_ANDF = 12; public const int ASM_ANDI = 13; public const int ASM_ANDR = 14;
            public const int ASM_ASL = 15; public const int ASM_ASR = 16; public const int ASM_ASR16 = 17;
            public const int ASM_ASRN = 18; public const int ASM_ASRNR = 19; public const int ASM_ASRNRX = 20;
            public const int ASM_BLOOP = 21; public const int ASM_BLOOPI = 22; public const int ASM_CALL = 23;
            public const int ASM_CALLR = 24; public const int ASM_CLR = 25; public const int ASM_CLR15 = 26;
            public const int ASM_CLRL = 27; public const int ASM_CLRP = 28; public const int ASM_CMP = 29;
            public const int ASM_CMPAXH = 30; public const int ASM_CMPI = 31; public const int ASM_CMPIS = 32;
            public const int ASM_DAR = 33; public const int ASM_DEC = 34; public const int ASM_DECM = 35;
            public const int ASM_HALT = 36; public const int ASM_IAR = 37; public const int ASM_IF = 38;
            public const int ASM_ILRR = 39; public const int ASM_ILRRD = 40; public const int ASM_ILRRI = 41;
            public const int ASM_ILRRN = 42; public const int ASM_INC = 43; public const int ASM_INCM = 44;
            public const int ASM_JMP = 45; public const int ASM_JR = 46; public const int ASM_LOOP = 47;
            public const int ASM_LOOPI = 48; public const int ASM_LR = 49; public const int ASM_LRI = 50;
            public const int ASM_LRIS = 51; public const int ASM_LRR = 52; public const int ASM_LRRD = 53;
            public const int ASM_LRRI = 54; public const int ASM_LRRN = 55; public const int ASM_LRS = 56;
            public const int ASM_LSL = 57; public const int ASM_LSL16 = 58; public const int ASM_LSR = 59;
            public const int ASM_LSR16 = 60; public const int ASM_LSRN = 61; public const int ASM_LSRNR = 62;
            public const int ASM_LSRNRX = 63; public const int ASM_M0 = 64; public const int ASM_M2 = 65;
            public const int ASM_MADD = 66; public const int ASM_MADDC = 67; public const int ASM_MADDX = 68;
            public const int ASM_MOV = 69; public const int ASM_MOVAX = 70; public const int ASM_MOVNP = 71;
            public const int ASM_MOVP = 72; public const int ASM_MOVPZ = 73; public const int ASM_MOVR = 74;
            public const int ASM_MRR = 75; public const int ASM_MSUB = 76; public const int ASM_MSUBC = 77;
            public const int ASM_MSUBX = 78; public const int ASM_MUL = 79; public const int ASM_MULAC = 80;
            public const int ASM_MULAXH = 81; public const int ASM_MULC = 82; public const int ASM_MULCAC = 83;
            public const int ASM_MULCMV = 84; public const int ASM_MULCMVZ = 85; public const int ASM_MULMV = 86;
            public const int ASM_MULMVZ = 87; public const int ASM_MULX = 88; public const int ASM_MULXAC = 89;
            public const int ASM_MULXMV = 90; public const int ASM_MULXMVZ = 91; public const int ASM_NEG = 92;
            public const int ASM_NOP = 93; public const int ASM_NOT = 94; public const int ASM_NX = 95;
            public const int ASM_ORC = 96; public const int ASM_ORI = 97; public const int ASM_ORR = 98;
            public const int ASM_RET = 99; public const int ASM_RTI = 100; public const int ASM_SBCLR = 101;
            public const int ASM_SBSET = 102; public const int ASM_SET15 = 103; public const int ASM_SET16 = 104;
            public const int ASM_SET40 = 105; public const int ASM_SI = 106; public const int ASM_SR = 107;
            public const int ASM_SRR = 108; public const int ASM_SRRD = 109; public const int ASM_SRRI = 110;
            public const int ASM_SRRN = 111; public const int ASM_SRS = 112; public const int ASM_SRSH = 113;
            public const int ASM_SUB = 114; public const int ASM_SUBARN = 115; public const int ASM_SUBAX = 116;
            public const int ASM_SUBP = 117; public const int ASM_SUBR = 118; public const int ASM_TST = 119;
            public const int ASM_TSTAXH = 120; public const int ASM_TSTPROD = 121; public const int ASM_XORC = 122;
            public const int ASM_XORI = 123; public const int ASM_XORR = 124;
        }
    }
}
