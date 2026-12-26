namespace Processors
{
    public static partial class SM83
    {
        private static readonly AssemblyStruct[] MasterInstructionsTemplate =
        [
            new() { Instruction = "ADC", Name = "ADC", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "ADC A,R8REG", BinValue = "10001000", BinMask = "11111000", u32Value = 0x88u, u32Mask = 0xF8u, s32Value = 136, s32Mask = 248, Fields = ["10001", "R8REG"], FieldSize = [5, 3], RegisterCount = 1, RegShiftAmount = [0u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
                new() { Syntax = "ADC A,d8", BinValue = "11001110", BinMask = "11111111", u32Value = 0xCEu, u32Mask = 0xFFu, s32Value = 206, s32Mask = 255, Fields = ["11001110", "d8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "ADD", Name = "ADD", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "ADD HL,PAIR", BinValue = "00001001", BinMask = "11001111", u32Value = 0x9u, u32Mask = 0xCFu, s32Value = 9, s32Mask = 207, Fields = ["00", "PAIR", "1001"], FieldSize = [2, 2, 4], RegisterCount = 1, RegShiftAmount = [4u], RegMask = [0x3u], RegOrder = ["PAIR"], Length = 1, IsOfficial = true },
                new() { Syntax = "ADD A,R8REG", BinValue = "10000000", BinMask = "11111000", u32Value = 0x80u, u32Mask = 0xF8u, s32Value = 128, s32Mask = 248, Fields = ["10000", "R8REG"], FieldSize = [5, 3], RegisterCount = 1, RegShiftAmount = [0u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
                new() { Syntax = "ADD A,d8", BinValue = "11000110", BinMask = "11111111", u32Value = 0xC6u, u32Mask = 0xFFu, s32Value = 198, s32Mask = 255, Fields = ["11000110", "d8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ADD SP,r8", BinValue = "11101000", BinMask = "11111111", u32Value = 0xE8u, u32Mask = 0xFFu, s32Value = 232, s32Mask = 255, Fields = ["11101000", "r8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "AND", Name = "AND", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "AND R8REG", BinValue = "10100000", BinMask = "11111000", u32Value = 0xA0u, u32Mask = 0xF8u, s32Value = 160, s32Mask = 248, Fields = ["10100", "R8REG"], FieldSize = [5, 3], RegisterCount = 1, RegShiftAmount = [0u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
                new() { Syntax = "AND d8", BinValue = "11100110", BinMask = "11111111", u32Value = 0xE6u, u32Mask = 0xFFu, s32Value = 230, s32Mask = 255, Fields = ["11100110", "d8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "BIT", Name = "BIT", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "BIT BITSEL,R8REG", BinValue = "0100000011001011", BinMask = "1100000011111111", u32Value = 0x40CBu, u32Mask = 0xC0FFu, s32Value = 16587, s32Mask = 49407, Fields = ["11001011", "01", "BITSEL", "R8REG"], FieldSize = [8, 2, 3, 3], RegisterCount = 2, RegShiftAmount = [11u, 8u], RegMask = [0x7u, 0x7u], RegOrder = ["BITSEL", "R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "CALL", Name = "CALL", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "CALL COND,a16", BinValue = "11000100", BinMask = "11100111", u32Value = 0xC4u, u32Mask = 0xE7u, s32Value = 196, s32Mask = 231, Fields = ["110", "COND", "100", "a16"], FieldSize = [3, 2, 3, 16], RegisterCount = 2, RegShiftAmount = [3u, 8u], RegMask = [0x3u, 0xFFFFu], RegOrder = ["COND", "a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "CALL a16", BinValue = "11001101", BinMask = "11111111", u32Value = 0xCDu, u32Mask = 0xFFu, s32Value = 205, s32Mask = 255, Fields = ["11001101", "a16"], FieldSize = [8, 16], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "CCF", Name = "CCF", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "CCF", BinValue = "00111111", BinMask = "11111111", u32Value = 0x3Fu, u32Mask = 0xFFu, s32Value = 63, s32Mask = 255, Fields = ["00111111"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "CP", Name = "CP", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "CP R8REG", BinValue = "10111000", BinMask = "11111000", u32Value = 0xB8u, u32Mask = 0xF8u, s32Value = 184, s32Mask = 248, Fields = ["10111", "R8REG"], FieldSize = [5, 3], RegisterCount = 1, RegShiftAmount = [0u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
                new() { Syntax = "CP d8", BinValue = "11111110", BinMask = "11111111", u32Value = 0xFEu, u32Mask = 0xFFu, s32Value = 254, s32Mask = 255, Fields = ["11111110", "d8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "CPL", Name = "CPL", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "CPL", BinValue = "00101111", BinMask = "11111111", u32Value = 0x2Fu, u32Mask = 0xFFu, s32Value = 47, s32Mask = 255, Fields = ["00101111"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "DAA", Name = "DAA", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "DAA", BinValue = "00100111", BinMask = "11111111", u32Value = 0x27u, u32Mask = 0xFFu, s32Value = 39, s32Mask = 255, Fields = ["00100111"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "DEC", Name = "DEC", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "DEC R8REG", BinValue = "00000101", BinMask = "11000111", u32Value = 0x5u, u32Mask = 0xC7u, s32Value = 5, s32Mask = 199, Fields = ["00", "R8REG", "101"], FieldSize = [2, 3, 3], RegisterCount = 1, RegShiftAmount = [3u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
                new() { Syntax = "DEC PAIR", BinValue = "00001011", BinMask = "11001111", u32Value = 0xBu, u32Mask = 0xCFu, s32Value = 11, s32Mask = 207, Fields = ["00", "PAIR", "1011"], FieldSize = [2, 2, 4], RegisterCount = 1, RegShiftAmount = [4u], RegMask = [0x3u], RegOrder = ["PAIR"], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "DI", Name = "DI", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "DI", BinValue = "11110011", BinMask = "11111111", u32Value = 0xF3u, u32Mask = 0xFFu, s32Value = 243, s32Mask = 255, Fields = ["11110011"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "EI", Name = "EI", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "EI", BinValue = "11111011", BinMask = "11111111", u32Value = 0xFBu, u32Mask = 0xFFu, s32Value = 251, s32Mask = 255, Fields = ["11111011"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "HALT", Name = "HALT", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "HALT", BinValue = "01110110", BinMask = "11111111", u32Value = 0x76u, u32Mask = 0xFFu, s32Value = 118, s32Mask = 255, Fields = ["01110110"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "INC", Name = "INC", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "INC PAIR", BinValue = "00000011", BinMask = "11001111", u32Value = 0x3u, u32Mask = 0xCFu, s32Value = 3, s32Mask = 207, Fields = ["00", "PAIR", "0011"], FieldSize = [2, 2, 4], RegisterCount = 1, RegShiftAmount = [4u], RegMask = [0x3u], RegOrder = ["PAIR"], Length = 1, IsOfficial = true },
                new() { Syntax = "INC R8REG", BinValue = "00000100", BinMask = "11000111", u32Value = 0x4u, u32Mask = 0xC7u, s32Value = 4, s32Mask = 199, Fields = ["00", "R8REG", "100"], FieldSize = [2, 3, 3], RegisterCount = 1, RegShiftAmount = [3u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "JP", Name = "JP", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "JP COND,a16", BinValue = "11000010", BinMask = "11100111", u32Value = 0xC2u, u32Mask = 0xE7u, s32Value = 194, s32Mask = 231, Fields = ["110", "COND", "010", "a16"], FieldSize = [3, 2, 3, 16], RegisterCount = 2, RegShiftAmount = [3u, 8u], RegMask = [0x3u, 0xFFFFu], RegOrder = ["COND", "a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "JP a16", BinValue = "11000011", BinMask = "11111111", u32Value = 0xC3u, u32Mask = 0xFFu, s32Value = 195, s32Mask = 255, Fields = ["11000011", "a16"], FieldSize = [8, 16], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "JP HL", BinValue = "11101001", BinMask = "11111111", u32Value = 0xE9u, u32Mask = 0xFFu, s32Value = 233, s32Mask = 255, Fields = ["11101001"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "JR", Name = "JR", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "JR r8", BinValue = "00011000", BinMask = "11111111", u32Value = 0x18u, u32Mask = 0xFFu, s32Value = 24, s32Mask = 255, Fields = ["00011000", "r8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
                new() { Syntax = "JR COND,r8", BinValue = "00100000", BinMask = "11100111", u32Value = 0x20u, u32Mask = 0xE7u, s32Value = 32, s32Mask = 231, Fields = ["001", "COND", "000", "r8"], FieldSize = [3, 2, 3, 8], RegisterCount = 2, RegShiftAmount = [3u, 8u], RegMask = [0x3u, 0xFFu], RegOrder = ["COND", "r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "LD", Name = "LD", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "LD PAIR,d16", BinValue = "00000001", BinMask = "11001111", u32Value = 0x1u, u32Mask = 0xCFu, s32Value = 1, s32Mask = 207, Fields = ["00", "PAIR", "0001", "d16"], FieldSize = [2, 2, 4, 16], RegisterCount = 2, RegShiftAmount = [4u, 8u], RegMask = [0x3u, 0xFFFFu], RegOrder = ["PAIR", "d16"], Length = 3, IsOfficial = true },
                new() { Syntax = "LD (BC),A", BinValue = "00000010", BinMask = "11111111", u32Value = 0x2u, u32Mask = 0xFFu, s32Value = 2, s32Mask = 255, Fields = ["00000010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LD R8REG,d8", BinValue = "00000110", BinMask = "11000111", u32Value = 0x6u, u32Mask = 0xC7u, s32Value = 6, s32Mask = 199, Fields = ["00", "R8REG", "110", "d8"], FieldSize = [2, 3, 3, 8], RegisterCount = 2, RegShiftAmount = [3u, 8u], RegMask = [0x7u, 0xFFu], RegOrder = ["R8REG", "d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LD (a16),SP", BinValue = "00001000", BinMask = "11111111", u32Value = 0x8u, u32Mask = 0xFFu, s32Value = 8, s32Mask = 255, Fields = ["00001000", "a16"], FieldSize = [8, 16], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "LD A,(BC)", BinValue = "00001010", BinMask = "11111111", u32Value = 0xAu, u32Mask = 0xFFu, s32Value = 10, s32Mask = 255, Fields = ["00001010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LD (DE),A", BinValue = "00010010", BinMask = "11111111", u32Value = 0x12u, u32Mask = 0xFFu, s32Value = 18, s32Mask = 255, Fields = ["00010010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LD A,(DE)", BinValue = "00011010", BinMask = "11111111", u32Value = 0x1Au, u32Mask = 0xFFu, s32Value = 26, s32Mask = 255, Fields = ["00011010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LD (HL+),A", BinValue = "00100010", BinMask = "11111111", u32Value = 0x22u, u32Mask = 0xFFu, s32Value = 34, s32Mask = 255, Fields = ["00100010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LD A,(HL+)", BinValue = "00101010", BinMask = "11111111", u32Value = 0x2Au, u32Mask = 0xFFu, s32Value = 42, s32Mask = 255, Fields = ["00101010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LD (HL-),A", BinValue = "00110010", BinMask = "11111111", u32Value = 0x32u, u32Mask = 0xFFu, s32Value = 50, s32Mask = 255, Fields = ["00110010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LD A,(HL-)", BinValue = "00111010", BinMask = "11111111", u32Value = 0x3Au, u32Mask = 0xFFu, s32Value = 58, s32Mask = 255, Fields = ["00111010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LD DREG,SREG", BinValue = "01000000", BinMask = "11000000", u32Value = 0x40u, u32Mask = 0xC0u, s32Value = 64, s32Mask = 192, Fields = ["01", "DREG", "SREG"], FieldSize = [2, 3, 3], RegisterCount = 2, RegShiftAmount = [3u, 0u], RegMask = [0x7u, 0x7u], RegOrder = ["DREG", "SREG"], Length = 1, IsOfficial = true },
                new() { Syntax = "LD (a16),A", BinValue = "11101010", BinMask = "11111111", u32Value = 0xEAu, u32Mask = 0xFFu, s32Value = 234, s32Mask = 255, Fields = ["11101010", "a16"], FieldSize = [8, 16], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "LD HL,SPr8", BinValue = "11111000", BinMask = "11111111", u32Value = 0xF8u, u32Mask = 0xFFu, s32Value = 248, s32Mask = 255, Fields = ["11111000", "r8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LD SP,HL", BinValue = "11111001", BinMask = "11111111", u32Value = 0xF9u, u32Mask = 0xFFu, s32Value = 249, s32Mask = 255, Fields = ["11111001"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LD A,(a16)", BinValue = "11111010", BinMask = "11111111", u32Value = 0xFAu, u32Mask = 0xFFu, s32Value = 250, s32Mask = 255, Fields = ["11111010", "a16"], FieldSize = [8, 16], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "LDH", Name = "LDH", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "LDH (a8),A", BinValue = "11100000", BinMask = "11111111", u32Value = 0xE0u, u32Mask = 0xFFu, s32Value = 224, s32Mask = 255, Fields = ["11100000", "a8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDH (C),A", BinValue = "11100010", BinMask = "11111111", u32Value = 0xE2u, u32Mask = 0xFFu, s32Value = 226, s32Mask = 255, Fields = ["11100010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LDH A,(a8)", BinValue = "11110000", BinMask = "11111111", u32Value = 0xF0u, u32Mask = 0xFFu, s32Value = 240, s32Mask = 255, Fields = ["11110000", "a8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDH A,(C)", BinValue = "11110010", BinMask = "11111111", u32Value = 0xF2u, u32Mask = 0xFFu, s32Value = 242, s32Mask = 255, Fields = ["11110010"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "NOP", Name = "NOP", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "NOP", BinValue = "00000000", BinMask = "11111111", u32Value = 0x0u, u32Mask = 0xFFu, s32Value = 0, s32Mask = 255, Fields = ["00000000"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "OR", Name = "OR", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "OR R8REG", BinValue = "10110000", BinMask = "11111000", u32Value = 0xB0u, u32Mask = 0xF8u, s32Value = 176, s32Mask = 248, Fields = ["10110", "R8REG"], FieldSize = [5, 3], RegisterCount = 1, RegShiftAmount = [0u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
                new() { Syntax = "OR d8", BinValue = "11110110", BinMask = "11111111", u32Value = 0xF6u, u32Mask = 0xFFu, s32Value = 246, s32Mask = 255, Fields = ["11110110", "d8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "POP", Name = "POP", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "POP STACK", BinValue = "11000001", BinMask = "11001111", u32Value = 0xC1u, u32Mask = 0xCFu, s32Value = 193, s32Mask = 207, Fields = ["11", "STACK", "0001"], FieldSize = [2, 2, 4], RegisterCount = 1, RegShiftAmount = [4u], RegMask = [0x3u], RegOrder = ["STACK"], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "PUSH", Name = "PUSH", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "PUSH STACK", BinValue = "11000101", BinMask = "11001111", u32Value = 0xC5u, u32Mask = 0xCFu, s32Value = 197, s32Mask = 207, Fields = ["11", "STACK", "0101"], FieldSize = [2, 2, 4], RegisterCount = 1, RegShiftAmount = [4u], RegMask = [0x3u], RegOrder = ["STACK"], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "RES", Name = "RES", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RES BITSEL,R8REG", BinValue = "1000000011001011", BinMask = "1100000011111111", u32Value = 0x80CBu, u32Mask = 0xC0FFu, s32Value = 32971, s32Mask = 49407, Fields = ["11001011", "10", "BITSEL", "R8REG"], FieldSize = [8, 2, 3, 3], RegisterCount = 2, RegShiftAmount = [11u, 8u], RegMask = [0x7u, 0x7u], RegOrder = ["BITSEL", "R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "RET", Name = "RET", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RET COND", BinValue = "11000000", BinMask = "11100111", u32Value = 0xC0u, u32Mask = 0xE7u, s32Value = 192, s32Mask = 231, Fields = ["110", "COND", "000"], FieldSize = [3, 2, 3], RegisterCount = 1, RegShiftAmount = [3u], RegMask = [0x3u], RegOrder = ["COND"], Length = 1, IsOfficial = true },
                new() { Syntax = "RET", BinValue = "11001001", BinMask = "11111111", u32Value = 0xC9u, u32Mask = 0xFFu, s32Value = 201, s32Mask = 255, Fields = ["11001001"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "RETI", Name = "RETI", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RETI", BinValue = "11011001", BinMask = "11111111", u32Value = 0xD9u, u32Mask = 0xFFu, s32Value = 217, s32Mask = 255, Fields = ["11011001"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "RL", Name = "RL", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RL R8REG", BinValue = "0001000011001011", BinMask = "1111100011111111", u32Value = 0x10CBu, u32Mask = 0xF8FFu, s32Value = 4299, s32Mask = 63743, Fields = ["11001011", "00010", "R8REG"], FieldSize = [8, 5, 3], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "RLA", Name = "RLA", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RLA", BinValue = "00010111", BinMask = "11111111", u32Value = 0x17u, u32Mask = 0xFFu, s32Value = 23, s32Mask = 255, Fields = ["00010111"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "RLC", Name = "RLC", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RLC R8REG", BinValue = "0000000011001011", BinMask = "1111100011111111", u32Value = 0xCBu, u32Mask = 0xF8FFu, s32Value = 203, s32Mask = 63743, Fields = ["11001011", "00000", "R8REG"], FieldSize = [8, 5, 3], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "RLCA", Name = "RLCA", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RLCA", BinValue = "00000111", BinMask = "11111111", u32Value = 0x7u, u32Mask = 0xFFu, s32Value = 7, s32Mask = 255, Fields = ["00000111"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "RR", Name = "RR", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RR R8REG", BinValue = "0001100011001011", BinMask = "1111100011111111", u32Value = 0x18CBu, u32Mask = 0xF8FFu, s32Value = 6347, s32Mask = 63743, Fields = ["11001011", "00011", "R8REG"], FieldSize = [8, 5, 3], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "RRA", Name = "RRA", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RRA", BinValue = "00011111", BinMask = "11111111", u32Value = 0x1Fu, u32Mask = 0xFFu, s32Value = 31, s32Mask = 255, Fields = ["00011111"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "RRC", Name = "RRC", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RRC R8REG", BinValue = "0000100011001011", BinMask = "1111100011111111", u32Value = 0x8CBu, u32Mask = 0xF8FFu, s32Value = 2251, s32Mask = 63743, Fields = ["11001011", "00001", "R8REG"], FieldSize = [8, 5, 3], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "RRCA", Name = "RRCA", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RRCA", BinValue = "00001111", BinMask = "11111111", u32Value = 0xFu, u32Mask = 0xFFu, s32Value = 15, s32Mask = 255, Fields = ["00001111"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "RST", Name = "RST", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "RST VEC", BinValue = "11000111", BinMask = "11000111", u32Value = 0xC7u, u32Mask = 0xC7u, s32Value = 199, s32Mask = 199, Fields = ["11", "VEC", "111"], FieldSize = [2, 3, 3], RegisterCount = 1, RegShiftAmount = [3u], RegMask = [0x7u], RegOrder = ["VEC"], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "SBC", Name = "SBC", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "SBC A,R8REG", BinValue = "10011000", BinMask = "11111000", u32Value = 0x98u, u32Mask = 0xF8u, s32Value = 152, s32Mask = 248, Fields = ["10011", "R8REG"], FieldSize = [5, 3], RegisterCount = 1, RegShiftAmount = [0u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
                new() { Syntax = "SBC A,d8", BinValue = "11011110", BinMask = "11111111", u32Value = 0xDEu, u32Mask = 0xFFu, s32Value = 222, s32Mask = 255, Fields = ["11011110", "d8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "SCF", Name = "SCF", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "SCF", BinValue = "00110111", BinMask = "11111111", u32Value = 0x37u, u32Mask = 0xFFu, s32Value = 55, s32Mask = 255, Fields = ["00110111"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "SET", Name = "SET", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "SET BITSEL,R8REG", BinValue = "1100000011001011", BinMask = "1100000011111111", u32Value = 0xC0CBu, u32Mask = 0xC0FFu, s32Value = 49355, s32Mask = 49407, Fields = ["11001011", "11", "BITSEL", "R8REG"], FieldSize = [8, 2, 3, 3], RegisterCount = 2, RegShiftAmount = [11u, 8u], RegMask = [0x7u, 0x7u], RegOrder = ["BITSEL", "R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "SLA", Name = "SLA", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "SLA R8REG", BinValue = "0010000011001011", BinMask = "1111100011111111", u32Value = 0x20CBu, u32Mask = 0xF8FFu, s32Value = 8395, s32Mask = 63743, Fields = ["11001011", "00100", "R8REG"], FieldSize = [8, 5, 3], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "SRA", Name = "SRA", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "SRA R8REG", BinValue = "0010100011001011", BinMask = "1111100011111111", u32Value = 0x28CBu, u32Mask = 0xF8FFu, s32Value = 10443, s32Mask = 63743, Fields = ["11001011", "00101", "R8REG"], FieldSize = [8, 5, 3], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "SRL", Name = "SRL", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "SRL R8REG", BinValue = "0011100011001011", BinMask = "1111100011111111", u32Value = 0x38CBu, u32Mask = 0xF8FFu, s32Value = 14539, s32Mask = 63743, Fields = ["11001011", "00111", "R8REG"], FieldSize = [8, 5, 3], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "STOP", Name = "STOP", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "STOP d8", BinValue = "00010000", BinMask = "11111111", u32Value = 0x10u, u32Mask = 0xFFu, s32Value = 16, s32Mask = 255, Fields = ["00010000", "d8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "SUB", Name = "SUB", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "SUB R8REG", BinValue = "10010000", BinMask = "11111000", u32Value = 0x90u, u32Mask = 0xF8u, s32Value = 144, s32Mask = 248, Fields = ["10010", "R8REG"], FieldSize = [5, 3], RegisterCount = 1, RegShiftAmount = [0u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
                new() { Syntax = "SUB d8", BinValue = "11010110", BinMask = "11111111", u32Value = 0xD6u, u32Mask = 0xFFu, s32Value = 214, s32Mask = 255, Fields = ["11010110", "d8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "SWAP", Name = "SWAP", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "SWAP R8REG", BinValue = "0011000011001011", BinMask = "1111100011111111", u32Value = 0x30CBu, u32Mask = 0xF8FFu, s32Value = 12491, s32Mask = 63743, Fields = ["11001011", "00110", "R8REG"], FieldSize = [8, 5, 3], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "XOR", Name = "XOR", Processor = "SM83", Syntaxes =
            [
                new() { Syntax = "XOR R8REG", BinValue = "10101000", BinMask = "11111000", u32Value = 0xA8u, u32Mask = 0xF8u, s32Value = 168, s32Mask = 248, Fields = ["10101", "R8REG"], FieldSize = [5, 3], RegisterCount = 1, RegShiftAmount = [0u], RegMask = [0x7u], RegOrder = ["R8REG"], Length = 1, IsOfficial = true },
                new() { Syntax = "XOR d8", BinValue = "11101110", BinMask = "11111111", u32Value = 0xEEu, u32Mask = 0xFFu, s32Value = 238, s32Mask = 255, Fields = ["11101110", "d8"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
            ] },
        ];
    }
}
