namespace Processors
{
    public static unsafe partial class Z80
    {
        public static class OpIndexes
        {
            public static readonly string[] Instr =
            [
                "ADC", "ADD", "AND", "BIT", "CALL", "CCF", "CP", "CPD",
                "CPDR", "CPI", "CPIR", "CPL", "DAA", "DEC", "DI", "DJNZ",
                "EI", "EX", "EXX", "HALT", "IM", "IN", "INC", "IND",
                "INDR", "INI", "INIR", "JP", "JR", "LD", "LDD", "LDDR",
                "LDI", "LDIR", "NEG", "NOP", "OR", "OTDR", "OTIR", "OUT",
                "OUTD", "OUTI", "POP", "PUSH", "RES", "RET", "RETI", "RETN",
                "RL", "RLA", "RLC", "RLCA", "RLD", "RR", "RRA", "RRC",
                "RRCA", "RRD", "RST", "SBC", "SCF", "SET", "SLA", "SLL",
                "SRA", "SRL", "SUB", "XOR",
            ];

            public const int ASM_ADC = 0;
            public const int ASM_ADD = 1;
            public const int ASM_AND = 2;
            public const int ASM_BIT = 3;
            public const int ASM_CALL = 4;
            public const int ASM_CCF = 5;
            public const int ASM_CP = 6;
            public const int ASM_CPD = 7;
            public const int ASM_CPDR = 8;
            public const int ASM_CPI = 9;
            public const int ASM_CPIR = 10;
            public const int ASM_CPL = 11;
            public const int ASM_DAA = 12;
            public const int ASM_DEC = 13;
            public const int ASM_DI = 14;
            public const int ASM_DJNZ = 15;
            public const int ASM_EI = 16;
            public const int ASM_EX = 17;
            public const int ASM_EXX = 18;
            public const int ASM_HALT = 19;
            public const int ASM_IM = 20;
            public const int ASM_IN = 21;
            public const int ASM_INC = 22;
            public const int ASM_IND = 23;
            public const int ASM_INDR = 24;
            public const int ASM_INI = 25;
            public const int ASM_INIR = 26;
            public const int ASM_JP = 27;
            public const int ASM_JR = 28;
            public const int ASM_LD = 29;
            public const int ASM_LDD = 30;
            public const int ASM_LDDR = 31;
            public const int ASM_LDI = 32;
            public const int ASM_LDIR = 33;
            public const int ASM_NEG = 34;
            public const int ASM_NOP = 35;
            public const int ASM_OR = 36;
            public const int ASM_OTDR = 37;
            public const int ASM_OTIR = 38;
            public const int ASM_OUT = 39;
            public const int ASM_OUTD = 40;
            public const int ASM_OUTI = 41;
            public const int ASM_POP = 42;
            public const int ASM_PUSH = 43;
            public const int ASM_RES = 44;
            public const int ASM_RET = 45;
            public const int ASM_RETI = 46;
            public const int ASM_RETN = 47;
            public const int ASM_RL = 48;
            public const int ASM_RLA = 49;
            public const int ASM_RLC = 50;
            public const int ASM_RLCA = 51;
            public const int ASM_RLD = 52;
            public const int ASM_RR = 53;
            public const int ASM_RRA = 54;
            public const int ASM_RRC = 55;
            public const int ASM_RRCA = 56;
            public const int ASM_RRD = 57;
            public const int ASM_RST = 58;
            public const int ASM_SBC = 59;
            public const int ASM_SCF = 60;
            public const int ASM_SET = 61;
            public const int ASM_SLA = 62;
            public const int ASM_SLL = 63;
            public const int ASM_SRA = 64;
            public const int ASM_SRL = 65;
            public const int ASM_SUB = 66;
            public const int ASM_XOR = 67;
        }
    }
}
