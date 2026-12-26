namespace Processors
{
    public static partial class M6502
    {
        private static readonly AssemblyStruct[] MasterInstructionsTemplate =
        [
            new() { Instruction = "ADC", Name = "ADC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "ADC (a8,X)", BinValue = "01100001", BinMask = "11111111", u32Value = 0x61u, u32Mask = 0xFFu, s32Value = 97, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ADC a8", BinValue = "01100101", BinMask = "11111111", u32Value = 0x65u, u32Mask = 0xFFu, s32Value = 101, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ADC #d8", BinValue = "01101001", BinMask = "11111111", u32Value = 0x69u, u32Mask = 0xFFu, s32Value = 105, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ADC a16", BinValue = "01101101", BinMask = "11111111", u32Value = 0x6Du, u32Mask = 0xFFu, s32Value = 109, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "ADC (a8),Y", BinValue = "01110001", BinMask = "11111111", u32Value = 0x71u, u32Mask = 0xFFu, s32Value = 113, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ADC a8,X", BinValue = "01110101", BinMask = "11111111", u32Value = 0x75u, u32Mask = 0xFFu, s32Value = 117, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ADC a16,Y", BinValue = "01111001", BinMask = "11111111", u32Value = 0x79u, u32Mask = 0xFFu, s32Value = 121, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "ADC a16,X", BinValue = "01111101", BinMask = "11111111", u32Value = 0x7Du, u32Mask = 0xFFu, s32Value = 125, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "AHX", Name = "AHX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "AHX (a8),Y", BinValue = "10010011", BinMask = "11111111", u32Value = 0x93u, u32Mask = 0xFFu, s32Value = 147, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "AHX a16,Y", BinValue = "10011111", BinMask = "11111111", u32Value = 0x9Fu, u32Mask = 0xFFu, s32Value = 159, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "ALR", Name = "ALR", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "ALR #d8", BinValue = "01001011", BinMask = "11111111", u32Value = 0x4Bu, u32Mask = 0xFFu, s32Value = 75, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
            ] },
            new() { Instruction = "ANC", Name = "ANC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "ANC #d8", BinValue = "00001011", BinMask = "11111111", u32Value = 0xBu, u32Mask = 0xFFu, s32Value = 11, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
                new() { Syntax = "ANC #d8", BinValue = "00101011", BinMask = "11111111", u32Value = 0x2Bu, u32Mask = 0xFFu, s32Value = 43, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
            ] },
            new() { Instruction = "AND", Name = "AND", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "AND (a8,X)", BinValue = "00100001", BinMask = "11111111", u32Value = 0x21u, u32Mask = 0xFFu, s32Value = 33, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "AND a8", BinValue = "00100101", BinMask = "11111111", u32Value = 0x25u, u32Mask = 0xFFu, s32Value = 37, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "AND #d8", BinValue = "00101001", BinMask = "11111111", u32Value = 0x29u, u32Mask = 0xFFu, s32Value = 41, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "AND a16", BinValue = "00101101", BinMask = "11111111", u32Value = 0x2Du, u32Mask = 0xFFu, s32Value = 45, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "AND (a8),Y", BinValue = "00110001", BinMask = "11111111", u32Value = 0x31u, u32Mask = 0xFFu, s32Value = 49, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "AND a8,X", BinValue = "00110101", BinMask = "11111111", u32Value = 0x35u, u32Mask = 0xFFu, s32Value = 53, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "AND a16,Y", BinValue = "00111001", BinMask = "11111111", u32Value = 0x39u, u32Mask = 0xFFu, s32Value = 57, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "AND a16,X", BinValue = "00111101", BinMask = "11111111", u32Value = 0x3Du, u32Mask = 0xFFu, s32Value = 61, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "ARR", Name = "ARR", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "ARR #d8", BinValue = "01101011", BinMask = "11111111", u32Value = 0x6Bu, u32Mask = 0xFFu, s32Value = 107, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
            ] },
            new() { Instruction = "ASL", Name = "ASL", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "ASL a8", BinValue = "00000110", BinMask = "11111111", u32Value = 0x6u, u32Mask = 0xFFu, s32Value = 6, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ASL A", BinValue = "00001010", BinMask = "11111111", u32Value = 0xAu, u32Mask = 0xFFu, s32Value = 10, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "ASL a16", BinValue = "00001110", BinMask = "11111111", u32Value = 0xEu, u32Mask = 0xFFu, s32Value = 14, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "ASL a8,X", BinValue = "00010110", BinMask = "11111111", u32Value = 0x16u, u32Mask = 0xFFu, s32Value = 22, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ASL a16,X", BinValue = "00011110", BinMask = "11111111", u32Value = 0x1Eu, u32Mask = 0xFFu, s32Value = 30, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "AXS", Name = "AXS", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "AXS #d8", BinValue = "11001011", BinMask = "11111111", u32Value = 0xCBu, u32Mask = 0xFFu, s32Value = 203, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
            ] },
            new() { Instruction = "BCC", Name = "BCC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BCC r8", BinValue = "10010000", BinMask = "11111111", u32Value = 0x90u, u32Mask = 0xFFu, s32Value = 144, s32Mask = 255, Fields = ["opcode", "r8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "BCS", Name = "BCS", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BCS r8", BinValue = "10110000", BinMask = "11111111", u32Value = 0xB0u, u32Mask = 0xFFu, s32Value = 176, s32Mask = 255, Fields = ["opcode", "r8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "BEQ", Name = "BEQ", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BEQ r8", BinValue = "11110000", BinMask = "11111111", u32Value = 0xF0u, u32Mask = 0xFFu, s32Value = 240, s32Mask = 255, Fields = ["opcode", "r8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "BIT", Name = "BIT", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BIT a8", BinValue = "00100100", BinMask = "11111111", u32Value = 0x24u, u32Mask = 0xFFu, s32Value = 36, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "BIT a16", BinValue = "00101100", BinMask = "11111111", u32Value = 0x2Cu, u32Mask = 0xFFu, s32Value = 44, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "BMI", Name = "BMI", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BMI r8", BinValue = "00110000", BinMask = "11111111", u32Value = 0x30u, u32Mask = 0xFFu, s32Value = 48, s32Mask = 255, Fields = ["opcode", "r8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "BNE", Name = "BNE", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BNE r8", BinValue = "11010000", BinMask = "11111111", u32Value = 0xD0u, u32Mask = 0xFFu, s32Value = 208, s32Mask = 255, Fields = ["opcode", "r8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "BPL", Name = "BPL", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BPL r8", BinValue = "00010000", BinMask = "11111111", u32Value = 0x10u, u32Mask = 0xFFu, s32Value = 16, s32Mask = 255, Fields = ["opcode", "r8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "BRK", Name = "BRK", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BRK", BinValue = "00000000", BinMask = "11111111", u32Value = 0x0u, u32Mask = 0xFFu, s32Value = 0, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "BVC", Name = "BVC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BVC r8", BinValue = "01010000", BinMask = "11111111", u32Value = 0x50u, u32Mask = 0xFFu, s32Value = 80, s32Mask = 255, Fields = ["opcode", "r8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "BVS", Name = "BVS", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "BVS r8", BinValue = "01110000", BinMask = "11111111", u32Value = 0x70u, u32Mask = 0xFFu, s32Value = 112, s32Mask = 255, Fields = ["opcode", "r8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["r8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "CLC", Name = "CLC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "CLC", BinValue = "00011000", BinMask = "11111111", u32Value = 0x18u, u32Mask = 0xFFu, s32Value = 24, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "CLD", Name = "CLD", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "CLD", BinValue = "11011000", BinMask = "11111111", u32Value = 0xD8u, u32Mask = 0xFFu, s32Value = 216, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "CLI", Name = "CLI", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "CLI", BinValue = "01011000", BinMask = "11111111", u32Value = 0x58u, u32Mask = 0xFFu, s32Value = 88, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "CLV", Name = "CLV", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "CLV", BinValue = "10111000", BinMask = "11111111", u32Value = 0xB8u, u32Mask = 0xFFu, s32Value = 184, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "CMP", Name = "CMP", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "CMP (a8,X)", BinValue = "11000001", BinMask = "11111111", u32Value = 0xC1u, u32Mask = 0xFFu, s32Value = 193, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "CMP a8", BinValue = "11000101", BinMask = "11111111", u32Value = 0xC5u, u32Mask = 0xFFu, s32Value = 197, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "CMP #d8", BinValue = "11001001", BinMask = "11111111", u32Value = 0xC9u, u32Mask = 0xFFu, s32Value = 201, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "CMP a16", BinValue = "11001101", BinMask = "11111111", u32Value = 0xCDu, u32Mask = 0xFFu, s32Value = 205, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "CMP (a8),Y", BinValue = "11010001", BinMask = "11111111", u32Value = 0xD1u, u32Mask = 0xFFu, s32Value = 209, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "CMP a8,X", BinValue = "11010101", BinMask = "11111111", u32Value = 0xD5u, u32Mask = 0xFFu, s32Value = 213, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "CMP a16,Y", BinValue = "11011001", BinMask = "11111111", u32Value = 0xD9u, u32Mask = 0xFFu, s32Value = 217, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "CMP a16,X", BinValue = "11011101", BinMask = "11111111", u32Value = 0xDDu, u32Mask = 0xFFu, s32Value = 221, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "CPX", Name = "CPX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "CPX #d8", BinValue = "11100000", BinMask = "11111111", u32Value = 0xE0u, u32Mask = 0xFFu, s32Value = 224, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "CPX a8", BinValue = "11100100", BinMask = "11111111", u32Value = 0xE4u, u32Mask = 0xFFu, s32Value = 228, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "CPX a16", BinValue = "11101100", BinMask = "11111111", u32Value = 0xECu, u32Mask = 0xFFu, s32Value = 236, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "CPY", Name = "CPY", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "CPY #d8", BinValue = "11000000", BinMask = "11111111", u32Value = 0xC0u, u32Mask = 0xFFu, s32Value = 192, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "CPY a8", BinValue = "11000100", BinMask = "11111111", u32Value = 0xC4u, u32Mask = 0xFFu, s32Value = 196, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "CPY a16", BinValue = "11001100", BinMask = "11111111", u32Value = 0xCCu, u32Mask = 0xFFu, s32Value = 204, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "DCP", Name = "DCP", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "DCP (a8,X)", BinValue = "11000011", BinMask = "11111111", u32Value = 0xC3u, u32Mask = 0xFFu, s32Value = 195, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "DCP a8", BinValue = "11000111", BinMask = "11111111", u32Value = 0xC7u, u32Mask = 0xFFu, s32Value = 199, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "DCP a16", BinValue = "11001111", BinMask = "11111111", u32Value = 0xCFu, u32Mask = 0xFFu, s32Value = 207, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "DCP (a8),Y", BinValue = "11010011", BinMask = "11111111", u32Value = 0xD3u, u32Mask = 0xFFu, s32Value = 211, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "DCP a8,X", BinValue = "11010111", BinMask = "11111111", u32Value = 0xD7u, u32Mask = 0xFFu, s32Value = 215, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "DCP a16,Y", BinValue = "11011011", BinMask = "11111111", u32Value = 0xDBu, u32Mask = 0xFFu, s32Value = 219, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "DCP a16,X", BinValue = "11011111", BinMask = "11111111", u32Value = 0xDFu, u32Mask = 0xFFu, s32Value = 223, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "DEC", Name = "DEC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "DEC a8", BinValue = "11000110", BinMask = "11111111", u32Value = 0xC6u, u32Mask = 0xFFu, s32Value = 198, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "DEC a16", BinValue = "11001110", BinMask = "11111111", u32Value = 0xCEu, u32Mask = 0xFFu, s32Value = 206, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "DEC a8,X", BinValue = "11010110", BinMask = "11111111", u32Value = 0xD6u, u32Mask = 0xFFu, s32Value = 214, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "DEC a16,X", BinValue = "11011110", BinMask = "11111111", u32Value = 0xDEu, u32Mask = 0xFFu, s32Value = 222, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "DEX", Name = "DEX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "DEX", BinValue = "11001010", BinMask = "11111111", u32Value = 0xCAu, u32Mask = 0xFFu, s32Value = 202, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "DEY", Name = "DEY", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "DEY", BinValue = "10001000", BinMask = "11111111", u32Value = 0x88u, u32Mask = 0xFFu, s32Value = 136, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "EOR", Name = "EOR", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "EOR (a8,X)", BinValue = "01000001", BinMask = "11111111", u32Value = 0x41u, u32Mask = 0xFFu, s32Value = 65, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "EOR a8", BinValue = "01000101", BinMask = "11111111", u32Value = 0x45u, u32Mask = 0xFFu, s32Value = 69, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "EOR #d8", BinValue = "01001001", BinMask = "11111111", u32Value = 0x49u, u32Mask = 0xFFu, s32Value = 73, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "EOR a16", BinValue = "01001101", BinMask = "11111111", u32Value = 0x4Du, u32Mask = 0xFFu, s32Value = 77, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "EOR (a8),Y", BinValue = "01010001", BinMask = "11111111", u32Value = 0x51u, u32Mask = 0xFFu, s32Value = 81, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "EOR a8,X", BinValue = "01010101", BinMask = "11111111", u32Value = 0x55u, u32Mask = 0xFFu, s32Value = 85, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "EOR a16,Y", BinValue = "01011001", BinMask = "11111111", u32Value = 0x59u, u32Mask = 0xFFu, s32Value = 89, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "EOR a16,X", BinValue = "01011101", BinMask = "11111111", u32Value = 0x5Du, u32Mask = 0xFFu, s32Value = 93, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "INC", Name = "INC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "INC a8", BinValue = "11100110", BinMask = "11111111", u32Value = 0xE6u, u32Mask = 0xFFu, s32Value = 230, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "INC a16", BinValue = "11101110", BinMask = "11111111", u32Value = 0xEEu, u32Mask = 0xFFu, s32Value = 238, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "INC a8,X", BinValue = "11110110", BinMask = "11111111", u32Value = 0xF6u, u32Mask = 0xFFu, s32Value = 246, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "INC a16,X", BinValue = "11111110", BinMask = "11111111", u32Value = 0xFEu, u32Mask = 0xFFu, s32Value = 254, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "INX", Name = "INX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "INX", BinValue = "11101000", BinMask = "11111111", u32Value = 0xE8u, u32Mask = 0xFFu, s32Value = 232, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "INY", Name = "INY", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "INY", BinValue = "11001000", BinMask = "11111111", u32Value = 0xC8u, u32Mask = 0xFFu, s32Value = 200, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "ISC", Name = "ISC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "ISC (a8,X)", BinValue = "11100011", BinMask = "11111111", u32Value = 0xE3u, u32Mask = 0xFFu, s32Value = 227, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "ISC a8", BinValue = "11100111", BinMask = "11111111", u32Value = 0xE7u, u32Mask = 0xFFu, s32Value = 231, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "ISC a16", BinValue = "11101111", BinMask = "11111111", u32Value = 0xEFu, u32Mask = 0xFFu, s32Value = 239, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "ISC (a8),Y", BinValue = "11110011", BinMask = "11111111", u32Value = 0xF3u, u32Mask = 0xFFu, s32Value = 243, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "ISC a8,X", BinValue = "11110111", BinMask = "11111111", u32Value = 0xF7u, u32Mask = 0xFFu, s32Value = 247, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "ISC a16,Y", BinValue = "11111011", BinMask = "11111111", u32Value = 0xFBu, u32Mask = 0xFFu, s32Value = 251, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "ISC a16,X", BinValue = "11111111", BinMask = "11111111", u32Value = 0xFFu, u32Mask = 0xFFu, s32Value = 255, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "JMP", Name = "JMP", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "JMP a16", BinValue = "01001100", BinMask = "11111111", u32Value = 0x4Cu, u32Mask = 0xFFu, s32Value = 76, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "JMP (a16)", BinValue = "01101100", BinMask = "11111111", u32Value = 0x6Cu, u32Mask = 0xFFu, s32Value = 108, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "JSR", Name = "JSR", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "JSR a16", BinValue = "00100000", BinMask = "11111111", u32Value = 0x20u, u32Mask = 0xFFu, s32Value = 32, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "KIL", Name = "KIL", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "KIL", BinValue = "00000010", BinMask = "11111111", u32Value = 0x2u, u32Mask = 0xFFu, s32Value = 2, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "00010010", BinMask = "11111111", u32Value = 0x12u, u32Mask = 0xFFu, s32Value = 18, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "00100010", BinMask = "11111111", u32Value = 0x22u, u32Mask = 0xFFu, s32Value = 34, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "00110010", BinMask = "11111111", u32Value = 0x32u, u32Mask = 0xFFu, s32Value = 50, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "01000010", BinMask = "11111111", u32Value = 0x42u, u32Mask = 0xFFu, s32Value = 66, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "01010010", BinMask = "11111111", u32Value = 0x52u, u32Mask = 0xFFu, s32Value = 82, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "01100010", BinMask = "11111111", u32Value = 0x62u, u32Mask = 0xFFu, s32Value = 98, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "01110010", BinMask = "11111111", u32Value = 0x72u, u32Mask = 0xFFu, s32Value = 114, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "10010010", BinMask = "11111111", u32Value = 0x92u, u32Mask = 0xFFu, s32Value = 146, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "10110010", BinMask = "11111111", u32Value = 0xB2u, u32Mask = 0xFFu, s32Value = 178, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "11010010", BinMask = "11111111", u32Value = 0xD2u, u32Mask = 0xFFu, s32Value = 210, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "KIL", BinValue = "11110010", BinMask = "11111111", u32Value = 0xF2u, u32Mask = 0xFFu, s32Value = 242, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
            ] },
            new() { Instruction = "LAS", Name = "LAS", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "LAS a16,Y", BinValue = "10111011", BinMask = "11111111", u32Value = 0xBBu, u32Mask = 0xFFu, s32Value = 187, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "LAX", Name = "LAX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "LAX (a8,X)", BinValue = "10100011", BinMask = "11111111", u32Value = 0xA3u, u32Mask = 0xFFu, s32Value = 163, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "LAX a8", BinValue = "10100111", BinMask = "11111111", u32Value = 0xA7u, u32Mask = 0xFFu, s32Value = 167, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "LAX #d8", BinValue = "10101011", BinMask = "11111111", u32Value = 0xABu, u32Mask = 0xFFu, s32Value = 171, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
                new() { Syntax = "LAX a16", BinValue = "10101111", BinMask = "11111111", u32Value = 0xAFu, u32Mask = 0xFFu, s32Value = 175, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "LAX (a8),Y", BinValue = "10110011", BinMask = "11111111", u32Value = 0xB3u, u32Mask = 0xFFu, s32Value = 179, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "LAX a8,Y", BinValue = "10110111", BinMask = "11111111", u32Value = 0xB7u, u32Mask = 0xFFu, s32Value = 183, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "LAX a16,Y", BinValue = "10111111", BinMask = "11111111", u32Value = 0xBFu, u32Mask = 0xFFu, s32Value = 191, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "LDA", Name = "LDA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "LDA (a8,X)", BinValue = "10100001", BinMask = "11111111", u32Value = 0xA1u, u32Mask = 0xFFu, s32Value = 161, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDA a8", BinValue = "10100101", BinMask = "11111111", u32Value = 0xA5u, u32Mask = 0xFFu, s32Value = 165, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDA #d8", BinValue = "10101001", BinMask = "11111111", u32Value = 0xA9u, u32Mask = 0xFFu, s32Value = 169, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDA a16", BinValue = "10101101", BinMask = "11111111", u32Value = 0xADu, u32Mask = 0xFFu, s32Value = 173, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "LDA (a8),Y", BinValue = "10110001", BinMask = "11111111", u32Value = 0xB1u, u32Mask = 0xFFu, s32Value = 177, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDA a8,X", BinValue = "10110101", BinMask = "11111111", u32Value = 0xB5u, u32Mask = 0xFFu, s32Value = 181, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDA a16,Y", BinValue = "10111001", BinMask = "11111111", u32Value = 0xB9u, u32Mask = 0xFFu, s32Value = 185, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "LDA a16,X", BinValue = "10111101", BinMask = "11111111", u32Value = 0xBDu, u32Mask = 0xFFu, s32Value = 189, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "LDX", Name = "LDX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "LDX #d8", BinValue = "10100010", BinMask = "11111111", u32Value = 0xA2u, u32Mask = 0xFFu, s32Value = 162, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDX a8", BinValue = "10100110", BinMask = "11111111", u32Value = 0xA6u, u32Mask = 0xFFu, s32Value = 166, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDX a16", BinValue = "10101110", BinMask = "11111111", u32Value = 0xAEu, u32Mask = 0xFFu, s32Value = 174, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "LDX a8,Y", BinValue = "10110110", BinMask = "11111111", u32Value = 0xB6u, u32Mask = 0xFFu, s32Value = 182, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDX a16,Y", BinValue = "10111110", BinMask = "11111111", u32Value = 0xBEu, u32Mask = 0xFFu, s32Value = 190, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "LDY", Name = "LDY", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "LDY #d8", BinValue = "10100000", BinMask = "11111111", u32Value = 0xA0u, u32Mask = 0xFFu, s32Value = 160, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDY a8", BinValue = "10100100", BinMask = "11111111", u32Value = 0xA4u, u32Mask = 0xFFu, s32Value = 164, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDY a16", BinValue = "10101100", BinMask = "11111111", u32Value = 0xACu, u32Mask = 0xFFu, s32Value = 172, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "LDY a8,X", BinValue = "10110100", BinMask = "11111111", u32Value = 0xB4u, u32Mask = 0xFFu, s32Value = 180, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LDY a16,X", BinValue = "10111100", BinMask = "11111111", u32Value = 0xBCu, u32Mask = 0xFFu, s32Value = 188, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "LSR", Name = "LSR", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "LSR a8", BinValue = "01000110", BinMask = "11111111", u32Value = 0x46u, u32Mask = 0xFFu, s32Value = 70, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LSR A", BinValue = "01001010", BinMask = "11111111", u32Value = 0x4Au, u32Mask = 0xFFu, s32Value = 74, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "LSR a16", BinValue = "01001110", BinMask = "11111111", u32Value = 0x4Eu, u32Mask = 0xFFu, s32Value = 78, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "LSR a8,X", BinValue = "01010110", BinMask = "11111111", u32Value = 0x56u, u32Mask = 0xFFu, s32Value = 86, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "LSR a16,X", BinValue = "01011110", BinMask = "11111111", u32Value = 0x5Eu, u32Mask = 0xFFu, s32Value = 94, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "NOP", Name = "NOP", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "NOP a8", BinValue = "00000100", BinMask = "11111111", u32Value = 0x4u, u32Mask = 0xFFu, s32Value = 4, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP a16", BinValue = "00001100", BinMask = "11111111", u32Value = 0xCu, u32Mask = 0xFFu, s32Value = 12, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "NOP a8,X", BinValue = "00010100", BinMask = "11111111", u32Value = 0x14u, u32Mask = 0xFFu, s32Value = 20, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP", BinValue = "00011010", BinMask = "11111111", u32Value = 0x1Au, u32Mask = 0xFFu, s32Value = 26, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "NOP a16,X", BinValue = "00011100", BinMask = "11111111", u32Value = 0x1Cu, u32Mask = 0xFFu, s32Value = 28, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "NOP a8,X", BinValue = "00110100", BinMask = "11111111", u32Value = 0x34u, u32Mask = 0xFFu, s32Value = 52, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP", BinValue = "00111010", BinMask = "11111111", u32Value = 0x3Au, u32Mask = 0xFFu, s32Value = 58, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "NOP a16,X", BinValue = "00111100", BinMask = "11111111", u32Value = 0x3Cu, u32Mask = 0xFFu, s32Value = 60, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "NOP a8", BinValue = "01000100", BinMask = "11111111", u32Value = 0x44u, u32Mask = 0xFFu, s32Value = 68, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP a8,X", BinValue = "01010100", BinMask = "11111111", u32Value = 0x54u, u32Mask = 0xFFu, s32Value = 84, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP", BinValue = "01011010", BinMask = "11111111", u32Value = 0x5Au, u32Mask = 0xFFu, s32Value = 90, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "NOP a16,X", BinValue = "01011100", BinMask = "11111111", u32Value = 0x5Cu, u32Mask = 0xFFu, s32Value = 92, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "NOP a8", BinValue = "01100100", BinMask = "11111111", u32Value = 0x64u, u32Mask = 0xFFu, s32Value = 100, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP a8,X", BinValue = "01110100", BinMask = "11111111", u32Value = 0x74u, u32Mask = 0xFFu, s32Value = 116, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP", BinValue = "01111010", BinMask = "11111111", u32Value = 0x7Au, u32Mask = 0xFFu, s32Value = 122, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "NOP a16,X", BinValue = "01111100", BinMask = "11111111", u32Value = 0x7Cu, u32Mask = 0xFFu, s32Value = 124, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "NOP #d8", BinValue = "10000000", BinMask = "11111111", u32Value = 0x80u, u32Mask = 0xFFu, s32Value = 128, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP #d8", BinValue = "10000010", BinMask = "11111111", u32Value = 0x82u, u32Mask = 0xFFu, s32Value = 130, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP #d8", BinValue = "10001001", BinMask = "11111111", u32Value = 0x89u, u32Mask = 0xFFu, s32Value = 137, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP #d8", BinValue = "11000010", BinMask = "11111111", u32Value = 0xC2u, u32Mask = 0xFFu, s32Value = 194, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP a8,X", BinValue = "11010100", BinMask = "11111111", u32Value = 0xD4u, u32Mask = 0xFFu, s32Value = 212, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP", BinValue = "11011010", BinMask = "11111111", u32Value = 0xDAu, u32Mask = 0xFFu, s32Value = 218, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "NOP a16,X", BinValue = "11011100", BinMask = "11111111", u32Value = 0xDCu, u32Mask = 0xFFu, s32Value = 220, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "NOP #d8", BinValue = "11100010", BinMask = "11111111", u32Value = 0xE2u, u32Mask = 0xFFu, s32Value = 226, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP", BinValue = "11101010", BinMask = "11111111", u32Value = 0xEAu, u32Mask = 0xFFu, s32Value = 234, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "NOP a8,X", BinValue = "11110100", BinMask = "11111111", u32Value = 0xF4u, u32Mask = 0xFFu, s32Value = 244, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "NOP", BinValue = "11111010", BinMask = "11111111", u32Value = 0xFAu, u32Mask = 0xFFu, s32Value = 250, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = false },
                new() { Syntax = "NOP a16,X", BinValue = "11111100", BinMask = "11111111", u32Value = 0xFCu, u32Mask = 0xFFu, s32Value = 252, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "ORA", Name = "ORA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "ORA (a8,X)", BinValue = "00000001", BinMask = "11111111", u32Value = 0x1u, u32Mask = 0xFFu, s32Value = 1, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ORA a8", BinValue = "00000101", BinMask = "11111111", u32Value = 0x5u, u32Mask = 0xFFu, s32Value = 5, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ORA #d8", BinValue = "00001001", BinMask = "11111111", u32Value = 0x9u, u32Mask = 0xFFu, s32Value = 9, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ORA a16", BinValue = "00001101", BinMask = "11111111", u32Value = 0xDu, u32Mask = 0xFFu, s32Value = 13, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "ORA (a8),Y", BinValue = "00010001", BinMask = "11111111", u32Value = 0x11u, u32Mask = 0xFFu, s32Value = 17, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ORA a8,X", BinValue = "00010101", BinMask = "11111111", u32Value = 0x15u, u32Mask = 0xFFu, s32Value = 21, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ORA a16,Y", BinValue = "00011001", BinMask = "11111111", u32Value = 0x19u, u32Mask = 0xFFu, s32Value = 25, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "ORA a16,X", BinValue = "00011101", BinMask = "11111111", u32Value = 0x1Du, u32Mask = 0xFFu, s32Value = 29, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "PHA", Name = "PHA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "PHA", BinValue = "01001000", BinMask = "11111111", u32Value = 0x48u, u32Mask = 0xFFu, s32Value = 72, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "PHP", Name = "PHP", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "PHP", BinValue = "00001000", BinMask = "11111111", u32Value = 0x8u, u32Mask = 0xFFu, s32Value = 8, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "PLA", Name = "PLA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "PLA", BinValue = "01101000", BinMask = "11111111", u32Value = 0x68u, u32Mask = 0xFFu, s32Value = 104, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "PLP", Name = "PLP", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "PLP", BinValue = "00101000", BinMask = "11111111", u32Value = 0x28u, u32Mask = 0xFFu, s32Value = 40, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "RLA", Name = "RLA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "RLA (a8,X)", BinValue = "00100011", BinMask = "11111111", u32Value = 0x23u, u32Mask = 0xFFu, s32Value = 35, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "RLA a8", BinValue = "00100111", BinMask = "11111111", u32Value = 0x27u, u32Mask = 0xFFu, s32Value = 39, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "RLA a16", BinValue = "00101111", BinMask = "11111111", u32Value = 0x2Fu, u32Mask = 0xFFu, s32Value = 47, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "RLA (a8),Y", BinValue = "00110011", BinMask = "11111111", u32Value = 0x33u, u32Mask = 0xFFu, s32Value = 51, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "RLA a8,X", BinValue = "00110111", BinMask = "11111111", u32Value = 0x37u, u32Mask = 0xFFu, s32Value = 55, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "RLA a16,Y", BinValue = "00111011", BinMask = "11111111", u32Value = 0x3Bu, u32Mask = 0xFFu, s32Value = 59, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "RLA a16,X", BinValue = "00111111", BinMask = "11111111", u32Value = 0x3Fu, u32Mask = 0xFFu, s32Value = 63, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "ROL", Name = "ROL", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "ROL a8", BinValue = "00100110", BinMask = "11111111", u32Value = 0x26u, u32Mask = 0xFFu, s32Value = 38, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ROL A", BinValue = "00101010", BinMask = "11111111", u32Value = 0x2Au, u32Mask = 0xFFu, s32Value = 42, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "ROL a16", BinValue = "00101110", BinMask = "11111111", u32Value = 0x2Eu, u32Mask = 0xFFu, s32Value = 46, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "ROL a8,X", BinValue = "00110110", BinMask = "11111111", u32Value = 0x36u, u32Mask = 0xFFu, s32Value = 54, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ROL a16,X", BinValue = "00111110", BinMask = "11111111", u32Value = 0x3Eu, u32Mask = 0xFFu, s32Value = 62, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "ROR", Name = "ROR", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "ROR a8", BinValue = "01100110", BinMask = "11111111", u32Value = 0x66u, u32Mask = 0xFFu, s32Value = 102, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ROR A", BinValue = "01101010", BinMask = "11111111", u32Value = 0x6Au, u32Mask = 0xFFu, s32Value = 106, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
                new() { Syntax = "ROR a16", BinValue = "01101110", BinMask = "11111111", u32Value = 0x6Eu, u32Mask = 0xFFu, s32Value = 110, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "ROR a8,X", BinValue = "01110110", BinMask = "11111111", u32Value = 0x76u, u32Mask = 0xFFu, s32Value = 118, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "ROR a16,X", BinValue = "01111110", BinMask = "11111111", u32Value = 0x7Eu, u32Mask = 0xFFu, s32Value = 126, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "RRA", Name = "RRA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "RRA (a8,X)", BinValue = "01100011", BinMask = "11111111", u32Value = 0x63u, u32Mask = 0xFFu, s32Value = 99, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "RRA a8", BinValue = "01100111", BinMask = "11111111", u32Value = 0x67u, u32Mask = 0xFFu, s32Value = 103, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "RRA a16", BinValue = "01101111", BinMask = "11111111", u32Value = 0x6Fu, u32Mask = 0xFFu, s32Value = 111, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "RRA (a8),Y", BinValue = "01110011", BinMask = "11111111", u32Value = 0x73u, u32Mask = 0xFFu, s32Value = 115, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "RRA a8,X", BinValue = "01110111", BinMask = "11111111", u32Value = 0x77u, u32Mask = 0xFFu, s32Value = 119, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "RRA a16,Y", BinValue = "01111011", BinMask = "11111111", u32Value = 0x7Bu, u32Mask = 0xFFu, s32Value = 123, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "RRA a16,X", BinValue = "01111111", BinMask = "11111111", u32Value = 0x7Fu, u32Mask = 0xFFu, s32Value = 127, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "RTI", Name = "RTI", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "RTI", BinValue = "01000000", BinMask = "11111111", u32Value = 0x40u, u32Mask = 0xFFu, s32Value = 64, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "RTS", Name = "RTS", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "RTS", BinValue = "01100000", BinMask = "11111111", u32Value = 0x60u, u32Mask = 0xFFu, s32Value = 96, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "SAX", Name = "SAX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "SAX (a8,X)", BinValue = "10000011", BinMask = "11111111", u32Value = 0x83u, u32Mask = 0xFFu, s32Value = 131, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SAX a8", BinValue = "10000111", BinMask = "11111111", u32Value = 0x87u, u32Mask = 0xFFu, s32Value = 135, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SAX a16", BinValue = "10001111", BinMask = "11111111", u32Value = 0x8Fu, u32Mask = 0xFFu, s32Value = 143, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "SAX a8,Y", BinValue = "10010111", BinMask = "11111111", u32Value = 0x97u, u32Mask = 0xFFu, s32Value = 151, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
            ] },
            new() { Instruction = "SBC", Name = "SBC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "SBC (a8,X)", BinValue = "11100001", BinMask = "11111111", u32Value = 0xE1u, u32Mask = 0xFFu, s32Value = 225, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "SBC a8", BinValue = "11100101", BinMask = "11111111", u32Value = 0xE5u, u32Mask = 0xFFu, s32Value = 229, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "SBC #d8", BinValue = "11101001", BinMask = "11111111", u32Value = 0xE9u, u32Mask = 0xFFu, s32Value = 233, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = true },
                new() { Syntax = "SBC #d8", BinValue = "11101011", BinMask = "11111111", u32Value = 0xEBu, u32Mask = 0xFFu, s32Value = 235, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SBC a16", BinValue = "11101101", BinMask = "11111111", u32Value = 0xEDu, u32Mask = 0xFFu, s32Value = 237, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "SBC (a8),Y", BinValue = "11110001", BinMask = "11111111", u32Value = 0xF1u, u32Mask = 0xFFu, s32Value = 241, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "SBC a8,X", BinValue = "11110101", BinMask = "11111111", u32Value = 0xF5u, u32Mask = 0xFFu, s32Value = 245, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "SBC a16,Y", BinValue = "11111001", BinMask = "11111111", u32Value = 0xF9u, u32Mask = 0xFFu, s32Value = 249, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "SBC a16,X", BinValue = "11111101", BinMask = "11111111", u32Value = 0xFDu, u32Mask = 0xFFu, s32Value = 253, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "SEC", Name = "SEC", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "SEC", BinValue = "00111000", BinMask = "11111111", u32Value = 0x38u, u32Mask = 0xFFu, s32Value = 56, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "SED", Name = "SED", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "SED", BinValue = "11111000", BinMask = "11111111", u32Value = 0xF8u, u32Mask = 0xFFu, s32Value = 248, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "SEI", Name = "SEI", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "SEI", BinValue = "01111000", BinMask = "11111111", u32Value = 0x78u, u32Mask = 0xFFu, s32Value = 120, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "SHX", Name = "SHX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "SHX a16,Y", BinValue = "10011110", BinMask = "11111111", u32Value = 0x9Eu, u32Mask = 0xFFu, s32Value = 158, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "SHY", Name = "SHY", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "SHY a16,X", BinValue = "10011100", BinMask = "11111111", u32Value = 0x9Cu, u32Mask = 0xFFu, s32Value = 156, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "SLO", Name = "SLO", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "SLO (a8,X)", BinValue = "00000011", BinMask = "11111111", u32Value = 0x3u, u32Mask = 0xFFu, s32Value = 3, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SLO a8", BinValue = "00000111", BinMask = "11111111", u32Value = 0x7u, u32Mask = 0xFFu, s32Value = 7, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SLO a16", BinValue = "00001111", BinMask = "11111111", u32Value = 0xFu, u32Mask = 0xFFu, s32Value = 15, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "SLO (a8),Y", BinValue = "00010011", BinMask = "11111111", u32Value = 0x13u, u32Mask = 0xFFu, s32Value = 19, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SLO a8,X", BinValue = "00010111", BinMask = "11111111", u32Value = 0x17u, u32Mask = 0xFFu, s32Value = 23, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SLO a16,Y", BinValue = "00011011", BinMask = "11111111", u32Value = 0x1Bu, u32Mask = 0xFFu, s32Value = 27, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "SLO a16,X", BinValue = "00011111", BinMask = "11111111", u32Value = 0x1Fu, u32Mask = 0xFFu, s32Value = 31, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "SRE", Name = "SRE", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "SRE (a8,X)", BinValue = "01000011", BinMask = "11111111", u32Value = 0x43u, u32Mask = 0xFFu, s32Value = 67, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SRE a8", BinValue = "01000111", BinMask = "11111111", u32Value = 0x47u, u32Mask = 0xFFu, s32Value = 71, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SRE a16", BinValue = "01001111", BinMask = "11111111", u32Value = 0x4Fu, u32Mask = 0xFFu, s32Value = 79, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "SRE (a8),Y", BinValue = "01010011", BinMask = "11111111", u32Value = 0x53u, u32Mask = 0xFFu, s32Value = 83, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SRE a8,X", BinValue = "01010111", BinMask = "11111111", u32Value = 0x57u, u32Mask = 0xFFu, s32Value = 87, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = false },
                new() { Syntax = "SRE a16,Y", BinValue = "01011011", BinMask = "11111111", u32Value = 0x5Bu, u32Mask = 0xFFu, s32Value = 91, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
                new() { Syntax = "SRE a16,X", BinValue = "01011111", BinMask = "11111111", u32Value = 0x5Fu, u32Mask = 0xFFu, s32Value = 95, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "STA", Name = "STA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "STA (a8,X)", BinValue = "10000001", BinMask = "11111111", u32Value = 0x81u, u32Mask = 0xFFu, s32Value = 129, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "STA a8", BinValue = "10000101", BinMask = "11111111", u32Value = 0x85u, u32Mask = 0xFFu, s32Value = 133, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "STA a16", BinValue = "10001101", BinMask = "11111111", u32Value = 0x8Du, u32Mask = 0xFFu, s32Value = 141, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "STA (a8),Y", BinValue = "10010001", BinMask = "11111111", u32Value = 0x91u, u32Mask = 0xFFu, s32Value = 145, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "STA a8,X", BinValue = "10010101", BinMask = "11111111", u32Value = 0x95u, u32Mask = 0xFFu, s32Value = 149, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "STA a16,Y", BinValue = "10011001", BinMask = "11111111", u32Value = 0x99u, u32Mask = 0xFFu, s32Value = 153, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "STA a16,X", BinValue = "10011101", BinMask = "11111111", u32Value = 0x9Du, u32Mask = 0xFFu, s32Value = 157, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
            ] },
            new() { Instruction = "STX", Name = "STX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "STX a8", BinValue = "10000110", BinMask = "11111111", u32Value = 0x86u, u32Mask = 0xFFu, s32Value = 134, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "STX a16", BinValue = "10001110", BinMask = "11111111", u32Value = 0x8Eu, u32Mask = 0xFFu, s32Value = 142, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "STX a8,Y", BinValue = "10010110", BinMask = "11111111", u32Value = 0x96u, u32Mask = 0xFFu, s32Value = 150, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "STY", Name = "STY", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "STY a8", BinValue = "10000100", BinMask = "11111111", u32Value = 0x84u, u32Mask = 0xFFu, s32Value = 132, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
                new() { Syntax = "STY a16", BinValue = "10001100", BinMask = "11111111", u32Value = 0x8Cu, u32Mask = 0xFFu, s32Value = 140, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = true },
                new() { Syntax = "STY a8,X", BinValue = "10010100", BinMask = "11111111", u32Value = 0x94u, u32Mask = 0xFFu, s32Value = 148, s32Mask = 255, Fields = ["opcode", "a8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["a8"], Length = 2, IsOfficial = true },
            ] },
            new() { Instruction = "TAS", Name = "TAS", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "TAS a16,Y", BinValue = "10011011", BinMask = "11111111", u32Value = 0x9Bu, u32Mask = 0xFFu, s32Value = 155, s32Mask = 255, Fields = ["opcode", "a16"], FieldSize = [16], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFFFu], RegOrder = ["a16"], Length = 3, IsOfficial = false },
            ] },
            new() { Instruction = "TAX", Name = "TAX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "TAX", BinValue = "10101010", BinMask = "11111111", u32Value = 0xAAu, u32Mask = 0xFFu, s32Value = 170, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "TAY", Name = "TAY", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "TAY", BinValue = "10101000", BinMask = "11111111", u32Value = 0xA8u, u32Mask = 0xFFu, s32Value = 168, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "TSX", Name = "TSX", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "TSX", BinValue = "10111010", BinMask = "11111111", u32Value = 0xBAu, u32Mask = 0xFFu, s32Value = 186, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "TXA", Name = "TXA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "TXA", BinValue = "10001010", BinMask = "11111111", u32Value = 0x8Au, u32Mask = 0xFFu, s32Value = 138, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "TXS", Name = "TXS", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "TXS", BinValue = "10011010", BinMask = "11111111", u32Value = 0x9Au, u32Mask = 0xFFu, s32Value = 154, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "TYA", Name = "TYA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "TYA", BinValue = "10011000", BinMask = "11111111", u32Value = 0x98u, u32Mask = 0xFFu, s32Value = 152, s32Mask = 255, Fields = ["opcode"], FieldSize = [], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1, IsOfficial = true },
            ] },
            new() { Instruction = "XAA", Name = "XAA", Processor = "M6502", Syntaxes =
            [
                new() { Syntax = "XAA #d8", BinValue = "10001011", BinMask = "11111111", u32Value = 0x8Bu, u32Mask = 0xFFu, s32Value = 139, s32Mask = 255, Fields = ["opcode", "d8"], FieldSize = [8], RegisterCount = 1, RegShiftAmount = [0x8u], RegMask = [0xFFu], RegOrder = ["d8"], Length = 2, IsOfficial = false },
            ] },
        ];
    }
}
