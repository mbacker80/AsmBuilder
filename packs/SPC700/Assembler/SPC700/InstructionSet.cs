namespace Processors
{
    public static partial class SPC700
    {
        private static readonly AssemblyStruct[] MasterInstructionsTemplate =
        [
            new() { Instruction = "ADC", Name = "ADC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "ADC A,dp", BinValue = "0000000010000100", BinMask = "0000000011111111", u32Value = 0x84u, u32Mask = 0xFFu, s32Value = 132, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC A,abs", BinValue = "000000000000000010000101", BinMask = "000000000000000011111111", u32Value = 0x85u, u32Mask = 0xFFu, s32Value = 133, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "ADC A,(X)", BinValue = "10000110", BinMask = "11111111", u32Value = 0x86u, u32Mask = 0xFFu, s32Value = 134, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "ADC A,(dp+X)", BinValue = "0000000010000111", BinMask = "0000000011111111", u32Value = 0x87u, u32Mask = 0xFFu, s32Value = 135, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC A,#imm", BinValue = "0000000010001000", BinMask = "0000000011111111", u32Value = 0x88u, u32Mask = 0xFFu, s32Value = 136, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "ADC dst,src", BinValue = "000000000000000010001001", BinMask = "000000000000000011111111", u32Value = 0x89u, u32Mask = 0xFFu, s32Value = 137, s32Mask = 255, Fields = ["dst", "src", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "src"], Length = 3 },
                new() { Syntax = "ADC A,dp+X", BinValue = "0000000010010100", BinMask = "0000000011111111", u32Value = 0x94u, u32Mask = 0xFFu, s32Value = 148, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC A,abs+X", BinValue = "000000000000000010010101", BinMask = "000000000000000011111111", u32Value = 0x95u, u32Mask = 0xFFu, s32Value = 149, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "ADC A,abs+Y", BinValue = "000000000000000010010110", BinMask = "000000000000000011111111", u32Value = 0x96u, u32Mask = 0xFFu, s32Value = 150, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "ADC A,(dp)+Y", BinValue = "0000000010010111", BinMask = "0000000011111111", u32Value = 0x97u, u32Mask = 0xFFu, s32Value = 151, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ADC dst,#imm", BinValue = "000000000000000010011000", BinMask = "000000000000000011111111", u32Value = 0x98u, u32Mask = 0xFFu, s32Value = 152, s32Mask = 255, Fields = ["dst", "imm", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "imm"], Length = 3 },
                new() { Syntax = "ADC (X),(Y)", BinValue = "10011001", BinMask = "11111111", u32Value = 0x99u, u32Mask = 0xFFu, s32Value = 153, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "ADDW", Name = "ADDW", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "ADDW YA,dp", BinValue = "0000000001111010", BinMask = "0000000011111111", u32Value = 0x7Au, u32Mask = 0xFFu, s32Value = 122, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
            ] },
            new() { Instruction = "AND", Name = "AND", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "AND A,dp", BinValue = "0000000000100100", BinMask = "0000000011111111", u32Value = 0x24u, u32Mask = 0xFFu, s32Value = 36, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND A,abs", BinValue = "000000000000000000100101", BinMask = "000000000000000011111111", u32Value = 0x25u, u32Mask = 0xFFu, s32Value = 37, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "AND A,(X)", BinValue = "00100110", BinMask = "11111111", u32Value = 0x26u, u32Mask = 0xFFu, s32Value = 38, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "AND A,(dp+X)", BinValue = "0000000000100111", BinMask = "0000000011111111", u32Value = 0x27u, u32Mask = 0xFFu, s32Value = 39, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND A,#imm", BinValue = "0000000000101000", BinMask = "0000000011111111", u32Value = 0x28u, u32Mask = 0xFFu, s32Value = 40, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "AND dst,src", BinValue = "000000000000000000101001", BinMask = "000000000000000011111111", u32Value = 0x29u, u32Mask = 0xFFu, s32Value = 41, s32Mask = 255, Fields = ["dst", "src", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "src"], Length = 3 },
                new() { Syntax = "AND A,dp+X", BinValue = "0000000000110100", BinMask = "0000000011111111", u32Value = 0x34u, u32Mask = 0xFFu, s32Value = 52, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND A,abs+X", BinValue = "000000000000000000110101", BinMask = "000000000000000011111111", u32Value = 0x35u, u32Mask = 0xFFu, s32Value = 53, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "AND A,abs+Y", BinValue = "000000000000000000110110", BinMask = "000000000000000011111111", u32Value = 0x36u, u32Mask = 0xFFu, s32Value = 54, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "AND A,(dp)+Y", BinValue = "0000000000110111", BinMask = "0000000011111111", u32Value = 0x37u, u32Mask = 0xFFu, s32Value = 55, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "AND dst,#imm", BinValue = "000000000000000000111000", BinMask = "000000000000000011111111", u32Value = 0x38u, u32Mask = 0xFFu, s32Value = 56, s32Mask = 255, Fields = ["dst", "imm", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "imm"], Length = 3 },
                new() { Syntax = "AND (X),(Y)", BinValue = "00111001", BinMask = "11111111", u32Value = 0x39u, u32Mask = 0xFFu, s32Value = 57, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "AND1", Name = "AND1", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "AND1 C,bitaddr.bit", BinValue = "000000000000000001001010", BinMask = "000000000000000011111111", u32Value = 0x4Au, u32Mask = 0xFFu, s32Value = 74, s32Mask = 255, Fields = ["bitaddr", "bit", "OP"], FieldSize = [13, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 21], RegMask = [8191, 7], RegOrder = ["bitaddr", "bit"], Length = 3 },
                new() { Syntax = "AND1 C,/bitaddr.bit", BinValue = "000000000000000001101010", BinMask = "000000000000000011111111", u32Value = 0x6Au, u32Mask = 0xFFu, s32Value = 106, s32Mask = 255, Fields = ["bitaddr", "bit", "OP"], FieldSize = [13, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 21], RegMask = [8191, 7], RegOrder = ["bitaddr", "bit"], Length = 3 },
            ] },
            new() { Instruction = "ASL", Name = "ASL", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "ASL dp", BinValue = "0000000000001011", BinMask = "0000000011111111", u32Value = 0x0Bu, u32Mask = 0xFFu, s32Value = 11, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ASL abs", BinValue = "000000000000000000001100", BinMask = "000000000000000011111111", u32Value = 0x0Cu, u32Mask = 0xFFu, s32Value = 12, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "ASL dp+X", BinValue = "0000000000011011", BinMask = "0000000011111111", u32Value = 0x1Bu, u32Mask = 0xFFu, s32Value = 27, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ASL A", BinValue = "00011100", BinMask = "11111111", u32Value = 0x1Cu, u32Mask = 0xFFu, s32Value = 28, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "BBC", Name = "BBC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BBC dp.BITSEL,offset8", BinValue = "000000000000000000010011", BinMask = "000000000000000000011111", u32Value = 0x13u, u32Mask = 0x1Fu, s32Value = 19, s32Mask = 31, Fields = ["dp", "offset8", "BITSEL", "OP"], FieldSize = [8, 8, 3, 8], RegisterCount = 3, RegShiftAmount = [8, 16, 5], RegMask = [255, 255, 7], RegOrder = ["dp", "offset8", "BITSEL"], Length = 3 },
            ] },
            new() { Instruction = "BBS", Name = "BBS", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BBS dp.BITSEL,offset8", BinValue = "000000000000000000000011", BinMask = "000000000000000000011111", u32Value = 0x03u, u32Mask = 0x1Fu, s32Value = 3, s32Mask = 31, Fields = ["dp", "offset8", "BITSEL", "OP"], FieldSize = [8, 8, 3, 8], RegisterCount = 3, RegShiftAmount = [8, 16, 5], RegMask = [255, 255, 7], RegOrder = ["dp", "offset8", "BITSEL"], Length = 3 },
            ] },
            new() { Instruction = "BCC", Name = "BCC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BCC offset8", BinValue = "0000000010010000", BinMask = "0000000011111111", u32Value = 0x90u, u32Mask = 0xFFu, s32Value = 144, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BCS", Name = "BCS", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BCS offset8", BinValue = "0000000010110000", BinMask = "0000000011111111", u32Value = 0xB0u, u32Mask = 0xFFu, s32Value = 176, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BEQ", Name = "BEQ", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BEQ offset8", BinValue = "0000000011110000", BinMask = "0000000011111111", u32Value = 0xF0u, u32Mask = 0xFFu, s32Value = 240, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BMI", Name = "BMI", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BMI offset8", BinValue = "0000000000110000", BinMask = "0000000011111111", u32Value = 0x30u, u32Mask = 0xFFu, s32Value = 48, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BNE", Name = "BNE", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BNE offset8", BinValue = "0000000011010000", BinMask = "0000000011111111", u32Value = 0xD0u, u32Mask = 0xFFu, s32Value = 208, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BPL", Name = "BPL", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BPL offset8", BinValue = "0000000000010000", BinMask = "0000000011111111", u32Value = 0x10u, u32Mask = 0xFFu, s32Value = 16, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BRA", Name = "BRA", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BRA offset8", BinValue = "0000000000101111", BinMask = "0000000011111111", u32Value = 0x2Fu, u32Mask = 0xFFu, s32Value = 47, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BRK", Name = "BRK", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BRK", BinValue = "00001111", BinMask = "11111111", u32Value = 0x0Fu, u32Mask = 0xFFu, s32Value = 15, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "BVC", Name = "BVC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BVC offset8", BinValue = "0000000001010000", BinMask = "0000000011111111", u32Value = 0x50u, u32Mask = 0xFFu, s32Value = 80, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "BVS", Name = "BVS", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "BVS offset8", BinValue = "0000000001110000", BinMask = "0000000011111111", u32Value = 0x70u, u32Mask = 0xFFu, s32Value = 112, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "CALL", Name = "CALL", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "CALL abs", BinValue = "000000000000000000111111", BinMask = "000000000000000011111111", u32Value = 0x3Fu, u32Mask = 0xFFu, s32Value = 63, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
            ] },
            new() { Instruction = "CBNE", Name = "CBNE", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "CBNE dp,offset8", BinValue = "000000000000000000101110", BinMask = "000000000000000011111111", u32Value = 0x2Eu, u32Mask = 0xFFu, s32Value = 46, s32Mask = 255, Fields = ["dp", "offset8", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [8, 16], RegMask = [255, 255], RegOrder = ["dp", "offset8"], Length = 3 },
                new() { Syntax = "CBNE dp+X,offset8", BinValue = "000000000000000011011110", BinMask = "000000000000000011111111", u32Value = 0xDEu, u32Mask = 0xFFu, s32Value = 222, s32Mask = 255, Fields = ["dp", "offset8", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [8, 16], RegMask = [255, 255], RegOrder = ["dp", "offset8"], Length = 3 },
            ] },
            new() { Instruction = "CLR1", Name = "CLR1", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "CLR1 dp.BITSEL", BinValue = "0000000000010010", BinMask = "0000000000011111", u32Value = 0x12u, u32Mask = 0x1Fu, s32Value = 18, s32Mask = 31, Fields = ["dp", "BITSEL", "OP"], FieldSize = [8, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 5], RegMask = [255, 7], RegOrder = ["dp", "BITSEL"], Length = 2 },
            ] },
            new() { Instruction = "CLRC", Name = "CLRC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "CLRC", BinValue = "01100000", BinMask = "11111111", u32Value = 0x60u, u32Mask = 0xFFu, s32Value = 96, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "CLRP", Name = "CLRP", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "CLRP", BinValue = "00100000", BinMask = "11111111", u32Value = 0x20u, u32Mask = 0xFFu, s32Value = 32, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "CLRV", Name = "CLRV", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "CLRV", BinValue = "11100000", BinMask = "11111111", u32Value = 0xE0u, u32Mask = 0xFFu, s32Value = 224, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "CMP", Name = "CMP", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "CMP X,abs", BinValue = "000000000000000000011110", BinMask = "000000000000000011111111", u32Value = 0x1Eu, u32Mask = 0xFFu, s32Value = 30, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "CMP X,dp", BinValue = "0000000000111110", BinMask = "0000000011111111", u32Value = 0x3Eu, u32Mask = 0xFFu, s32Value = 62, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP Y,abs", BinValue = "000000000000000001011110", BinMask = "000000000000000011111111", u32Value = 0x5Eu, u32Mask = 0xFFu, s32Value = 94, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "CMP A,dp", BinValue = "0000000001100100", BinMask = "0000000011111111", u32Value = 0x64u, u32Mask = 0xFFu, s32Value = 100, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP A,abs", BinValue = "000000000000000001100101", BinMask = "000000000000000011111111", u32Value = 0x65u, u32Mask = 0xFFu, s32Value = 101, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "CMP A,(X)", BinValue = "01100110", BinMask = "11111111", u32Value = 0x66u, u32Mask = 0xFFu, s32Value = 102, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "CMP A,(dp+X)", BinValue = "0000000001100111", BinMask = "0000000011111111", u32Value = 0x67u, u32Mask = 0xFFu, s32Value = 103, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP A,#imm", BinValue = "0000000001101000", BinMask = "0000000011111111", u32Value = 0x68u, u32Mask = 0xFFu, s32Value = 104, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "CMP dst,src", BinValue = "000000000000000001101001", BinMask = "000000000000000011111111", u32Value = 0x69u, u32Mask = 0xFFu, s32Value = 105, s32Mask = 255, Fields = ["dst", "src", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "src"], Length = 3 },
                new() { Syntax = "CMP A,dp+X", BinValue = "0000000001110100", BinMask = "0000000011111111", u32Value = 0x74u, u32Mask = 0xFFu, s32Value = 116, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP A,abs+X", BinValue = "000000000000000001110101", BinMask = "000000000000000011111111", u32Value = 0x75u, u32Mask = 0xFFu, s32Value = 117, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "CMP A,abs+Y", BinValue = "000000000000000001110110", BinMask = "000000000000000011111111", u32Value = 0x76u, u32Mask = 0xFFu, s32Value = 118, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "CMP A,(dp)+Y", BinValue = "0000000001110111", BinMask = "0000000011111111", u32Value = 0x77u, u32Mask = 0xFFu, s32Value = 119, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP dst,#imm", BinValue = "000000000000000001111000", BinMask = "000000000000000011111111", u32Value = 0x78u, u32Mask = 0xFFu, s32Value = 120, s32Mask = 255, Fields = ["dst", "imm", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "imm"], Length = 3 },
                new() { Syntax = "CMP (X),(Y)", BinValue = "01111001", BinMask = "11111111", u32Value = 0x79u, u32Mask = 0xFFu, s32Value = 121, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "CMP Y,dp", BinValue = "0000000001111110", BinMask = "0000000011111111", u32Value = 0x7Eu, u32Mask = 0xFFu, s32Value = 126, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "CMP Y,#imm", BinValue = "0000000010101101", BinMask = "0000000011111111", u32Value = 0xADu, u32Mask = 0xFFu, s32Value = 173, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "CMP X,#imm", BinValue = "0000000011001000", BinMask = "0000000011111111", u32Value = 0xC8u, u32Mask = 0xFFu, s32Value = 200, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
            ] },
            new() { Instruction = "CMPW", Name = "CMPW", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "CMPW YA,dp", BinValue = "0000000001011010", BinMask = "0000000011111111", u32Value = 0x5Au, u32Mask = 0xFFu, s32Value = 90, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
            ] },
            new() { Instruction = "DAA", Name = "DAA", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "DAA A", BinValue = "11011111", BinMask = "11111111", u32Value = 0xDFu, u32Mask = 0xFFu, s32Value = 223, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "DAS", Name = "DAS", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "DAS A", BinValue = "10111110", BinMask = "11111111", u32Value = 0xBEu, u32Mask = 0xFFu, s32Value = 190, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "DBNZ", Name = "DBNZ", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "DBNZ dp,offset8", BinValue = "000000000000000001101110", BinMask = "000000000000000011111111", u32Value = 0x6Eu, u32Mask = 0xFFu, s32Value = 110, s32Mask = 255, Fields = ["dp", "offset8", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [8, 16], RegMask = [255, 255], RegOrder = ["dp", "offset8"], Length = 3 },
                new() { Syntax = "DBNZ Y,offset8", BinValue = "0000000011111110", BinMask = "0000000011111111", u32Value = 0xFEu, u32Mask = 0xFFu, s32Value = 254, s32Mask = 255, Fields = ["offset8", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["offset8"], Length = 2 },
            ] },
            new() { Instruction = "DEC", Name = "DEC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "DEC X", BinValue = "00011101", BinMask = "11111111", u32Value = 0x1Du, u32Mask = 0xFFu, s32Value = 29, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "DEC dp", BinValue = "0000000010001011", BinMask = "0000000011111111", u32Value = 0x8Bu, u32Mask = 0xFFu, s32Value = 139, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "DEC abs", BinValue = "000000000000000010001100", BinMask = "000000000000000011111111", u32Value = 0x8Cu, u32Mask = 0xFFu, s32Value = 140, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "DEC dp+X", BinValue = "0000000010011011", BinMask = "0000000011111111", u32Value = 0x9Bu, u32Mask = 0xFFu, s32Value = 155, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "DEC A", BinValue = "10011100", BinMask = "11111111", u32Value = 0x9Cu, u32Mask = 0xFFu, s32Value = 156, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "DEC Y", BinValue = "11011100", BinMask = "11111111", u32Value = 0xDCu, u32Mask = 0xFFu, s32Value = 220, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "DECW", Name = "DECW", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "DECW dp", BinValue = "0000000000011010", BinMask = "0000000011111111", u32Value = 0x1Au, u32Mask = 0xFFu, s32Value = 26, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
            ] },
            new() { Instruction = "DI", Name = "DI", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "DI", BinValue = "11000000", BinMask = "11111111", u32Value = 0xC0u, u32Mask = 0xFFu, s32Value = 192, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "DIV", Name = "DIV", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "DIV YA,X", BinValue = "10011110", BinMask = "11111111", u32Value = 0x9Eu, u32Mask = 0xFFu, s32Value = 158, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "EI", Name = "EI", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "EI", BinValue = "10100000", BinMask = "11111111", u32Value = 0xA0u, u32Mask = 0xFFu, s32Value = 160, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "EOR", Name = "EOR", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "EOR A,dp", BinValue = "0000000001000100", BinMask = "0000000011111111", u32Value = 0x44u, u32Mask = 0xFFu, s32Value = 68, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR A,abs", BinValue = "000000000000000001000101", BinMask = "000000000000000011111111", u32Value = 0x45u, u32Mask = 0xFFu, s32Value = 69, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "EOR A,(X)", BinValue = "01000110", BinMask = "11111111", u32Value = 0x46u, u32Mask = 0xFFu, s32Value = 70, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "EOR A,(dp+X)", BinValue = "0000000001000111", BinMask = "0000000011111111", u32Value = 0x47u, u32Mask = 0xFFu, s32Value = 71, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR A,#imm", BinValue = "0000000001001000", BinMask = "0000000011111111", u32Value = 0x48u, u32Mask = 0xFFu, s32Value = 72, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "EOR dst,src", BinValue = "000000000000000001001001", BinMask = "000000000000000011111111", u32Value = 0x49u, u32Mask = 0xFFu, s32Value = 73, s32Mask = 255, Fields = ["dst", "src", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "src"], Length = 3 },
                new() { Syntax = "EOR A,dp+X", BinValue = "0000000001010100", BinMask = "0000000011111111", u32Value = 0x54u, u32Mask = 0xFFu, s32Value = 84, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR A,abs+X", BinValue = "000000000000000001010101", BinMask = "000000000000000011111111", u32Value = 0x55u, u32Mask = 0xFFu, s32Value = 85, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "EOR A,abs+Y", BinValue = "000000000000000001010110", BinMask = "000000000000000011111111", u32Value = 0x56u, u32Mask = 0xFFu, s32Value = 86, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "EOR A,(dp)+Y", BinValue = "0000000001010111", BinMask = "0000000011111111", u32Value = 0x57u, u32Mask = 0xFFu, s32Value = 87, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "EOR dst,#imm", BinValue = "000000000000000001011000", BinMask = "000000000000000011111111", u32Value = 0x58u, u32Mask = 0xFFu, s32Value = 88, s32Mask = 255, Fields = ["dst", "imm", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "imm"], Length = 3 },
                new() { Syntax = "EOR (X),(Y)", BinValue = "01011001", BinMask = "11111111", u32Value = 0x59u, u32Mask = 0xFFu, s32Value = 89, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "EOR1", Name = "EOR1", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "EOR1 C,bitaddr.bit", BinValue = "000000000000000010001010", BinMask = "000000000000000011111111", u32Value = 0x8Au, u32Mask = 0xFFu, s32Value = 138, s32Mask = 255, Fields = ["bitaddr", "bit", "OP"], FieldSize = [13, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 21], RegMask = [8191, 7], RegOrder = ["bitaddr", "bit"], Length = 3 },
            ] },
            new() { Instruction = "INC", Name = "INC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "INC X", BinValue = "00111101", BinMask = "11111111", u32Value = 0x3Du, u32Mask = 0xFFu, s32Value = 61, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "INC dp", BinValue = "0000000010101011", BinMask = "0000000011111111", u32Value = 0xABu, u32Mask = 0xFFu, s32Value = 171, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "INC abs", BinValue = "000000000000000010101100", BinMask = "000000000000000011111111", u32Value = 0xACu, u32Mask = 0xFFu, s32Value = 172, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "INC dp+X", BinValue = "0000000010111011", BinMask = "0000000011111111", u32Value = 0xBBu, u32Mask = 0xFFu, s32Value = 187, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "INC A", BinValue = "10111100", BinMask = "11111111", u32Value = 0xBCu, u32Mask = 0xFFu, s32Value = 188, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "INC Y", BinValue = "11111100", BinMask = "11111111", u32Value = 0xFCu, u32Mask = 0xFFu, s32Value = 252, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "INCW", Name = "INCW", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "INCW dp", BinValue = "0000000000111010", BinMask = "0000000011111111", u32Value = 0x3Au, u32Mask = 0xFFu, s32Value = 58, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
            ] },
            new() { Instruction = "JMP", Name = "JMP", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "JMP (abs+X)", BinValue = "000000000000000000011111", BinMask = "000000000000000011111111", u32Value = 0x1Fu, u32Mask = 0xFFu, s32Value = 31, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "JMP abs", BinValue = "000000000000000001011111", BinMask = "000000000000000011111111", u32Value = 0x5Fu, u32Mask = 0xFFu, s32Value = 95, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
            ] },
            new() { Instruction = "LSR", Name = "LSR", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "LSR dp", BinValue = "0000000001001011", BinMask = "0000000011111111", u32Value = 0x4Bu, u32Mask = 0xFFu, s32Value = 75, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LSR abs", BinValue = "000000000000000001001100", BinMask = "000000000000000011111111", u32Value = 0x4Cu, u32Mask = 0xFFu, s32Value = 76, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "LSR dp+X", BinValue = "0000000001011011", BinMask = "0000000011111111", u32Value = 0x5Bu, u32Mask = 0xFFu, s32Value = 91, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "LSR A", BinValue = "01011100", BinMask = "11111111", u32Value = 0x5Cu, u32Mask = 0xFFu, s32Value = 92, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "MOV", Name = "MOV", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "MOV X,A", BinValue = "01011101", BinMask = "11111111", u32Value = 0x5Du, u32Mask = 0xFFu, s32Value = 93, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "MOV A,X", BinValue = "01111101", BinMask = "11111111", u32Value = 0x7Du, u32Mask = 0xFFu, s32Value = 125, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "MOV Y,#imm", BinValue = "0000000010001101", BinMask = "0000000011111111", u32Value = 0x8Du, u32Mask = 0xFFu, s32Value = 141, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "MOV dst,#imm", BinValue = "000000000000000010001111", BinMask = "000000000000000011111111", u32Value = 0x8Fu, u32Mask = 0xFFu, s32Value = 143, s32Mask = 255, Fields = ["dst", "imm", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "imm"], Length = 3 },
                new() { Syntax = "MOV X,SP", BinValue = "10011101", BinMask = "11111111", u32Value = 0x9Du, u32Mask = 0xFFu, s32Value = 157, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "MOV (X)+,A", BinValue = "10101111", BinMask = "11111111", u32Value = 0xAFu, u32Mask = 0xFFu, s32Value = 175, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "MOV SP,X", BinValue = "10111101", BinMask = "11111111", u32Value = 0xBDu, u32Mask = 0xFFu, s32Value = 189, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "MOV A,(X)+", BinValue = "10111111", BinMask = "11111111", u32Value = 0xBFu, u32Mask = 0xFFu, s32Value = 191, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "MOV dp,A", BinValue = "0000000011000100", BinMask = "0000000011111111", u32Value = 0xC4u, u32Mask = 0xFFu, s32Value = 196, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV abs,A", BinValue = "000000000000000011000101", BinMask = "000000000000000011111111", u32Value = 0xC5u, u32Mask = 0xFFu, s32Value = 197, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV (X),A", BinValue = "11000110", BinMask = "11111111", u32Value = 0xC6u, u32Mask = 0xFFu, s32Value = 198, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "MOV (dp+X),A", BinValue = "0000000011000111", BinMask = "0000000011111111", u32Value = 0xC7u, u32Mask = 0xFFu, s32Value = 199, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV abs,X", BinValue = "000000000000000011001001", BinMask = "000000000000000011111111", u32Value = 0xC9u, u32Mask = 0xFFu, s32Value = 201, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV dp,Y", BinValue = "0000000011001011", BinMask = "0000000011111111", u32Value = 0xCBu, u32Mask = 0xFFu, s32Value = 203, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV abs,Y", BinValue = "000000000000000011001100", BinMask = "000000000000000011111111", u32Value = 0xCCu, u32Mask = 0xFFu, s32Value = 204, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV X,#imm", BinValue = "0000000011001101", BinMask = "0000000011111111", u32Value = 0xCDu, u32Mask = 0xFFu, s32Value = 205, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "MOV dp+X,A", BinValue = "0000000011010100", BinMask = "0000000011111111", u32Value = 0xD4u, u32Mask = 0xFFu, s32Value = 212, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV abs+X,A", BinValue = "000000000000000011010101", BinMask = "000000000000000011111111", u32Value = 0xD5u, u32Mask = 0xFFu, s32Value = 213, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV abs+Y,A", BinValue = "000000000000000011010110", BinMask = "000000000000000011111111", u32Value = 0xD6u, u32Mask = 0xFFu, s32Value = 214, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV (dp)+Y,A", BinValue = "0000000011010111", BinMask = "0000000011111111", u32Value = 0xD7u, u32Mask = 0xFFu, s32Value = 215, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV dp,X", BinValue = "0000000011011000", BinMask = "0000000011111111", u32Value = 0xD8u, u32Mask = 0xFFu, s32Value = 216, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV dp+Y,X", BinValue = "0000000011011001", BinMask = "0000000011111111", u32Value = 0xD9u, u32Mask = 0xFFu, s32Value = 217, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV dp+X,Y", BinValue = "0000000011011011", BinMask = "0000000011111111", u32Value = 0xDBu, u32Mask = 0xFFu, s32Value = 219, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV A,Y", BinValue = "11011101", BinMask = "11111111", u32Value = 0xDDu, u32Mask = 0xFFu, s32Value = 221, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "MOV A,dp", BinValue = "0000000011100100", BinMask = "0000000011111111", u32Value = 0xE4u, u32Mask = 0xFFu, s32Value = 228, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV A,abs", BinValue = "000000000000000011100101", BinMask = "000000000000000011111111", u32Value = 0xE5u, u32Mask = 0xFFu, s32Value = 229, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV A,(X)", BinValue = "11100110", BinMask = "11111111", u32Value = 0xE6u, u32Mask = 0xFFu, s32Value = 230, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "MOV A,(dp+X)", BinValue = "0000000011100111", BinMask = "0000000011111111", u32Value = 0xE7u, u32Mask = 0xFFu, s32Value = 231, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV A,#imm", BinValue = "0000000011101000", BinMask = "0000000011111111", u32Value = 0xE8u, u32Mask = 0xFFu, s32Value = 232, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "MOV X,abs", BinValue = "000000000000000011101001", BinMask = "000000000000000011111111", u32Value = 0xE9u, u32Mask = 0xFFu, s32Value = 233, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV Y,dp", BinValue = "0000000011101011", BinMask = "0000000011111111", u32Value = 0xEBu, u32Mask = 0xFFu, s32Value = 235, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV Y,abs", BinValue = "000000000000000011101100", BinMask = "000000000000000011111111", u32Value = 0xECu, u32Mask = 0xFFu, s32Value = 236, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV A,dp+X", BinValue = "0000000011110100", BinMask = "0000000011111111", u32Value = 0xF4u, u32Mask = 0xFFu, s32Value = 244, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV A,abs+X", BinValue = "000000000000000011110101", BinMask = "000000000000000011111111", u32Value = 0xF5u, u32Mask = 0xFFu, s32Value = 245, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV A,abs+Y", BinValue = "000000000000000011110110", BinMask = "000000000000000011111111", u32Value = 0xF6u, u32Mask = 0xFFu, s32Value = 246, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "MOV A,(dp)+Y", BinValue = "0000000011110111", BinMask = "0000000011111111", u32Value = 0xF7u, u32Mask = 0xFFu, s32Value = 247, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV X,dp", BinValue = "0000000011111000", BinMask = "0000000011111111", u32Value = 0xF8u, u32Mask = 0xFFu, s32Value = 248, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV X,dp+Y", BinValue = "0000000011111001", BinMask = "0000000011111111", u32Value = 0xF9u, u32Mask = 0xFFu, s32Value = 249, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV dst,src", BinValue = "000000000000000011111010", BinMask = "000000000000000011111111", u32Value = 0xFAu, u32Mask = 0xFFu, s32Value = 250, s32Mask = 255, Fields = ["dst", "src", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "src"], Length = 3 },
                new() { Syntax = "MOV Y,dp+X", BinValue = "0000000011111011", BinMask = "0000000011111111", u32Value = 0xFBu, u32Mask = 0xFFu, s32Value = 251, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOV Y,A", BinValue = "11111101", BinMask = "11111111", u32Value = 0xFDu, u32Mask = 0xFFu, s32Value = 253, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "MOV1", Name = "MOV1", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "MOV1 C,bitaddr.bit", BinValue = "000000000000000010101010", BinMask = "000000000000000011111111", u32Value = 0xAAu, u32Mask = 0xFFu, s32Value = 170, s32Mask = 255, Fields = ["bitaddr", "bit", "OP"], FieldSize = [13, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 21], RegMask = [8191, 7], RegOrder = ["bitaddr", "bit"], Length = 3 },
                new() { Syntax = "MOV1 bitaddr.bit,C", BinValue = "000000000000000011001010", BinMask = "000000000000000011111111", u32Value = 0xCAu, u32Mask = 0xFFu, s32Value = 202, s32Mask = 255, Fields = ["bitaddr", "bit", "OP"], FieldSize = [13, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 21], RegMask = [8191, 7], RegOrder = ["bitaddr", "bit"], Length = 3 },
            ] },
            new() { Instruction = "MOVW", Name = "MOVW", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "MOVW YA,dp", BinValue = "0000000010111010", BinMask = "0000000011111111", u32Value = 0xBAu, u32Mask = 0xFFu, s32Value = 186, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "MOVW dp,YA", BinValue = "0000000011011010", BinMask = "0000000011111111", u32Value = 0xDAu, u32Mask = 0xFFu, s32Value = 218, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
            ] },
            new() { Instruction = "MUL", Name = "MUL", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "MUL YA", BinValue = "11001111", BinMask = "11111111", u32Value = 0xCFu, u32Mask = 0xFFu, s32Value = 207, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "NOP", Name = "NOP", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "NOP", BinValue = "00000000", BinMask = "11111111", u32Value = 0x00u, u32Mask = 0xFFu, s32Value = 0, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "NOT1", Name = "NOT1", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "NOT1 bitaddr.bit", BinValue = "000000000000000011101010", BinMask = "000000000000000011111111", u32Value = 0xEAu, u32Mask = 0xFFu, s32Value = 234, s32Mask = 255, Fields = ["bitaddr", "bit", "OP"], FieldSize = [13, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 21], RegMask = [8191, 7], RegOrder = ["bitaddr", "bit"], Length = 3 },
            ] },
            new() { Instruction = "NOTC", Name = "NOTC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "NOTC", BinValue = "11101101", BinMask = "11111111", u32Value = 0xEDu, u32Mask = 0xFFu, s32Value = 237, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "OR", Name = "OR", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "OR A,dp", BinValue = "0000000000000100", BinMask = "0000000011111111", u32Value = 0x04u, u32Mask = 0xFFu, s32Value = 4, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "OR A,abs", BinValue = "000000000000000000000101", BinMask = "000000000000000011111111", u32Value = 0x05u, u32Mask = 0xFFu, s32Value = 5, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "OR A,(X)", BinValue = "00000110", BinMask = "11111111", u32Value = 0x06u, u32Mask = 0xFFu, s32Value = 6, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "OR A,(dp+X)", BinValue = "0000000000000111", BinMask = "0000000011111111", u32Value = 0x07u, u32Mask = 0xFFu, s32Value = 7, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "OR A,#imm", BinValue = "0000000000001000", BinMask = "0000000011111111", u32Value = 0x08u, u32Mask = 0xFFu, s32Value = 8, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "OR dst,src", BinValue = "000000000000000000001001", BinMask = "000000000000000011111111", u32Value = 0x09u, u32Mask = 0xFFu, s32Value = 9, s32Mask = 255, Fields = ["dst", "src", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "src"], Length = 3 },
                new() { Syntax = "OR A,dp+X", BinValue = "0000000000010100", BinMask = "0000000011111111", u32Value = 0x14u, u32Mask = 0xFFu, s32Value = 20, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "OR A,abs+X", BinValue = "000000000000000000010101", BinMask = "000000000000000011111111", u32Value = 0x15u, u32Mask = 0xFFu, s32Value = 21, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "OR A,abs+Y", BinValue = "000000000000000000010110", BinMask = "000000000000000011111111", u32Value = 0x16u, u32Mask = 0xFFu, s32Value = 22, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "OR A,(dp)+Y", BinValue = "0000000000010111", BinMask = "0000000011111111", u32Value = 0x17u, u32Mask = 0xFFu, s32Value = 23, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "OR dst,#imm", BinValue = "000000000000000000011000", BinMask = "000000000000000011111111", u32Value = 0x18u, u32Mask = 0xFFu, s32Value = 24, s32Mask = 255, Fields = ["dst", "imm", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "imm"], Length = 3 },
                new() { Syntax = "OR (X),(Y)", BinValue = "00011001", BinMask = "11111111", u32Value = 0x19u, u32Mask = 0xFFu, s32Value = 25, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "OR1", Name = "OR1", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "OR1 C,bitaddr.bit", BinValue = "000000000000000000001010", BinMask = "000000000000000011111111", u32Value = 0x0Au, u32Mask = 0xFFu, s32Value = 10, s32Mask = 255, Fields = ["bitaddr", "bit", "OP"], FieldSize = [13, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 21], RegMask = [8191, 7], RegOrder = ["bitaddr", "bit"], Length = 3 },
                new() { Syntax = "OR1 C,/bitaddr.bit", BinValue = "000000000000000000101010", BinMask = "000000000000000011111111", u32Value = 0x2Au, u32Mask = 0xFFu, s32Value = 42, s32Mask = 255, Fields = ["bitaddr", "bit", "OP"], FieldSize = [13, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 21], RegMask = [8191, 7], RegOrder = ["bitaddr", "bit"], Length = 3 },
            ] },
            new() { Instruction = "PCALL", Name = "PCALL", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "PCALL #imm", BinValue = "0000000001001111", BinMask = "0000000011111111", u32Value = 0x4Fu, u32Mask = 0xFFu, s32Value = 79, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
            ] },
            new() { Instruction = "POP", Name = "POP", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "POP PSW", BinValue = "10001110", BinMask = "11111111", u32Value = 0x8Eu, u32Mask = 0xFFu, s32Value = 142, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "POP A", BinValue = "10101110", BinMask = "11111111", u32Value = 0xAEu, u32Mask = 0xFFu, s32Value = 174, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "POP X", BinValue = "11001110", BinMask = "11111111", u32Value = 0xCEu, u32Mask = 0xFFu, s32Value = 206, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "POP Y", BinValue = "11101110", BinMask = "11111111", u32Value = 0xEEu, u32Mask = 0xFFu, s32Value = 238, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "PUSH", Name = "PUSH", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "PUSH PSW", BinValue = "00001101", BinMask = "11111111", u32Value = 0x0Du, u32Mask = 0xFFu, s32Value = 13, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "PUSH A", BinValue = "00101101", BinMask = "11111111", u32Value = 0x2Du, u32Mask = 0xFFu, s32Value = 45, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "PUSH X", BinValue = "01001101", BinMask = "11111111", u32Value = 0x4Du, u32Mask = 0xFFu, s32Value = 77, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "PUSH Y", BinValue = "01101101", BinMask = "11111111", u32Value = 0x6Du, u32Mask = 0xFFu, s32Value = 109, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "RET", Name = "RET", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "RET", BinValue = "01101111", BinMask = "11111111", u32Value = 0x6Fu, u32Mask = 0xFFu, s32Value = 111, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "RETI", Name = "RETI", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "RETI", BinValue = "01111111", BinMask = "11111111", u32Value = 0x7Fu, u32Mask = 0xFFu, s32Value = 127, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "ROL", Name = "ROL", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "ROL dp", BinValue = "0000000000101011", BinMask = "0000000011111111", u32Value = 0x2Bu, u32Mask = 0xFFu, s32Value = 43, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ROL abs", BinValue = "000000000000000000101100", BinMask = "000000000000000011111111", u32Value = 0x2Cu, u32Mask = 0xFFu, s32Value = 44, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "ROL dp+X", BinValue = "0000000000111011", BinMask = "0000000011111111", u32Value = 0x3Bu, u32Mask = 0xFFu, s32Value = 59, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ROL A", BinValue = "00111100", BinMask = "11111111", u32Value = 0x3Cu, u32Mask = 0xFFu, s32Value = 60, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "ROR", Name = "ROR", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "ROR dp", BinValue = "0000000001101011", BinMask = "0000000011111111", u32Value = 0x6Bu, u32Mask = 0xFFu, s32Value = 107, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ROR abs", BinValue = "000000000000000001101100", BinMask = "000000000000000011111111", u32Value = 0x6Cu, u32Mask = 0xFFu, s32Value = 108, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "ROR dp+X", BinValue = "0000000001111011", BinMask = "0000000011111111", u32Value = 0x7Bu, u32Mask = 0xFFu, s32Value = 123, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "ROR A", BinValue = "01111100", BinMask = "11111111", u32Value = 0x7Cu, u32Mask = 0xFFu, s32Value = 124, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "SBC", Name = "SBC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "SBC A,dp", BinValue = "0000000010100100", BinMask = "0000000011111111", u32Value = 0xA4u, u32Mask = 0xFFu, s32Value = 164, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC A,abs", BinValue = "000000000000000010100101", BinMask = "000000000000000011111111", u32Value = 0xA5u, u32Mask = 0xFFu, s32Value = 165, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "SBC A,(X)", BinValue = "10100110", BinMask = "11111111", u32Value = 0xA6u, u32Mask = 0xFFu, s32Value = 166, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
                new() { Syntax = "SBC A,(dp+X)", BinValue = "0000000010100111", BinMask = "0000000011111111", u32Value = 0xA7u, u32Mask = 0xFFu, s32Value = 167, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC A,#imm", BinValue = "0000000010101000", BinMask = "0000000011111111", u32Value = 0xA8u, u32Mask = 0xFFu, s32Value = 168, s32Mask = 255, Fields = ["imm", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["imm"], Length = 2 },
                new() { Syntax = "SBC dst,src", BinValue = "000000000000000010101001", BinMask = "000000000000000011111111", u32Value = 0xA9u, u32Mask = 0xFFu, s32Value = 169, s32Mask = 255, Fields = ["dst", "src", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "src"], Length = 3 },
                new() { Syntax = "SBC A,dp+X", BinValue = "0000000010110100", BinMask = "0000000011111111", u32Value = 0xB4u, u32Mask = 0xFFu, s32Value = 180, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC A,abs+X", BinValue = "000000000000000010110101", BinMask = "000000000000000011111111", u32Value = 0xB5u, u32Mask = 0xFFu, s32Value = 181, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "SBC A,abs+Y", BinValue = "000000000000000010110110", BinMask = "000000000000000011111111", u32Value = 0xB6u, u32Mask = 0xFFu, s32Value = 182, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
                new() { Syntax = "SBC A,(dp)+Y", BinValue = "0000000010110111", BinMask = "0000000011111111", u32Value = 0xB7u, u32Mask = 0xFFu, s32Value = 183, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
                new() { Syntax = "SBC dst,#imm", BinValue = "000000000000000010111000", BinMask = "000000000000000011111111", u32Value = 0xB8u, u32Mask = 0xFFu, s32Value = 184, s32Mask = 255, Fields = ["dst", "imm", "OP"], FieldSize = [8, 8, 8], RegisterCount = 2, RegShiftAmount = [16, 8], RegMask = [255, 255], RegOrder = ["dst", "imm"], Length = 3 },
                new() { Syntax = "SBC (X),(Y)", BinValue = "10111001", BinMask = "11111111", u32Value = 0xB9u, u32Mask = 0xFFu, s32Value = 185, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "SET1", Name = "SET1", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "SET1 dp.BITSEL", BinValue = "0000000000000010", BinMask = "0000000000011111", u32Value = 0x02u, u32Mask = 0x1Fu, s32Value = 2, s32Mask = 31, Fields = ["dp", "BITSEL", "OP"], FieldSize = [8, 3, 8], RegisterCount = 2, RegShiftAmount = [8, 5], RegMask = [255, 7], RegOrder = ["dp", "BITSEL"], Length = 2 },
            ] },
            new() { Instruction = "SETC", Name = "SETC", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "SETC", BinValue = "10000000", BinMask = "11111111", u32Value = 0x80u, u32Mask = 0xFFu, s32Value = 128, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "SETP", Name = "SETP", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "SETP", BinValue = "01000000", BinMask = "11111111", u32Value = 0x40u, u32Mask = 0xFFu, s32Value = 64, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "SLEEP", Name = "SLEEP", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "SLEEP", BinValue = "11101111", BinMask = "11111111", u32Value = 0xEFu, u32Mask = 0xFFu, s32Value = 239, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "STOP", Name = "STOP", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "STOP", BinValue = "11111111", BinMask = "11111111", u32Value = 0xFFu, u32Mask = 0xFFu, s32Value = 255, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
            new() { Instruction = "SUBW", Name = "SUBW", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "SUBW YA,dp", BinValue = "0000000010011010", BinMask = "0000000011111111", u32Value = 0x9Au, u32Mask = 0xFFu, s32Value = 154, s32Mask = 255, Fields = ["dp", "OP"], FieldSize = [8, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [255], RegOrder = ["dp"], Length = 2 },
            ] },
            new() { Instruction = "TCALL", Name = "TCALL", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "TCALL BITSEL", BinValue = "00000001", BinMask = "00001111", u32Value = 0x01u, u32Mask = 0xFu, s32Value = 1, s32Mask = 15, Fields = ["BITSEL", "OP"], FieldSize = [4, 8], RegisterCount = 1, RegShiftAmount = [4], RegMask = [15], RegOrder = ["BITSEL"], Length = 1 },
            ] },
            new() { Instruction = "TCLR1", Name = "TCLR1", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "TCLR1 abs", BinValue = "000000000000000001001110", BinMask = "000000000000000011111111", u32Value = 0x4Eu, u32Mask = 0xFFu, s32Value = 78, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
            ] },
            new() { Instruction = "TSET1", Name = "TSET1", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "TSET1 abs", BinValue = "000000000000000000001110", BinMask = "000000000000000011111111", u32Value = 0x0Eu, u32Mask = 0xFFu, s32Value = 14, s32Mask = 255, Fields = ["abs", "OP"], FieldSize = [16, 8], RegisterCount = 1, RegShiftAmount = [8], RegMask = [65535], RegOrder = ["abs"], Length = 3 },
            ] },
            new() { Instruction = "XCN", Name = "XCN", Processor = "SPC700", Syntaxes =
            [
                new() { Syntax = "XCN A", BinValue = "10011111", BinMask = "11111111", u32Value = 0x9Fu, u32Mask = 0xFFu, s32Value = 159, s32Mask = 255, Fields = ["OP"], FieldSize = [8], RegisterCount = 0, RegShiftAmount = [], RegMask = [], RegOrder = [], Length = 1 },
            ] },
        ];
    }
}
