namespace Processors
{
    public static partial class W65C816
    {
        public static class OpIndexes
        {
            public const int ASM_ADC = 0; public const int ASM_AND = 1; public const int ASM_ASL = 2; public const int ASM_BCC = 3;
            public const int ASM_BCS = 4; public const int ASM_BEQ = 5; public const int ASM_BIT = 6; public const int ASM_BMI = 7;
            public const int ASM_BNE = 8; public const int ASM_BPL = 9; public const int ASM_BRA = 10; public const int ASM_BRK = 11;
            public const int ASM_BRL = 12; public const int ASM_BVC = 13; public const int ASM_BVS = 14; public const int ASM_CLC = 15;
            public const int ASM_CLD = 16; public const int ASM_CLI = 17; public const int ASM_CLV = 18; public const int ASM_CMP = 19;
            public const int ASM_COP = 20; public const int ASM_CPX = 21; public const int ASM_CPY = 22; public const int ASM_DEC = 23;
            public const int ASM_DEX = 24; public const int ASM_DEY = 25; public const int ASM_EOR = 26; public const int ASM_INC = 27;
            public const int ASM_INX = 28; public const int ASM_INY = 29; public const int ASM_JML = 30; public const int ASM_JMP = 31;
            public const int ASM_JSL = 32; public const int ASM_JSR = 33; public const int ASM_LDA = 34; public const int ASM_LDX = 35;
            public const int ASM_LDY = 36; public const int ASM_LSR = 37; public const int ASM_MVN = 38; public const int ASM_MVP = 39;
            public const int ASM_NOP = 40; public const int ASM_ORA = 41; public const int ASM_PEA = 42; public const int ASM_PEI = 43;
            public const int ASM_PER = 44; public const int ASM_PHA = 45; public const int ASM_PHB = 46; public const int ASM_PHD = 47;
            public const int ASM_PHK = 48; public const int ASM_PHP = 49; public const int ASM_PHX = 50; public const int ASM_PHY = 51;
            public const int ASM_PLA = 52; public const int ASM_PLB = 53; public const int ASM_PLD = 54; public const int ASM_PLP = 55;
            public const int ASM_PLX = 56; public const int ASM_PLY = 57; public const int ASM_REP = 58; public const int ASM_ROL = 59;
            public const int ASM_ROR = 60; public const int ASM_RTI = 61; public const int ASM_RTL = 62; public const int ASM_RTS = 63;
            public const int ASM_SBC = 64; public const int ASM_SEC = 65; public const int ASM_SED = 66; public const int ASM_SEI = 67;
            public const int ASM_SEP = 68; public const int ASM_STA = 69; public const int ASM_STP = 70; public const int ASM_STX = 71;
            public const int ASM_STY = 72; public const int ASM_STZ = 73; public const int ASM_TAX = 74; public const int ASM_TAY = 75;
            public const int ASM_TCD = 76; public const int ASM_TCS = 77; public const int ASM_TDC = 78; public const int ASM_TRB = 79;
            public const int ASM_TSB = 80; public const int ASM_TSC = 81; public const int ASM_TSX = 82; public const int ASM_TXA = 83;
            public const int ASM_TXS = 84; public const int ASM_TXY = 85; public const int ASM_TYA = 86; public const int ASM_TYX = 87;
            public const int ASM_WAI = 88; public const int ASM_WDM = 89; public const int ASM_XBA = 90; public const int ASM_XCE = 91;
            public static readonly string[] Instr =
            [
                "ADC", "AND", "ASL", "BCC", "BCS", "BEQ", "BIT", "BMI", "BNE", "BPL",
                "BRA", "BRK", "BRL", "BVC", "BVS", "CLC", "CLD", "CLI", "CLV", "CMP",
                "COP", "CPX", "CPY", "DEC", "DEX", "DEY", "EOR", "INC", "INX", "INY",
                "JML", "JMP", "JSL", "JSR", "LDA", "LDX", "LDY", "LSR", "MVN", "MVP",
                "NOP", "ORA", "PEA", "PEI", "PER", "PHA", "PHB", "PHD", "PHK", "PHP",
                "PHX", "PHY", "PLA", "PLB", "PLD", "PLP", "PLX", "PLY", "REP", "ROL",
                "ROR", "RTI", "RTL", "RTS", "SBC", "SEC", "SED", "SEI", "SEP", "STA",
                "STP", "STX", "STY", "STZ", "TAX", "TAY", "TCD", "TCS", "TDC", "TRB",
                "TSB", "TSC", "TSX", "TXA", "TXS", "TXY", "TYA", "TYX", "WAI", "WDM",
                "XBA", "XCE",
            ];
        }
    }
}
