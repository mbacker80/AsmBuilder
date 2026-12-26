namespace Processors
{
    public static unsafe partial class M68000
    {
        public static class OpIndexes
        {
            public static readonly string[] Instr =
            [
                "ABCD", "ADD", "ADDA", "ADDI", "ADDQ", "ADDX", "AND", "ANDI",
                "ASL", "ASR", "BCC", "BCHG", "BCLR", "BRA", "BSET", "BSR",
                "BTST", "CHK", "CLR", "CMP", "CMPA", "CMPI", "CMPM", "DBCC",
                "DIVS", "DIVU", "EOR", "EORI", "EXG", "EXT", "ILLEGAL", "JMP",
                "JSR", "LEA", "LINEA", "LINEF", "LINK", "LSL", "LSR", "MOVE",
                "MOVEA", "MOVEM", "MOVEP", "MOVEQ", "MOVESR", "MOVEUSP", "MULS", "MULU",
                "NBCD", "NEG", "NEGX", "NOP", "NOT", "OR", "ORI", "PEA",
                "ROL", "ROR", "ROXL", "ROXR", "RTE", "RTR", "RTS", "SBCD",
                "SCC", "STOP", "SUB", "SUBA", "SUBI", "SUBQ", "SUBX", "SWAP",
                "TAS", "TRAP", "TRAPV", "TST", "UNLK", "RESET",
            ];

            public const int ASM_ABCD = 0;
            public const int ASM_ADD = 1;
            public const int ASM_ADDA = 2;
            public const int ASM_ADDI = 3;
            public const int ASM_ADDQ = 4;
            public const int ASM_ADDX = 5;
            public const int ASM_AND = 6;
            public const int ASM_ANDI = 7;
            public const int ASM_ASL = 8;
            public const int ASM_ASR = 9;
            public const int ASM_BCC = 10;
            public const int ASM_BCHG = 11;
            public const int ASM_BCLR = 12;
            public const int ASM_BRA = 13;
            public const int ASM_BSET = 14;
            public const int ASM_BSR = 15;
            public const int ASM_BTST = 16;
            public const int ASM_CHK = 17;
            public const int ASM_CLR = 18;
            public const int ASM_CMP = 19;
            public const int ASM_CMPA = 20;
            public const int ASM_CMPI = 21;
            public const int ASM_CMPM = 22;
            public const int ASM_DBCC = 23;
            public const int ASM_DIVS = 24;
            public const int ASM_DIVU = 25;
            public const int ASM_EOR = 26;
            public const int ASM_EORI = 27;
            public const int ASM_EXG = 28;
            public const int ASM_EXT = 29;
            public const int ASM_ILLEGAL = 30;
            public const int ASM_JMP = 31;
            public const int ASM_JSR = 32;
            public const int ASM_LEA = 33;
            public const int ASM_LINEA = 34;
            public const int ASM_LINEF = 35;
            public const int ASM_LINK = 36;
            public const int ASM_LSL = 37;
            public const int ASM_LSR = 38;
            public const int ASM_MOVE = 39;
            public const int ASM_MOVEA = 40;
            public const int ASM_MOVEM = 41;
            public const int ASM_MOVEP = 42;
            public const int ASM_MOVEQ = 43;
            public const int ASM_MOVESR = 44;
            public const int ASM_MOVEUSP = 45;
            public const int ASM_MULS = 46;
            public const int ASM_MULU = 47;
            public const int ASM_NBCD = 48;
            public const int ASM_NEG = 49;
            public const int ASM_NEGX = 50;
            public const int ASM_NOP = 51;
            public const int ASM_NOT = 52;
            public const int ASM_OR = 53;
            public const int ASM_ORI = 54;
            public const int ASM_PEA = 55;
            public const int ASM_ROL = 56;
            public const int ASM_ROR = 57;
            public const int ASM_ROXL = 58;
            public const int ASM_ROXR = 59;
            public const int ASM_RTE = 60;
            public const int ASM_RTR = 61;
            public const int ASM_RTS = 62;
            public const int ASM_SBCD = 63;
            public const int ASM_SCC = 64;
            public const int ASM_STOP = 65;
            public const int ASM_SUB = 66;
            public const int ASM_SUBA = 67;
            public const int ASM_SUBI = 68;
            public const int ASM_SUBQ = 69;
            public const int ASM_SUBX = 70;
            public const int ASM_SWAP = 71;
            public const int ASM_TAS = 72;
            public const int ASM_TRAP = 73;
            public const int ASM_TRAPV = 74;
            public const int ASM_TST = 75;
            public const int ASM_UNLK = 76;
            public const int ASM_RESET = 77;
        }
    }
}
