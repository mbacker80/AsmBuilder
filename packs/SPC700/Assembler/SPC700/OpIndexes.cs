namespace Processors
{
    public static partial class SPC700
    {
        public static class OpIndexes
        {
            public const int ASM_ADC = 0; public const int ASM_ADDW = 1; public const int ASM_AND = 2; public const int ASM_AND1 = 3;
            public const int ASM_ASL = 4; public const int ASM_BBC = 5; public const int ASM_BBS = 6; public const int ASM_BCC = 7;
            public const int ASM_BCS = 8; public const int ASM_BEQ = 9; public const int ASM_BMI = 10; public const int ASM_BNE = 11;
            public const int ASM_BPL = 12; public const int ASM_BRA = 13; public const int ASM_BRK = 14; public const int ASM_BVC = 15;
            public const int ASM_BVS = 16; public const int ASM_CALL = 17; public const int ASM_CBNE = 18; public const int ASM_CLR1 = 19;
            public const int ASM_CLRC = 20; public const int ASM_CLRP = 21; public const int ASM_CLRV = 22; public const int ASM_CMP = 23;
            public const int ASM_CMPW = 24; public const int ASM_DAA = 25; public const int ASM_DAS = 26; public const int ASM_DBNZ = 27;
            public const int ASM_DEC = 28; public const int ASM_DECW = 29; public const int ASM_DI = 30; public const int ASM_DIV = 31;
            public const int ASM_EI = 32; public const int ASM_EOR = 33; public const int ASM_EOR1 = 34; public const int ASM_INC = 35;
            public const int ASM_INCW = 36; public const int ASM_JMP = 37; public const int ASM_LSR = 38; public const int ASM_MOV = 39;
            public const int ASM_MOV1 = 40; public const int ASM_MOVW = 41; public const int ASM_MUL = 42; public const int ASM_NOP = 43;
            public const int ASM_NOT1 = 44; public const int ASM_NOTC = 45; public const int ASM_OR = 46; public const int ASM_OR1 = 47;
            public const int ASM_PCALL = 48; public const int ASM_POP = 49; public const int ASM_PUSH = 50; public const int ASM_RET = 51;
            public const int ASM_RETI = 52; public const int ASM_ROL = 53; public const int ASM_ROR = 54; public const int ASM_SBC = 55;
            public const int ASM_SET1 = 56; public const int ASM_SETC = 57; public const int ASM_SETP = 58; public const int ASM_SLEEP = 59;
            public const int ASM_STOP = 60; public const int ASM_SUBW = 61; public const int ASM_TCALL = 62; public const int ASM_TCLR1 = 63;
            public const int ASM_TSET1 = 64; public const int ASM_XCN = 65;
            public static readonly string[] Instr =
            [
                "ADC", "ADDW", "AND", "AND1", "ASL", "BBC", "BBS", "BCC", "BCS", "BEQ",
                "BMI", "BNE", "BPL", "BRA", "BRK", "BVC", "BVS", "CALL", "CBNE", "CLR1",
                "CLRC", "CLRP", "CLRV", "CMP", "CMPW", "DAA", "DAS", "DBNZ", "DEC", "DECW",
                "DI", "DIV", "EI", "EOR", "EOR1", "INC", "INCW", "JMP", "LSR", "MOV",
                "MOV1", "MOVW", "MUL", "NOP", "NOT1", "NOTC", "OR", "OR1", "PCALL", "POP",
                "PUSH", "RET", "RETI", "ROL", "ROR", "SBC", "SET1", "SETC", "SETP", "SLEEP",
                "STOP", "SUBW", "TCALL", "TCLR1", "TSET1", "XCN",
            ];
        }
    }
}
