namespace Processors
{
    public static partial class M6502
    {
        public static class OpIndexes
        {
            public const int ASM_ADC = 0; public const int ASM_AHX = 1; public const int ASM_ALR = 2; public const int ASM_ANC = 3;
            public const int ASM_AND = 4; public const int ASM_ARR = 5; public const int ASM_ASL = 6; public const int ASM_AXS = 7;
            public const int ASM_BCC = 8; public const int ASM_BCS = 9; public const int ASM_BEQ = 10; public const int ASM_BIT = 11;
            public const int ASM_BMI = 12; public const int ASM_BNE = 13; public const int ASM_BPL = 14; public const int ASM_BRK = 15;
            public const int ASM_BVC = 16; public const int ASM_BVS = 17; public const int ASM_CLC = 18; public const int ASM_CLD = 19;
            public const int ASM_CLI = 20; public const int ASM_CLV = 21; public const int ASM_CMP = 22; public const int ASM_CPX = 23;
            public const int ASM_CPY = 24; public const int ASM_DCP = 25; public const int ASM_DEC = 26; public const int ASM_DEX = 27;
            public const int ASM_DEY = 28; public const int ASM_EOR = 29; public const int ASM_INC = 30; public const int ASM_INX = 31;
            public const int ASM_INY = 32; public const int ASM_ISC = 33; public const int ASM_JMP = 34; public const int ASM_JSR = 35;
            public const int ASM_KIL = 36; public const int ASM_LAS = 37; public const int ASM_LAX = 38; public const int ASM_LDA = 39;
            public const int ASM_LDX = 40; public const int ASM_LDY = 41; public const int ASM_LSR = 42; public const int ASM_NOP = 43;
            public const int ASM_ORA = 44; public const int ASM_PHA = 45; public const int ASM_PHP = 46; public const int ASM_PLA = 47;
            public const int ASM_PLP = 48; public const int ASM_RLA = 49; public const int ASM_ROL = 50; public const int ASM_ROR = 51;
            public const int ASM_RRA = 52; public const int ASM_RTI = 53; public const int ASM_RTS = 54; public const int ASM_SAX = 55;
            public const int ASM_SBC = 56; public const int ASM_SEC = 57; public const int ASM_SED = 58; public const int ASM_SEI = 59;
            public const int ASM_SHX = 60; public const int ASM_SHY = 61; public const int ASM_SLO = 62; public const int ASM_SRE = 63;
            public const int ASM_STA = 64; public const int ASM_STX = 65; public const int ASM_STY = 66; public const int ASM_TAS = 67;
            public const int ASM_TAX = 68; public const int ASM_TAY = 69; public const int ASM_TSX = 70; public const int ASM_TXA = 71;
            public const int ASM_TXS = 72; public const int ASM_TYA = 73; public const int ASM_XAA = 74;
            public static readonly string[] Instr =
            [
                "ADC", "AHX", "ALR", "ANC", "AND", "ARR", "ASL", "AXS", "BCC", "BCS",
                "BEQ", "BIT", "BMI", "BNE", "BPL", "BRK", "BVC", "BVS", "CLC", "CLD",
                "CLI", "CLV", "CMP", "CPX", "CPY", "DCP", "DEC", "DEX", "DEY", "EOR",
                "INC", "INX", "INY", "ISC", "JMP", "JSR", "KIL", "LAS", "LAX", "LDA",
                "LDX", "LDY", "LSR", "NOP", "ORA", "PHA", "PHP", "PLA", "PLP", "RLA",
                "ROL", "ROR", "RRA", "RTI", "RTS", "SAX", "SBC", "SEC", "SED", "SEI",
                "SHX", "SHY", "SLO", "SRE", "STA", "STX", "STY", "TAS", "TAX", "TAY",
                "TSX", "TXA", "TXS", "TYA", "XAA",
            ];
        }
    }
}
