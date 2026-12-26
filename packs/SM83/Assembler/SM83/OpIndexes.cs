namespace Processors
{
    public static partial class SM83
    {
        public static class OpIndexes
        {
            public const int ASM_ADC = 0; public const int ASM_ADD = 1; public const int ASM_AND = 2; public const int ASM_BIT = 3;
            public const int ASM_CALL = 4; public const int ASM_CCF = 5; public const int ASM_CP = 6; public const int ASM_CPL = 7;
            public const int ASM_DAA = 8; public const int ASM_DEC = 9; public const int ASM_DI = 10; public const int ASM_EI = 11;
            public const int ASM_HALT = 12; public const int ASM_INC = 13; public const int ASM_JP = 14; public const int ASM_JR = 15;
            public const int ASM_LD = 16; public const int ASM_LDH = 17; public const int ASM_NOP = 18; public const int ASM_OR = 19;
            public const int ASM_POP = 20; public const int ASM_PUSH = 21; public const int ASM_RES = 22; public const int ASM_RET = 23;
            public const int ASM_RETI = 24; public const int ASM_RL = 25; public const int ASM_RLA = 26; public const int ASM_RLC = 27;
            public const int ASM_RLCA = 28; public const int ASM_RR = 29; public const int ASM_RRA = 30; public const int ASM_RRC = 31;
            public const int ASM_RRCA = 32; public const int ASM_RST = 33; public const int ASM_SBC = 34; public const int ASM_SCF = 35;
            public const int ASM_SET = 36; public const int ASM_SLA = 37; public const int ASM_SRA = 38; public const int ASM_SRL = 39;
            public const int ASM_STOP = 40; public const int ASM_SUB = 41; public const int ASM_SWAP = 42; public const int ASM_XOR = 43;
            public static readonly string[] Instr =
            [
                "ADC", "ADD", "AND", "BIT", "CALL", "CCF", "CP", "CPL", "DAA", "DEC",
                "DI", "EI", "HALT", "INC", "JP", "JR", "LD", "LDH", "NOP", "OR",
                "POP", "PUSH", "RES", "RET", "RETI", "RL", "RLA", "RLC", "RLCA", "RR",
                "RRA", "RRC", "RRCA", "RST", "SBC", "SCF", "SET", "SLA", "SRA", "SRL",
                "STOP", "SUB", "SWAP", "XOR",
            ];
        }
    }
}
