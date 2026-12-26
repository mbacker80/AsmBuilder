namespace Processors
{
    public static partial class W65C816
    {
        private static readonly AssemblyStruct[] MasterInstructionsTemplate =
        [
            new() { Instruction = "ADC", Name = "Add with Carry", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "ADC (dp,X)", BinValue = "0000000001100001", BinMask = "0000000011111111", u32Value = 0x61u, u32Mask = 0xFFu, s32Value = 97, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC sr,S", BinValue = "0000000001100011", BinMask = "0000000011111111", u32Value = 0x63u, u32Mask = 0xFFu, s32Value = 99, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "ADC dp", BinValue = "0000000001100101", BinMask = "0000000011111111", u32Value = 0x65u, u32Mask = 0xFFu, s32Value = 101, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC [dp]", BinValue = "0000000001100111", BinMask = "0000000011111111", u32Value = 0x67u, u32Mask = 0xFFu, s32Value = 103, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC #immM", BinValue = "000000000000000001101001", BinMask = "000000000000000011111111", u32Value = 0x69u, u32Mask = 0xFFu, s32Value = 105, s32Mask = 255, Fields = ["immM", "OP"], FieldSize = [-1, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immM"], Length = 3 },
                new() { Syntax = "ADC addr16", BinValue = "000000000000000001101101", BinMask = "000000000000000011111111", u32Value = 0x6Du, u32Mask = 0xFFu, s32Value = 109, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "ADC addr24", BinValue = "00000000000000000000000001101111", BinMask = "00000000000000000000000011111111", u32Value = 0x6Fu, u32Mask = 0xFFu, s32Value = 111, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
                new() { Syntax = "ADC (dp),Y", BinValue = "0000000001110001", BinMask = "0000000011111111", u32Value = 0x71u, u32Mask = 0xFFu, s32Value = 113, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC (dp)", BinValue = "0000000001110010", BinMask = "0000000011111111", u32Value = 0x72u, u32Mask = 0xFFu, s32Value = 114, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC (sr,S),Y", BinValue = "0000000001110011", BinMask = "0000000011111111", u32Value = 0x73u, u32Mask = 0xFFu, s32Value = 115, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "ADC dp,X", BinValue = "0000000001110101", BinMask = "0000000011111111", u32Value = 0x75u, u32Mask = 0xFFu, s32Value = 117, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC [dp],Y", BinValue = "0000000001110111", BinMask = "0000000011111111", u32Value = 0x77u, u32Mask = 0xFFu, s32Value = 119, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC addr16,Y", BinValue = "000000000000000001111001", BinMask = "000000000000000011111111", u32Value = 0x79u, u32Mask = 0xFFu, s32Value = 121, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "ADC addr16,X", BinValue = "000000000000000001111101", BinMask = "000000000000000011111111", u32Value = 0x7Du, u32Mask = 0xFFu, s32Value = 125, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "ADC addr24,X", BinValue = "00000000000000000000000001111111", BinMask = "00000000000000000000000011111111", u32Value = 0x7Fu, u32Mask = 0xFFu, s32Value = 127, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
            ] },
            new() { Instruction = "AND", Name = "Logical AND", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "AND (dp,X)", BinValue = "0000000000100001", BinMask = "0000000011111111", u32Value = 0x21u, u32Mask = 0xFFu, s32Value = 33, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND sr,S", BinValue = "0000000000100011", BinMask = "0000000011111111", u32Value = 0x23u, u32Mask = 0xFFu, s32Value = 35, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "AND dp", BinValue = "0000000000100101", BinMask = "0000000011111111", u32Value = 0x25u, u32Mask = 0xFFu, s32Value = 37, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND [dp]", BinValue = "0000000000100111", BinMask = "0000000011111111", u32Value = 0x27u, u32Mask = 0xFFu, s32Value = 39, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND #immM", BinValue = "000000000000000000101001", BinMask = "000000000000000011111111", u32Value = 0x29u, u32Mask = 0xFFu, s32Value = 41, s32Mask = 255, Fields = ["immM", "OP"], FieldSize = [-1, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immM"], Length = 3 },
                new() { Syntax = "AND addr16", BinValue = "000000000000000000101101", BinMask = "000000000000000011111111", u32Value = 0x2Du, u32Mask = 0xFFu, s32Value = 45, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "AND addr24", BinValue = "00000000000000000000000000101111", BinMask = "00000000000000000000000011111111", u32Value = 0x2Fu, u32Mask = 0xFFu, s32Value = 47, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
                new() { Syntax = "AND (dp),Y", BinValue = "0000000000110001", BinMask = "0000000011111111", u32Value = 0x31u, u32Mask = 0xFFu, s32Value = 49, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND (dp)", BinValue = "0000000000110010", BinMask = "0000000011111111", u32Value = 0x32u, u32Mask = 0xFFu, s32Value = 50, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND (sr,S),Y", BinValue = "0000000000110011", BinMask = "0000000011111111", u32Value = 0x33u, u32Mask = 0xFFu, s32Value = 51, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "AND dp,X", BinValue = "0000000000110101", BinMask = "0000000011111111", u32Value = 0x35u, u32Mask = 0xFFu, s32Value = 53, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND [dp],Y", BinValue = "0000000000110111", BinMask = "0000000011111111", u32Value = 0x37u, u32Mask = 0xFFu, s32Value = 55, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND addr16,Y", BinValue = "000000000000000000111001", BinMask = "000000000000000011111111", u32Value = 0x39u, u32Mask = 0xFFu, s32Value = 57, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "AND addr16,X", BinValue = "000000000000000000111101", BinMask = "000000000000000011111111", u32Value = 0x3Du, u32Mask = 0xFFu, s32Value = 61, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "AND addr24,X", BinValue = "00000000000000000000000000111111", BinMask = "00000000000000000000000011111111", u32Value = 0x3Fu, u32Mask = 0xFFu, s32Value = 63, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
            ] },
            new() { Instruction = "ASL", Name = "Arithmetic Shift Left", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "ASL dp", BinValue = "0000000000000110", BinMask = "0000000011111111", u32Value = 0x06u, u32Mask = 0xFFu, s32Value = 6, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ASL A", BinValue = "00001010", BinMask = "11111111", u32Value = 0x0Au, u32Mask = 0xFFu, s32Value = 10, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "ASL addr16", BinValue = "000000000000000000001110", BinMask = "000000000000000011111111", u32Value = 0x0Eu, u32Mask = 0xFFu, s32Value = 14, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "ASL dp,X", BinValue = "0000000000010110", BinMask = "0000000011111111", u32Value = 0x16u, u32Mask = 0xFFu, s32Value = 22, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ASL addr16,X", BinValue = "000000000000000000011110", BinMask = "000000000000000011111111", u32Value = 0x1Eu, u32Mask = 0xFFu, s32Value = 30, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "BCC", Name = "Branch if Carry Clear", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BCC offset8", BinValue = "0000000010010000", BinMask = "0000000011111111", u32Value = 0x90u, u32Mask = 0xFFu, s32Value = 144, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BCS", Name = "Branch if Carry Set", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BCS offset8", BinValue = "0000000010110000", BinMask = "0000000011111111", u32Value = 0xB0u, u32Mask = 0xFFu, s32Value = 176, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BEQ", Name = "Branch if Equal", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BEQ offset8", BinValue = "0000000011110000", BinMask = "0000000011111111", u32Value = 0xF0u, u32Mask = 0xFFu, s32Value = 240, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BIT", Name = "Bit Test", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BIT dp", BinValue = "0000000000100100", BinMask = "0000000011111111", u32Value = 0x24u, u32Mask = 0xFFu, s32Value = 36, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "BIT addr16", BinValue = "000000000000000000101100", BinMask = "000000000000000011111111", u32Value = 0x2Cu, u32Mask = 0xFFu, s32Value = 44, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "BIT dp,X", BinValue = "0000000000110100", BinMask = "0000000011111111", u32Value = 0x34u, u32Mask = 0xFFu, s32Value = 52, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "BIT addr16,X", BinValue = "000000000000000000111100", BinMask = "000000000000000011111111", u32Value = 0x3Cu, u32Mask = 0xFFu, s32Value = 60, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "BIT #immM", BinValue = "000000000000000010001001", BinMask = "000000000000000011111111", u32Value = 0x89u, u32Mask = 0xFFu, s32Value = 137, s32Mask = 255, Fields = ["immM", "OP"], FieldSize = [-1, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immM"], Length = 3 },
            ] },
            new() { Instruction = "BMI", Name = "Branch if Minus", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BMI offset8", BinValue = "0000000000110000", BinMask = "0000000011111111", u32Value = 0x30u, u32Mask = 0xFFu, s32Value = 48, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BNE", Name = "Branch if Not Equal", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BNE offset8", BinValue = "0000000011010000", BinMask = "0000000011111111", u32Value = 0xD0u, u32Mask = 0xFFu, s32Value = 208, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BPL", Name = "Branch if Plus", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BPL offset8", BinValue = "0000000000010000", BinMask = "0000000011111111", u32Value = 0x10u, u32Mask = 0xFFu, s32Value = 16, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BRA", Name = "Branch Always", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BRA offset8", BinValue = "0000000010000000", BinMask = "0000000011111111", u32Value = 0x80u, u32Mask = 0xFFu, s32Value = 128, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BRK", Name = "Software Break", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BRK #signature", BinValue = "0000000000000000", BinMask = "0000000011111111", u32Value = 0x00u, u32Mask = 0xFFu, s32Value = 0, s32Mask = 255, Fields = ["signature", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["signature"], Length = 2 },
            ] },
            new() { Instruction = "BRL", Name = "Branch Relative Long", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BRL offset16", BinValue = "000000000000000010000010", BinMask = "000000000000000011111111", u32Value = 0x82u, u32Mask = 0xFFu, s32Value = 130, s32Mask = 255, Fields = ["offset16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["offset16"], Length = 3 },
            ] },
            new() { Instruction = "BVC", Name = "Branch if Overflow Clear", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BVC offset8", BinValue = "0000000001010000", BinMask = "0000000011111111", u32Value = 0x50u, u32Mask = 0xFFu, s32Value = 80, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BVS", Name = "Branch if Overflow Set", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "BVS offset8", BinValue = "0000000001110000", BinMask = "0000000011111111", u32Value = 0x70u, u32Mask = 0xFFu, s32Value = 112, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "CLC", Name = "Clear Carry", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "CLC", BinValue = "00011000", BinMask = "11111111", u32Value = 0x18u, u32Mask = 0xFFu, s32Value = 24, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "CLD", Name = "Clear Decimal", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "CLD", BinValue = "11011000", BinMask = "11111111", u32Value = 0xD8u, u32Mask = 0xFFu, s32Value = 216, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "CLI", Name = "Clear Interrupt Disable", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "CLI", BinValue = "01011000", BinMask = "11111111", u32Value = 0x58u, u32Mask = 0xFFu, s32Value = 88, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "CLV", Name = "Clear Overflow", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "CLV", BinValue = "10111000", BinMask = "11111111", u32Value = 0xB8u, u32Mask = 0xFFu, s32Value = 184, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "CMP", Name = "Compare Accumulator", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "CMP (dp,X)", BinValue = "0000000011000001", BinMask = "0000000011111111", u32Value = 0xC1u, u32Mask = 0xFFu, s32Value = 193, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP sr,S", BinValue = "0000000011000011", BinMask = "0000000011111111", u32Value = 0xC3u, u32Mask = 0xFFu, s32Value = 195, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "CMP dp", BinValue = "0000000011000101", BinMask = "0000000011111111", u32Value = 0xC5u, u32Mask = 0xFFu, s32Value = 197, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP [dp]", BinValue = "0000000011000111", BinMask = "0000000011111111", u32Value = 0xC7u, u32Mask = 0xFFu, s32Value = 199, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP #immM", BinValue = "000000000000000011001001", BinMask = "000000000000000011111111", u32Value = 0xC9u, u32Mask = 0xFFu, s32Value = 201, s32Mask = 255, Fields = ["immM", "OP"], FieldSize = [-1, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immM"], Length = 3 },
                new() { Syntax = "CMP addr16", BinValue = "000000000000000011001101", BinMask = "000000000000000011111111", u32Value = 0xCDu, u32Mask = 0xFFu, s32Value = 205, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "CMP addr24", BinValue = "00000000000000000000000011001111", BinMask = "00000000000000000000000011111111", u32Value = 0xCFu, u32Mask = 0xFFu, s32Value = 207, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
                new() { Syntax = "CMP (dp),Y", BinValue = "0000000011010001", BinMask = "0000000011111111", u32Value = 0xD1u, u32Mask = 0xFFu, s32Value = 209, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP (dp)", BinValue = "0000000011010010", BinMask = "0000000011111111", u32Value = 0xD2u, u32Mask = 0xFFu, s32Value = 210, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP (sr,S),Y", BinValue = "0000000011010011", BinMask = "0000000011111111", u32Value = 0xD3u, u32Mask = 0xFFu, s32Value = 211, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "CMP dp,X", BinValue = "0000000011010101", BinMask = "0000000011111111", u32Value = 0xD5u, u32Mask = 0xFFu, s32Value = 213, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP [dp],Y", BinValue = "0000000011010111", BinMask = "0000000011111111", u32Value = 0xD7u, u32Mask = 0xFFu, s32Value = 215, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP addr16,Y", BinValue = "000000000000000011011001", BinMask = "000000000000000011111111", u32Value = 0xD9u, u32Mask = 0xFFu, s32Value = 217, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "CMP addr16,X", BinValue = "000000000000000011011101", BinMask = "000000000000000011111111", u32Value = 0xDDu, u32Mask = 0xFFu, s32Value = 221, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "CMP addr24,X", BinValue = "00000000000000000000000011011111", BinMask = "00000000000000000000000011111111", u32Value = 0xDFu, u32Mask = 0xFFu, s32Value = 223, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
            ] },
            new() { Instruction = "COP", Name = "Coprocessor Interrupt", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "COP #signature", BinValue = "0000000000000010", BinMask = "0000000011111111", u32Value = 0x02u, u32Mask = 0xFFu, s32Value = 2, s32Mask = 255, Fields = ["signature", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["signature"], Length = 2 },
            ] },
            new() { Instruction = "CPX", Name = "Compare Index X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "CPX #immX", BinValue = "000000000000000011100000", BinMask = "000000000000000011111111", u32Value = 0xE0u, u32Mask = 0xFFu, s32Value = 224, s32Mask = 255, Fields = ["immX", "OP"], FieldSize = [-2, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immX"], Length = 3 },
                new() { Syntax = "CPX dp", BinValue = "0000000011100100", BinMask = "0000000011111111", u32Value = 0xE4u, u32Mask = 0xFFu, s32Value = 228, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CPX addr16", BinValue = "000000000000000011101100", BinMask = "000000000000000011111111", u32Value = 0xECu, u32Mask = 0xFFu, s32Value = 236, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "CPY", Name = "Compare Index Y", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "CPY #immX", BinValue = "000000000000000011000000", BinMask = "000000000000000011111111", u32Value = 0xC0u, u32Mask = 0xFFu, s32Value = 192, s32Mask = 255, Fields = ["immX", "OP"], FieldSize = [-2, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immX"], Length = 3 },
                new() { Syntax = "CPY dp", BinValue = "0000000011000100", BinMask = "0000000011111111", u32Value = 0xC4u, u32Mask = 0xFFu, s32Value = 196, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CPY addr16", BinValue = "000000000000000011001100", BinMask = "000000000000000011111111", u32Value = 0xCCu, u32Mask = 0xFFu, s32Value = 204, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "DEC", Name = "Decrement", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "DEC A", BinValue = "00111010", BinMask = "11111111", u32Value = 0x3Au, u32Mask = 0xFFu, s32Value = 58, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "DEC dp", BinValue = "0000000011000110", BinMask = "0000000011111111", u32Value = 0xC6u, u32Mask = 0xFFu, s32Value = 198, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "DEC addr16", BinValue = "000000000000000011001110", BinMask = "000000000000000011111111", u32Value = 0xCEu, u32Mask = 0xFFu, s32Value = 206, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "DEC dp,X", BinValue = "0000000011010110", BinMask = "0000000011111111", u32Value = 0xD6u, u32Mask = 0xFFu, s32Value = 214, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "DEC addr16,X", BinValue = "000000000000000011011110", BinMask = "000000000000000011111111", u32Value = 0xDEu, u32Mask = 0xFFu, s32Value = 222, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "DEX", Name = "Decrement X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "DEX", BinValue = "11001010", BinMask = "11111111", u32Value = 0xCAu, u32Mask = 0xFFu, s32Value = 202, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "DEY", Name = "Decrement Y", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "DEY", BinValue = "10001000", BinMask = "11111111", u32Value = 0x88u, u32Mask = 0xFFu, s32Value = 136, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "EOR", Name = "Exclusive OR", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "EOR (dp,X)", BinValue = "0000000001000001", BinMask = "0000000011111111", u32Value = 0x41u, u32Mask = 0xFFu, s32Value = 65, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR sr,S", BinValue = "0000000001000011", BinMask = "0000000011111111", u32Value = 0x43u, u32Mask = 0xFFu, s32Value = 67, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "EOR dp", BinValue = "0000000001000101", BinMask = "0000000011111111", u32Value = 0x45u, u32Mask = 0xFFu, s32Value = 69, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR [dp]", BinValue = "0000000001000111", BinMask = "0000000011111111", u32Value = 0x47u, u32Mask = 0xFFu, s32Value = 71, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR #immM", BinValue = "000000000000000001001001", BinMask = "000000000000000011111111", u32Value = 0x49u, u32Mask = 0xFFu, s32Value = 73, s32Mask = 255, Fields = ["immM", "OP"], FieldSize = [-1, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immM"], Length = 3 },
                new() { Syntax = "EOR addr16", BinValue = "000000000000000001001101", BinMask = "000000000000000011111111", u32Value = 0x4Du, u32Mask = 0xFFu, s32Value = 77, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "EOR addr24", BinValue = "00000000000000000000000001001111", BinMask = "00000000000000000000000011111111", u32Value = 0x4Fu, u32Mask = 0xFFu, s32Value = 79, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
                new() { Syntax = "EOR (dp),Y", BinValue = "0000000001010001", BinMask = "0000000011111111", u32Value = 0x51u, u32Mask = 0xFFu, s32Value = 81, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR (dp)", BinValue = "0000000001010010", BinMask = "0000000011111111", u32Value = 0x52u, u32Mask = 0xFFu, s32Value = 82, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR (sr,S),Y", BinValue = "0000000001010011", BinMask = "0000000011111111", u32Value = 0x53u, u32Mask = 0xFFu, s32Value = 83, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "EOR dp,X", BinValue = "0000000001010101", BinMask = "0000000011111111", u32Value = 0x55u, u32Mask = 0xFFu, s32Value = 85, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR [dp],Y", BinValue = "0000000001010111", BinMask = "0000000011111111", u32Value = 0x57u, u32Mask = 0xFFu, s32Value = 87, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR addr16,Y", BinValue = "000000000000000001011001", BinMask = "000000000000000011111111", u32Value = 0x59u, u32Mask = 0xFFu, s32Value = 89, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "EOR addr16,X", BinValue = "000000000000000001011101", BinMask = "000000000000000011111111", u32Value = 0x5Du, u32Mask = 0xFFu, s32Value = 93, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "EOR addr24,X", BinValue = "00000000000000000000000001011111", BinMask = "00000000000000000000000011111111", u32Value = 0x5Fu, u32Mask = 0xFFu, s32Value = 95, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
            ] },
            new() { Instruction = "INC", Name = "Increment", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "INC A", BinValue = "00011010", BinMask = "11111111", u32Value = 0x1Au, u32Mask = 0xFFu, s32Value = 26, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "INC dp", BinValue = "0000000011100110", BinMask = "0000000011111111", u32Value = 0xE6u, u32Mask = 0xFFu, s32Value = 230, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "INC addr16", BinValue = "000000000000000011101110", BinMask = "000000000000000011111111", u32Value = 0xEEu, u32Mask = 0xFFu, s32Value = 238, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "INC dp,X", BinValue = "0000000011110110", BinMask = "0000000011111111", u32Value = 0xF6u, u32Mask = 0xFFu, s32Value = 246, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "INC addr16,X", BinValue = "000000000000000011111110", BinMask = "000000000000000011111111", u32Value = 0xFEu, u32Mask = 0xFFu, s32Value = 254, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "INX", Name = "Increment X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "INX", BinValue = "11101000", BinMask = "11111111", u32Value = 0xE8u, u32Mask = 0xFFu, s32Value = 232, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "INY", Name = "Increment Y", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "INY", BinValue = "11001000", BinMask = "11111111", u32Value = 0xC8u, u32Mask = 0xFFu, s32Value = 200, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "JML", Name = "Jump Long", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "JML addr24", BinValue = "00000000000000000000000001011100", BinMask = "00000000000000000000000011111111", u32Value = 0x5Cu, u32Mask = 0xFFu, s32Value = 92, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
                new() { Syntax = "JML [addr16]", BinValue = "000000000000000011011100", BinMask = "000000000000000011111111", u32Value = 0xDCu, u32Mask = 0xFFu, s32Value = 220, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "JMP", Name = "Jump", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "JMP addr16", BinValue = "000000000000000001001100", BinMask = "000000000000000011111111", u32Value = 0x4Cu, u32Mask = 0xFFu, s32Value = 76, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "JMP (addr16)", BinValue = "000000000000000001101100", BinMask = "000000000000000011111111", u32Value = 0x6Cu, u32Mask = 0xFFu, s32Value = 108, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "JMP (addr16,X)", BinValue = "000000000000000001111100", BinMask = "000000000000000011111111", u32Value = 0x7Cu, u32Mask = 0xFFu, s32Value = 124, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "JSL", Name = "Jump to Subroutine Long", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "JSL addr24", BinValue = "00000000000000000000000000100010", BinMask = "00000000000000000000000011111111", u32Value = 0x22u, u32Mask = 0xFFu, s32Value = 34, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
            ] },
            new() { Instruction = "JSR", Name = "Jump to Subroutine", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "JSR addr16", BinValue = "000000000000000000100000", BinMask = "000000000000000011111111", u32Value = 0x20u, u32Mask = 0xFFu, s32Value = 32, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "JSR (addr16,X)", BinValue = "000000000000000011111100", BinMask = "000000000000000011111111", u32Value = 0xFCu, u32Mask = 0xFFu, s32Value = 252, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "LDA", Name = "Load Accumulator", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "LDA (dp,X)", BinValue = "0000000010100001", BinMask = "0000000011111111", u32Value = 0xA1u, u32Mask = 0xFFu, s32Value = 161, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDA sr,S", BinValue = "0000000010100011", BinMask = "0000000011111111", u32Value = 0xA3u, u32Mask = 0xFFu, s32Value = 163, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "LDA dp", BinValue = "0000000010100101", BinMask = "0000000011111111", u32Value = 0xA5u, u32Mask = 0xFFu, s32Value = 165, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDA [dp]", BinValue = "0000000010100111", BinMask = "0000000011111111", u32Value = 0xA7u, u32Mask = 0xFFu, s32Value = 167, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDA #immM", BinValue = "000000000000000010101001", BinMask = "000000000000000011111111", u32Value = 0xA9u, u32Mask = 0xFFu, s32Value = 169, s32Mask = 255, Fields = ["immM", "OP"], FieldSize = [-1, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immM"], Length = 3 },
                new() { Syntax = "LDA addr16", BinValue = "000000000000000010101101", BinMask = "000000000000000011111111", u32Value = 0xADu, u32Mask = 0xFFu, s32Value = 173, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "LDA addr24", BinValue = "00000000000000000000000010101111", BinMask = "00000000000000000000000011111111", u32Value = 0xAFu, u32Mask = 0xFFu, s32Value = 175, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
                new() { Syntax = "LDA (dp),Y", BinValue = "0000000010110001", BinMask = "0000000011111111", u32Value = 0xB1u, u32Mask = 0xFFu, s32Value = 177, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDA (dp)", BinValue = "0000000010110010", BinMask = "0000000011111111", u32Value = 0xB2u, u32Mask = 0xFFu, s32Value = 178, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDA (sr,S),Y", BinValue = "0000000010110011", BinMask = "0000000011111111", u32Value = 0xB3u, u32Mask = 0xFFu, s32Value = 179, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "LDA dp,X", BinValue = "0000000010110101", BinMask = "0000000011111111", u32Value = 0xB5u, u32Mask = 0xFFu, s32Value = 181, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDA [dp],Y", BinValue = "0000000010110111", BinMask = "0000000011111111", u32Value = 0xB7u, u32Mask = 0xFFu, s32Value = 183, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDA addr16,Y", BinValue = "000000000000000010111001", BinMask = "000000000000000011111111", u32Value = 0xB9u, u32Mask = 0xFFu, s32Value = 185, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "LDA addr16,X", BinValue = "000000000000000010111101", BinMask = "000000000000000011111111", u32Value = 0xBDu, u32Mask = 0xFFu, s32Value = 189, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "LDA addr24,X", BinValue = "00000000000000000000000010111111", BinMask = "00000000000000000000000011111111", u32Value = 0xBFu, u32Mask = 0xFFu, s32Value = 191, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
            ] },
            new() { Instruction = "LDX", Name = "Load Index X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "LDX #immX", BinValue = "000000000000000010100010", BinMask = "000000000000000011111111", u32Value = 0xA2u, u32Mask = 0xFFu, s32Value = 162, s32Mask = 255, Fields = ["immX", "OP"], FieldSize = [-2, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immX"], Length = 3 },
                new() { Syntax = "LDX dp", BinValue = "0000000010100110", BinMask = "0000000011111111", u32Value = 0xA6u, u32Mask = 0xFFu, s32Value = 166, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDX addr16", BinValue = "000000000000000010101110", BinMask = "000000000000000011111111", u32Value = 0xAEu, u32Mask = 0xFFu, s32Value = 174, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "LDX dp,Y", BinValue = "0000000010110110", BinMask = "0000000011111111", u32Value = 0xB6u, u32Mask = 0xFFu, s32Value = 182, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDX addr16,Y", BinValue = "000000000000000010111110", BinMask = "000000000000000011111111", u32Value = 0xBEu, u32Mask = 0xFFu, s32Value = 190, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "LDY", Name = "Load Index Y", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "LDY #immX", BinValue = "000000000000000010100000", BinMask = "000000000000000011111111", u32Value = 0xA0u, u32Mask = 0xFFu, s32Value = 160, s32Mask = 255, Fields = ["immX", "OP"], FieldSize = [-2, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immX"], Length = 3 },
                new() { Syntax = "LDY dp", BinValue = "0000000010100100", BinMask = "0000000011111111", u32Value = 0xA4u, u32Mask = 0xFFu, s32Value = 164, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDY addr16", BinValue = "000000000000000010101100", BinMask = "000000000000000011111111", u32Value = 0xACu, u32Mask = 0xFFu, s32Value = 172, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "LDY dp,X", BinValue = "0000000010110100", BinMask = "0000000011111111", u32Value = 0xB4u, u32Mask = 0xFFu, s32Value = 180, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LDY addr16,X", BinValue = "000000000000000010111100", BinMask = "000000000000000011111111", u32Value = 0xBCu, u32Mask = 0xFFu, s32Value = 188, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "LSR", Name = "Logical Shift Right", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "LSR dp", BinValue = "0000000001000110", BinMask = "0000000011111111", u32Value = 0x46u, u32Mask = 0xFFu, s32Value = 70, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LSR A", BinValue = "01001010", BinMask = "11111111", u32Value = 0x4Au, u32Mask = 0xFFu, s32Value = 74, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "LSR addr16", BinValue = "000000000000000001001110", BinMask = "000000000000000011111111", u32Value = 0x4Eu, u32Mask = 0xFFu, s32Value = 78, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "LSR dp,X", BinValue = "0000000001010110", BinMask = "0000000011111111", u32Value = 0x56u, u32Mask = 0xFFu, s32Value = 86, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LSR addr16,X", BinValue = "000000000000000001011110", BinMask = "000000000000000011111111", u32Value = 0x5Eu, u32Mask = 0xFFu, s32Value = 94, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "MVN", Name = "Block Move Next", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "MVN sourceBank, destBank", BinValue = "000000000000000001010100", BinMask = "000000000000000011111111", u32Value = 0x54u, u32Mask = 0xFFu, s32Value = 84, s32Mask = 255, Fields = ["sourceBank", "destBank", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["sourceBank", "destBank"], Length = 3 },
            ] },
            new() { Instruction = "MVP", Name = "Block Move Previous", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "MVP sourceBank, destBank", BinValue = "000000000000000001000100", BinMask = "000000000000000011111111", u32Value = 0x44u, u32Mask = 0xFFu, s32Value = 68, s32Mask = 255, Fields = ["sourceBank", "destBank", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["sourceBank", "destBank"], Length = 3 },
            ] },
            new() { Instruction = "NOP", Name = "No Operation", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "NOP", BinValue = "11101010", BinMask = "11111111", u32Value = 0xEAu, u32Mask = 0xFFu, s32Value = 234, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "ORA", Name = "Logical OR", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "ORA (dp,X)", BinValue = "0000000000000001", BinMask = "0000000011111111", u32Value = 0x01u, u32Mask = 0xFFu, s32Value = 1, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ORA sr,S", BinValue = "0000000000000011", BinMask = "0000000011111111", u32Value = 0x03u, u32Mask = 0xFFu, s32Value = 3, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "ORA dp", BinValue = "0000000000000101", BinMask = "0000000011111111", u32Value = 0x05u, u32Mask = 0xFFu, s32Value = 5, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ORA [dp]", BinValue = "0000000000000111", BinMask = "0000000011111111", u32Value = 0x07u, u32Mask = 0xFFu, s32Value = 7, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ORA #immM", BinValue = "000000000000000000001001", BinMask = "000000000000000011111111", u32Value = 0x09u, u32Mask = 0xFFu, s32Value = 9, s32Mask = 255, Fields = ["immM", "OP"], FieldSize = [-1, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immM"], Length = 3 },
                new() { Syntax = "ORA addr16", BinValue = "000000000000000000001101", BinMask = "000000000000000011111111", u32Value = 0x0Du, u32Mask = 0xFFu, s32Value = 13, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "ORA addr24", BinValue = "00000000000000000000000000001111", BinMask = "00000000000000000000000011111111", u32Value = 0x0Fu, u32Mask = 0xFFu, s32Value = 15, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
                new() { Syntax = "ORA (dp),Y", BinValue = "0000000000010001", BinMask = "0000000011111111", u32Value = 0x11u, u32Mask = 0xFFu, s32Value = 17, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ORA (dp)", BinValue = "0000000000010010", BinMask = "0000000011111111", u32Value = 0x12u, u32Mask = 0xFFu, s32Value = 18, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ORA (sr,S),Y", BinValue = "0000000000010011", BinMask = "0000000011111111", u32Value = 0x13u, u32Mask = 0xFFu, s32Value = 19, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "ORA dp,X", BinValue = "0000000000010101", BinMask = "0000000011111111", u32Value = 0x15u, u32Mask = 0xFFu, s32Value = 21, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ORA [dp],Y", BinValue = "0000000000010111", BinMask = "0000000011111111", u32Value = 0x17u, u32Mask = 0xFFu, s32Value = 23, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ORA addr16,Y", BinValue = "000000000000000000011001", BinMask = "000000000000000011111111", u32Value = 0x19u, u32Mask = 0xFFu, s32Value = 25, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "ORA addr16,X", BinValue = "000000000000000000011101", BinMask = "000000000000000011111111", u32Value = 0x1Du, u32Mask = 0xFFu, s32Value = 29, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "ORA addr24,X", BinValue = "00000000000000000000000000011111", BinMask = "00000000000000000000000011111111", u32Value = 0x1Fu, u32Mask = 0xFFu, s32Value = 31, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
            ] },
            new() { Instruction = "PEA", Name = "Push Effective Absolute Address", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PEA addr16", BinValue = "000000000000000011110100", BinMask = "000000000000000011111111", u32Value = 0xF4u, u32Mask = 0xFFu, s32Value = 244, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "PEI", Name = "Push Effective Indirect Address", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PEI (dp)", BinValue = "0000000011010100", BinMask = "0000000011111111", u32Value = 0xD4u, u32Mask = 0xFFu, s32Value = 212, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
            ] },
            new() { Instruction = "PER", Name = "Push Effective PC-Relative Address", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PER offset16", BinValue = "000000000000000001100010", BinMask = "000000000000000011111111", u32Value = 0x62u, u32Mask = 0xFFu, s32Value = 98, s32Mask = 255, Fields = ["offset16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["offset16"], Length = 3 },
            ] },
            new() { Instruction = "PHA", Name = "Push Accumulator", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PHA", BinValue = "01001000", BinMask = "11111111", u32Value = 0x48u, u32Mask = 0xFFu, s32Value = 72, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PHB", Name = "Push Data Bank", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PHB", BinValue = "10001011", BinMask = "11111111", u32Value = 0x8Bu, u32Mask = 0xFFu, s32Value = 139, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PHD", Name = "Push Direct Page", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PHD", BinValue = "00001011", BinMask = "11111111", u32Value = 0x0Bu, u32Mask = 0xFFu, s32Value = 11, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PHK", Name = "Push Program Bank", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PHK", BinValue = "01001011", BinMask = "11111111", u32Value = 0x4Bu, u32Mask = 0xFFu, s32Value = 75, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PHP", Name = "Push Processor Status", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PHP", BinValue = "00001000", BinMask = "11111111", u32Value = 0x08u, u32Mask = 0xFFu, s32Value = 8, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PHX", Name = "Push X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PHX", BinValue = "11011010", BinMask = "11111111", u32Value = 0xDAu, u32Mask = 0xFFu, s32Value = 218, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PHY", Name = "Push Y", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PHY", BinValue = "01011010", BinMask = "11111111", u32Value = 0x5Au, u32Mask = 0xFFu, s32Value = 90, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PLA", Name = "Pull Accumulator", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PLA", BinValue = "01101000", BinMask = "11111111", u32Value = 0x68u, u32Mask = 0xFFu, s32Value = 104, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PLB", Name = "Pull Data Bank", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PLB", BinValue = "10101011", BinMask = "11111111", u32Value = 0xABu, u32Mask = 0xFFu, s32Value = 171, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PLD", Name = "Pull Direct Page", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PLD", BinValue = "00101011", BinMask = "11111111", u32Value = 0x2Bu, u32Mask = 0xFFu, s32Value = 43, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PLP", Name = "Pull Processor Status", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PLP", BinValue = "00101000", BinMask = "11111111", u32Value = 0x28u, u32Mask = 0xFFu, s32Value = 40, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PLX", Name = "Pull X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PLX", BinValue = "11111010", BinMask = "11111111", u32Value = 0xFAu, u32Mask = 0xFFu, s32Value = 250, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PLY", Name = "Pull Y", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "PLY", BinValue = "01111010", BinMask = "11111111", u32Value = 0x7Au, u32Mask = 0xFFu, s32Value = 122, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "REP", Name = "Reset Processor Status Bits", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "REP #imm8", BinValue = "0000000011000010", BinMask = "0000000011111111", u32Value = 0xC2u, u32Mask = 0xFFu, s32Value = 194, s32Mask = 255, Fields = ["imm8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm8"], Length = 2 },
            ] },
            new() { Instruction = "ROL", Name = "Rotate Left", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "ROL dp", BinValue = "0000000000100110", BinMask = "0000000011111111", u32Value = 0x26u, u32Mask = 0xFFu, s32Value = 38, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ROL A", BinValue = "00101010", BinMask = "11111111", u32Value = 0x2Au, u32Mask = 0xFFu, s32Value = 42, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "ROL addr16", BinValue = "000000000000000000101110", BinMask = "000000000000000011111111", u32Value = 0x2Eu, u32Mask = 0xFFu, s32Value = 46, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "ROL dp,X", BinValue = "0000000000110110", BinMask = "0000000011111111", u32Value = 0x36u, u32Mask = 0xFFu, s32Value = 54, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ROL addr16,X", BinValue = "000000000000000000111110", BinMask = "000000000000000011111111", u32Value = 0x3Eu, u32Mask = 0xFFu, s32Value = 62, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "ROR", Name = "Rotate Right", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "ROR dp", BinValue = "0000000001100110", BinMask = "0000000011111111", u32Value = 0x66u, u32Mask = 0xFFu, s32Value = 102, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ROR A", BinValue = "01101010", BinMask = "11111111", u32Value = 0x6Au, u32Mask = 0xFFu, s32Value = 106, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "ROR addr16", BinValue = "000000000000000001101110", BinMask = "000000000000000011111111", u32Value = 0x6Eu, u32Mask = 0xFFu, s32Value = 110, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "ROR dp,X", BinValue = "0000000001110110", BinMask = "0000000011111111", u32Value = 0x76u, u32Mask = 0xFFu, s32Value = 118, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ROR addr16,X", BinValue = "000000000000000001111110", BinMask = "000000000000000011111111", u32Value = 0x7Eu, u32Mask = 0xFFu, s32Value = 126, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "RTI", Name = "Return from Interrupt", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "RTI", BinValue = "01000000", BinMask = "11111111", u32Value = 0x40u, u32Mask = 0xFFu, s32Value = 64, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "RTL", Name = "Return from Long Subroutine", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "RTL", BinValue = "01101011", BinMask = "11111111", u32Value = 0x6Bu, u32Mask = 0xFFu, s32Value = 107, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "RTS", Name = "Return from Subroutine", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "RTS", BinValue = "01100000", BinMask = "11111111", u32Value = 0x60u, u32Mask = 0xFFu, s32Value = 96, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "SBC", Name = "Subtract with Borrow", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "SBC (dp,X)", BinValue = "0000000011100001", BinMask = "0000000011111111", u32Value = 0xE1u, u32Mask = 0xFFu, s32Value = 225, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC sr,S", BinValue = "0000000011100011", BinMask = "0000000011111111", u32Value = 0xE3u, u32Mask = 0xFFu, s32Value = 227, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "SBC dp", BinValue = "0000000011100101", BinMask = "0000000011111111", u32Value = 0xE5u, u32Mask = 0xFFu, s32Value = 229, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC [dp]", BinValue = "0000000011100111", BinMask = "0000000011111111", u32Value = 0xE7u, u32Mask = 0xFFu, s32Value = 231, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC #immM", BinValue = "000000000000000011101001", BinMask = "000000000000000011111111", u32Value = 0xE9u, u32Mask = 0xFFu, s32Value = 233, s32Mask = 255, Fields = ["immM", "OP"], FieldSize = [-1, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["immM"], Length = 3 },
                new() { Syntax = "SBC addr16", BinValue = "000000000000000011101101", BinMask = "000000000000000011111111", u32Value = 0xEDu, u32Mask = 0xFFu, s32Value = 237, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "SBC addr24", BinValue = "00000000000000000000000011101111", BinMask = "00000000000000000000000011111111", u32Value = 0xEFu, u32Mask = 0xFFu, s32Value = 239, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
                new() { Syntax = "SBC (dp),Y", BinValue = "0000000011110001", BinMask = "0000000011111111", u32Value = 0xF1u, u32Mask = 0xFFu, s32Value = 241, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC (dp)", BinValue = "0000000011110010", BinMask = "0000000011111111", u32Value = 0xF2u, u32Mask = 0xFFu, s32Value = 242, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC (sr,S),Y", BinValue = "0000000011110011", BinMask = "0000000011111111", u32Value = 0xF3u, u32Mask = 0xFFu, s32Value = 243, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "SBC dp,X", BinValue = "0000000011110101", BinMask = "0000000011111111", u32Value = 0xF5u, u32Mask = 0xFFu, s32Value = 245, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC [dp],Y", BinValue = "0000000011110111", BinMask = "0000000011111111", u32Value = 0xF7u, u32Mask = 0xFFu, s32Value = 247, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC addr16,Y", BinValue = "000000000000000011111001", BinMask = "000000000000000011111111", u32Value = 0xF9u, u32Mask = 0xFFu, s32Value = 249, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "SBC addr16,X", BinValue = "000000000000000011111101", BinMask = "000000000000000011111111", u32Value = 0xFDu, u32Mask = 0xFFu, s32Value = 253, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "SBC addr24,X", BinValue = "00000000000000000000000011111111", BinMask = "00000000000000000000000011111111", u32Value = 0xFFu, u32Mask = 0xFFu, s32Value = 255, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
            ] },
            new() { Instruction = "SEC", Name = "Set Carry", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "SEC", BinValue = "00111000", BinMask = "11111111", u32Value = 0x38u, u32Mask = 0xFFu, s32Value = 56, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "SED", Name = "Set Decimal", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "SED", BinValue = "11111000", BinMask = "11111111", u32Value = 0xF8u, u32Mask = 0xFFu, s32Value = 248, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "SEI", Name = "Set Interrupt Disable", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "SEI", BinValue = "01111000", BinMask = "11111111", u32Value = 0x78u, u32Mask = 0xFFu, s32Value = 120, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "SEP", Name = "Set Processor Status Bits", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "SEP #imm8", BinValue = "0000000011100010", BinMask = "0000000011111111", u32Value = 0xE2u, u32Mask = 0xFFu, s32Value = 226, s32Mask = 255, Fields = ["imm8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm8"], Length = 2 },
            ] },
            new() { Instruction = "STA", Name = "Store Accumulator", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "STA (dp,X)", BinValue = "0000000010000001", BinMask = "0000000011111111", u32Value = 0x81u, u32Mask = 0xFFu, s32Value = 129, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STA sr,S", BinValue = "0000000010000011", BinMask = "0000000011111111", u32Value = 0x83u, u32Mask = 0xFFu, s32Value = 131, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "STA dp", BinValue = "0000000010000101", BinMask = "0000000011111111", u32Value = 0x85u, u32Mask = 0xFFu, s32Value = 133, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STA [dp]", BinValue = "0000000010000111", BinMask = "0000000011111111", u32Value = 0x87u, u32Mask = 0xFFu, s32Value = 135, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STA addr16", BinValue = "000000000000000010001101", BinMask = "000000000000000011111111", u32Value = 0x8Du, u32Mask = 0xFFu, s32Value = 141, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "STA addr24", BinValue = "00000000000000000000000010001111", BinMask = "00000000000000000000000011111111", u32Value = 0x8Fu, u32Mask = 0xFFu, s32Value = 143, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
                new() { Syntax = "STA (dp),Y", BinValue = "0000000010010001", BinMask = "0000000011111111", u32Value = 0x91u, u32Mask = 0xFFu, s32Value = 145, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STA (dp)", BinValue = "0000000010010010", BinMask = "0000000011111111", u32Value = 0x92u, u32Mask = 0xFFu, s32Value = 146, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STA (sr,S),Y", BinValue = "0000000010010011", BinMask = "0000000011111111", u32Value = 0x93u, u32Mask = 0xFFu, s32Value = 147, s32Mask = 255, Fields = ["sr", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["sr"], Length = 2 },
                new() { Syntax = "STA dp,X", BinValue = "0000000010010101", BinMask = "0000000011111111", u32Value = 0x95u, u32Mask = 0xFFu, s32Value = 149, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STA [dp],Y", BinValue = "0000000010010111", BinMask = "0000000011111111", u32Value = 0x97u, u32Mask = 0xFFu, s32Value = 151, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STA addr16,Y", BinValue = "000000000000000010011001", BinMask = "000000000000000011111111", u32Value = 0x99u, u32Mask = 0xFFu, s32Value = 153, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "STA addr16,X", BinValue = "000000000000000010011101", BinMask = "000000000000000011111111", u32Value = 0x9Du, u32Mask = 0xFFu, s32Value = 157, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "STA addr24,X", BinValue = "00000000000000000000000010011111", BinMask = "00000000000000000000000011111111", u32Value = 0x9Fu, u32Mask = 0xFFu, s32Value = 159, s32Mask = 255, Fields = ["addr24", "OP"], FieldSize = [24, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [16777215], RegOrder = ["addr24"], Length = 4 },
            ] },
            new() { Instruction = "STP", Name = "Stop Clock", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "STP", BinValue = "11011011", BinMask = "11111111", u32Value = 0xDBu, u32Mask = 0xFFu, s32Value = 219, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "STX", Name = "Store Index X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "STX dp", BinValue = "0000000010000110", BinMask = "0000000011111111", u32Value = 0x86u, u32Mask = 0xFFu, s32Value = 134, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STX addr16", BinValue = "000000000000000010001110", BinMask = "000000000000000011111111", u32Value = 0x8Eu, u32Mask = 0xFFu, s32Value = 142, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "STX dp,Y", BinValue = "0000000010010110", BinMask = "0000000011111111", u32Value = 0x96u, u32Mask = 0xFFu, s32Value = 150, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
            ] },
            new() { Instruction = "STY", Name = "Store Index Y", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "STY dp", BinValue = "0000000010000100", BinMask = "0000000011111111", u32Value = 0x84u, u32Mask = 0xFFu, s32Value = 132, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STY addr16", BinValue = "000000000000000010001100", BinMask = "000000000000000011111111", u32Value = 0x8Cu, u32Mask = 0xFFu, s32Value = 140, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "STY dp,X", BinValue = "0000000010010100", BinMask = "0000000011111111", u32Value = 0x94u, u32Mask = 0xFFu, s32Value = 148, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
            ] },
            new() { Instruction = "STZ", Name = "Store Zero", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "STZ dp", BinValue = "0000000001100100", BinMask = "0000000011111111", u32Value = 0x64u, u32Mask = 0xFFu, s32Value = 100, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STZ dp,X", BinValue = "0000000001110100", BinMask = "0000000011111111", u32Value = 0x74u, u32Mask = 0xFFu, s32Value = 116, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "STZ addr16", BinValue = "000000000000000010011100", BinMask = "000000000000000011111111", u32Value = 0x9Cu, u32Mask = 0xFFu, s32Value = 156, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
                new() { Syntax = "STZ addr16,X", BinValue = "000000000000000010011110", BinMask = "000000000000000011111111", u32Value = 0x9Eu, u32Mask = 0xFFu, s32Value = 158, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "TAX", Name = "Transfer A to X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TAX", BinValue = "10101010", BinMask = "11111111", u32Value = 0xAAu, u32Mask = 0xFFu, s32Value = 170, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TAY", Name = "Transfer A to Y", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TAY", BinValue = "10101000", BinMask = "11111111", u32Value = 0xA8u, u32Mask = 0xFFu, s32Value = 168, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TCD", Name = "Transfer A to Direct Page", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TCD", BinValue = "01011011", BinMask = "11111111", u32Value = 0x5Bu, u32Mask = 0xFFu, s32Value = 91, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TCS", Name = "Transfer A to Stack Pointer", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TCS", BinValue = "00011011", BinMask = "11111111", u32Value = 0x1Bu, u32Mask = 0xFFu, s32Value = 27, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TDC", Name = "Transfer Direct Page to A", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TDC", BinValue = "01111011", BinMask = "11111111", u32Value = 0x7Bu, u32Mask = 0xFFu, s32Value = 123, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TRB", Name = "Test and Reset Memory Bits", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TRB dp", BinValue = "0000000000010100", BinMask = "0000000011111111", u32Value = 0x14u, u32Mask = 0xFFu, s32Value = 20, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "TRB addr16", BinValue = "000000000000000000011100", BinMask = "000000000000000011111111", u32Value = 0x1Cu, u32Mask = 0xFFu, s32Value = 28, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "TSB", Name = "Test and Set Memory Bits", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TSB dp", BinValue = "0000000000000100", BinMask = "0000000011111111", u32Value = 0x04u, u32Mask = 0xFFu, s32Value = 4, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "TSB addr16", BinValue = "000000000000000000001100", BinMask = "000000000000000011111111", u32Value = 0x0Cu, u32Mask = 0xFFu, s32Value = 12, s32Mask = 255, Fields = ["addr16", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["addr16"], Length = 3 },
            ] },
            new() { Instruction = "TSC", Name = "Transfer Stack Pointer to A", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TSC", BinValue = "00111011", BinMask = "11111111", u32Value = 0x3Bu, u32Mask = 0xFFu, s32Value = 59, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TSX", Name = "Transfer Stack Pointer to X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TSX", BinValue = "10111010", BinMask = "11111111", u32Value = 0xBAu, u32Mask = 0xFFu, s32Value = 186, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TXA", Name = "Transfer X to A", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TXA", BinValue = "10001010", BinMask = "11111111", u32Value = 0x8Au, u32Mask = 0xFFu, s32Value = 138, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TXS", Name = "Transfer X to Stack Pointer", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TXS", BinValue = "10011010", BinMask = "11111111", u32Value = 0x9Au, u32Mask = 0xFFu, s32Value = 154, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TXY", Name = "Transfer X to Y", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TXY", BinValue = "10011011", BinMask = "11111111", u32Value = 0x9Bu, u32Mask = 0xFFu, s32Value = 155, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TYA", Name = "Transfer Y to A", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TYA", BinValue = "10011000", BinMask = "11111111", u32Value = 0x98u, u32Mask = 0xFFu, s32Value = 152, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "TYX", Name = "Transfer Y to X", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "TYX", BinValue = "10111011", BinMask = "11111111", u32Value = 0xBBu, u32Mask = 0xFFu, s32Value = 187, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "WAI", Name = "Wait for Interrupt", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "WAI", BinValue = "11001011", BinMask = "11111111", u32Value = 0xCBu, u32Mask = 0xFFu, s32Value = 203, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "WDM", Name = "Reserved Instruction", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "WDM #signature", BinValue = "0000000001000010", BinMask = "0000000011111111", u32Value = 0x42u, u32Mask = 0xFFu, s32Value = 66, s32Mask = 255, Fields = ["signature", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["signature"], Length = 2 },
            ] },
            new() { Instruction = "XBA", Name = "Exchange Accumulator Bytes", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "XBA", BinValue = "11101011", BinMask = "11111111", u32Value = 0xEBu, u32Mask = 0xFFu, s32Value = 235, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "XCE", Name = "Exchange Carry and Emulation Bits", Processor = "W65C816", Syntaxes =
            [
                new() { Syntax = "XCE", BinValue = "11111011", BinMask = "11111111", u32Value = 0xFBu, u32Mask = 0xFFu, s32Value = 251, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
        ];
    }
}
