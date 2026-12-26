namespace Processors
{
    public static partial class SH4
    {
        public static readonly AssemblyStruct[] Instructions =
        [
            new()
            {
                Instruction = "ADD",
                Name = "ADD",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "ADD Rm,Rn",
                        BinValue = "0011000000001100",
                        BinMask = "1111000000001111",
                        u32Value = 0x300Cu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x300C,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "ADD #imm,Rn",
                        BinValue = "0111000000000000",
                        BinMask = "1111000000000000",
                        u32Value = 0x7000u,
                        u32Mask = 0xF000u,
                        s32Value = 0x7000,
                        s32Mask = 0xF000,
                        Fields = ["S1", "R"],
                        FieldSize = [8, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [0u, 8u, 0u, 0u],
                        RegMask = [0xffu, 0xfu, 0u, 0u],
                        RegOrder = ["imm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "ADDC",
                Name = "ADDC",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "ADDC Rm,Rn",
                        BinValue = "0011000000001110",
                        BinMask = "1111000000001111",
                        u32Value = 0x300Eu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x300E,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "ADDV",
                Name = "ADDV",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "ADDV Rm,Rn",
                        BinValue = "0011000000001111",
                        BinMask = "1111000000001111",
                        u32Value = 0x300Fu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x300F,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "AND",
                Name = "AND",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "AND Rm,Rn",
                        BinValue = "0010000000001001",
                        BinMask = "1111000000001111",
                        u32Value = 0x2009u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x2009,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "AND #imm,R0",
                        BinValue = "1100100100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC900u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC900,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "AND.B",
                Name = "AND.B",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "AND.B #imm,@(R0,GBR)",
                        BinValue = "1100110100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xCD00u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xCD00,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "BF",
                Name = "BF",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "BF disp",
                        BinValue = "1000101100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0x8B00u,
                        u32Mask = 0xFF00u,
                        s32Value = 0x8B00,
                        s32Mask = 0xFF00,
                        Fields = ["S2"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "BF/S",
                Name = "BF/S",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "BF/S disp",
                        BinValue = "1000111100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0x8F00u,
                        u32Mask = 0xFF00u,
                        s32Value = 0x8F00,
                        s32Mask = 0xFF00,
                        Fields = ["S2"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "BRA",
                Name = "BRA",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "BRA disp",
                        BinValue = "1010000000000000",
                        BinMask = "1111000000000000",
                        u32Value = 0xA000u,
                        u32Mask = 0xF000u,
                        s32Value = 0xA000,
                        s32Mask = 0xF000,
                        Fields = ["S2"],
                        FieldSize = [12],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xfffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "BRAF",
                Name = "BRAF",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "BRAF Rm",
                        BinValue = "0000000000100011",
                        BinMask = "1111000011111111",
                        u32Value = 0x0023u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0023,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "BSR",
                Name = "BSR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "BSR disp",
                        BinValue = "1011000000000000",
                        BinMask = "1111000000000000",
                        u32Value = 0xB000u,
                        u32Mask = 0xF000u,
                        s32Value = 0xB000,
                        s32Mask = 0xF000,
                        Fields = ["S2"],
                        FieldSize = [12],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xfffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "BSRF",
                Name = "BSRF",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "BSRF Rm",
                        BinValue = "0000000000000011",
                        BinMask = "1111000011111111",
                        u32Value = 0x0003u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0003,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "BT",
                Name = "BT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "BT disp",
                        BinValue = "1000100100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0x8900u,
                        u32Mask = 0xFF00u,
                        s32Value = 0x8900,
                        s32Mask = 0xFF00,
                        Fields = ["S2"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "BT/S",
                Name = "BT/S",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "BT/S disp",
                        BinValue = "1000110100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0x8D00u,
                        u32Mask = 0xFF00u,
                        s32Value = 0x8D00,
                        s32Mask = 0xFF00,
                        Fields = ["S2"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CLRMAC",
                Name = "CLRMAC",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CLRMAC",
                        BinValue = "0000000000101000",
                        BinMask = "1111111111111111",
                        u32Value = 0x0028u,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x0028,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CLRS",
                Name = "CLRS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CLRS",
                        BinValue = "0000000001001000",
                        BinMask = "1111111111111111",
                        u32Value = 0x0048u,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x0048,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CLRT",
                Name = "CLRT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CLRT",
                        BinValue = "0000000000001000",
                        BinMask = "1111111111111111",
                        u32Value = 0x0008u,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x0008,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CMP/EQ",
                Name = "CMP/EQ",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CMP/EQ Rm,Rn",
                        BinValue = "0011000000000000",
                        BinMask = "1111000000001111",
                        u32Value = 0x3000u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x3000,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "CMP/EQ #imm,R0",
                        BinValue = "1000100000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0x8800u,
                        u32Mask = 0xFF00u,
                        s32Value = 0x8800,
                        s32Mask = 0xFF00,
                        Fields = ["S1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CMP/GE",
                Name = "CMP/GE",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CMP/GE Rm,Rn",
                        BinValue = "0011000000000011",
                        BinMask = "1111000000001111",
                        u32Value = 0x3003u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x3003,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CMP/GT",
                Name = "CMP/GT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CMP/GT Rm,Rn",
                        BinValue = "0011000000000111",
                        BinMask = "1111000000001111",
                        u32Value = 0x3007u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x3007,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CMP/HI",
                Name = "CMP/HI",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CMP/HI Rm,Rn",
                        BinValue = "0011000000000110",
                        BinMask = "1111000000001111",
                        u32Value = 0x3006u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x3006,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CMP/HS",
                Name = "CMP/HS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CMP/HS Rm,Rn",
                        BinValue = "0011000000000010",
                        BinMask = "1111000000001111",
                        u32Value = 0x3002u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x3002,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CMP/PL",
                Name = "CMP/PL",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CMP/PL Rn",
                        BinValue = "0100000000010101",
                        BinMask = "1111000011111111",
                        u32Value = 0x4015u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4015,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CMP/PZ",
                Name = "CMP/PZ",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CMP/PZ Rn",
                        BinValue = "0100000000010001",
                        BinMask = "1111000011111111",
                        u32Value = 0x4011u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4011,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "CMP/STR",
                Name = "CMP/STR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "CMP/STR Rm,Rn",
                        BinValue = "0010000000001100",
                        BinMask = "1111000000001111",
                        u32Value = 0x200Cu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x200C,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "DIV0S",
                Name = "DIV0S",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "DIV0S Rm,Rn",
                        BinValue = "0010000000000111",
                        BinMask = "1111000000001111",
                        u32Value = 0x2007u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x2007,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "DIV0U",
                Name = "DIV0U",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "DIV0U",
                        BinValue = "0000000000011001",
                        BinMask = "1111111111111111",
                        u32Value = 0x0019u,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x0019,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "DIV1",
                Name = "DIV1",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "DIV1 Rm,Rn",
                        BinValue = "0011000000000100",
                        BinMask = "1111000000001111",
                        u32Value = 0x3004u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x3004,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "DMULS.L",
                Name = "DMULS.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "DMULS.L Rm,Rn",
                        BinValue = "0011000000001101",
                        BinMask = "1111000000001111",
                        u32Value = 0x300Du,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x300D,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "DMULU.L",
                Name = "DMULU.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "DMULU.L Rm,Rn",
                        BinValue = "0011000000000101",
                        BinMask = "1111000000001111",
                        u32Value = 0x3005u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x3005,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "DT",
                Name = "DT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "DT Rn",
                        BinValue = "0100000000010000",
                        BinMask = "1111000011111111",
                        u32Value = 0x4010u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4010,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "EXTS.B",
                Name = "EXTS.B",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "EXTS.B Rm,Rn",
                        BinValue = "0110000000001110",
                        BinMask = "1111000000001111",
                        u32Value = 0x600Eu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x600E,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "EXTS.W",
                Name = "EXTS.W",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "EXTS.W Rm,Rn",
                        BinValue = "0110000000001111",
                        BinMask = "1111000000001111",
                        u32Value = 0x600Fu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x600F,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "EXTU.B",
                Name = "EXTU.B",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "EXTU.B Rm,Rn",
                        BinValue = "0110000000001100",
                        BinMask = "1111000000001111",
                        u32Value = 0x600Cu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x600C,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "EXTU.W",
                Name = "EXTU.W",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "EXTU.W Rm,Rn",
                        BinValue = "0110000000001101",
                        BinMask = "1111000000001111",
                        u32Value = 0x600Du,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x600D,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FABS",
                Name = "FABS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FABS FRn",
                        BinValue = "1111000001011101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF05Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF05D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FADD",
                Name = "FADD",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FADD FRm,FRn",
                        BinValue = "1111000000000000",
                        BinMask = "1111000000001111",
                        u32Value = 0xF000u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF000,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FCMP/EQ",
                Name = "FCMP/EQ",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FCMP/EQ FRm,FRn",
                        BinValue = "1111000000000100",
                        BinMask = "1111000000001111",
                        u32Value = 0xF004u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF004,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FCMP/GT",
                Name = "FCMP/GT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FCMP/GT FRm,FRn",
                        BinValue = "1111000000000101",
                        BinMask = "1111000000001111",
                        u32Value = 0xF005u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF005,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FCNVDS",
                Name = "FCNVDS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FCNVDS DRn,FPUL",
                        BinValue = "1111000010111101",
                        BinMask = "1111000111111111",
                        u32Value = 0xF0BDu,
                        u32Mask = 0xF1FFu,
                        s32Value = 0xF0BD,
                        s32Mask = 0xF1FF,
                        Fields = ["DR"],
                        FieldSize = [3],
                        RegisterCount = 1,
                        RegShiftAmount = [9u, 0u, 0u, 0u],
                        RegMask = [0x7u, 0u, 0u, 0u],
                        RegOrder = ["DRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FCNVSD",
                Name = "FCNVSD",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FCNVSD FPUL,DRn",
                        BinValue = "1111000010101101",
                        BinMask = "1111000111111111",
                        u32Value = 0xF0ADu,
                        u32Mask = 0xF1FFu,
                        s32Value = 0xF0AD,
                        s32Mask = 0xF1FF,
                        Fields = ["DR"],
                        FieldSize = [3],
                        RegisterCount = 1,
                        RegShiftAmount = [9u, 0u, 0u, 0u],
                        RegMask = [0x7u, 0u, 0u, 0u],
                        RegOrder = ["DRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FDIV",
                Name = "FDIV",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FDIV FRm,FRn",
                        BinValue = "1111000000000011",
                        BinMask = "1111000000001111",
                        u32Value = 0xF003u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF003,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FIPR",
                Name = "FIPR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FIPR FVm,FVn",
                        BinValue = "1111000011101101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF0EDu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF0ED,
                        s32Mask = 0xF0FF,
                        Fields = ["FV", "FV"],
                        FieldSize = [2, 2],
                        RegisterCount = 2,
                        RegShiftAmount = [8u, 10u, 0u, 0u],
                        RegMask = [0x3u, 0x3u, 0u, 0u],
                        RegOrder = ["FVm", "FVn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FLDI0",
                Name = "FLDI0",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FLDI0 FRn",
                        BinValue = "1111000010001101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF08Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF08D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FLDI1",
                Name = "FLDI1",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FLDI1 FRn",
                        BinValue = "1111000010011101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF09Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF09D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FLDS",
                Name = "FLDS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FLDS FRn,FPUL",
                        BinValue = "1111000000011101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF01Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF01D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FLOAT",
                Name = "FLOAT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FLOAT FPUL,FRn",
                        BinValue = "1111000000101101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF02Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF02D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FMAC",
                Name = "FMAC",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FMAC FR0,FRm,FRn",
                        BinValue = "1111000000001110",
                        BinMask = "1111000000001111",
                        u32Value = 0xF00Eu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF00E,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FMOV",
                Name = "FMOV",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FMOV FRm,FRn",
                        BinValue = "1111000000001100",
                        BinMask = "1111000000001111",
                        u32Value = 0xF00Cu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF00C,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FMOV.S",
                Name = "FMOV.S",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FMOV.S @(R0,Rm),FRn",
                        BinValue = "1111000000000110",
                        BinMask = "1111000000001111",
                        u32Value = 0xF006u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF006,
                        s32Mask = 0xF00F,
                        Fields = ["R", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "FMOV.S FRm,@(R0,Rn)",
                        BinValue = "1111000000000111",
                        BinMask = "1111000000001111",
                        u32Value = 0xF007u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF007,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "FMOV.S @Rm,FRn",
                        BinValue = "1111000000001000",
                        BinMask = "1111000000001111",
                        u32Value = 0xF008u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF008,
                        s32Mask = 0xF00F,
                        Fields = ["R", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "FMOV.S @Rm+,FRn",
                        BinValue = "1111000000001001",
                        BinMask = "1111000000001111",
                        u32Value = 0xF009u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF009,
                        s32Mask = 0xF00F,
                        Fields = ["R", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "FMOV.S FRm,@Rn",
                        BinValue = "1111000000001010",
                        BinMask = "1111000000001111",
                        u32Value = 0xF00Au,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF00A,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "FMOV.S FRm,@-Rn",
                        BinValue = "1111000000001011",
                        BinMask = "1111000000001111",
                        u32Value = 0xF00Bu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF00B,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FMUL",
                Name = "FMUL",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FMUL FRm,FRn",
                        BinValue = "1111000000000010",
                        BinMask = "1111000000001111",
                        u32Value = 0xF002u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF002,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FNEG",
                Name = "FNEG",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FNEG FRn",
                        BinValue = "1111000001001101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF04Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF04D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FRCHG",
                Name = "FRCHG",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FRCHG",
                        BinValue = "1111101111111101",
                        BinMask = "1111111111111111",
                        u32Value = 0xFBFDu,
                        u32Mask = 0xFFFFu,
                        s32Value = 0xFBFD,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FSCA",
                Name = "FSCA",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FSCA FPUL,DRn",
                        BinValue = "1111000011111101",
                        BinMask = "1111000111111111",
                        u32Value = 0xF0FDu,
                        u32Mask = 0xF1FFu,
                        s32Value = 0xF0FD,
                        s32Mask = 0xF1FF,
                        Fields = ["DR"],
                        FieldSize = [3],
                        RegisterCount = 1,
                        RegShiftAmount = [9u, 0u, 0u, 0u],
                        RegMask = [0x7u, 0u, 0u, 0u],
                        RegOrder = ["DRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FSCHG",
                Name = "FSCHG",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FSCHG",
                        BinValue = "1111001111111101",
                        BinMask = "1111111111111111",
                        u32Value = 0xF3FDu,
                        u32Mask = 0xFFFFu,
                        s32Value = 0xF3FD,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FSQRT",
                Name = "FSQRT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FSQRT FRn",
                        BinValue = "1111000001101101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF06Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF06D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FSRRA",
                Name = "FSRRA",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FSRRA FRn",
                        BinValue = "1111000001111101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF07Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF07D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FSTS",
                Name = "FSTS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FSTS FPUL,FRn",
                        BinValue = "1111000000001101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF00Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF00D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FSUB",
                Name = "FSUB",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FSUB FRm,FRn",
                        BinValue = "1111000000000001",
                        BinMask = "1111000000001111",
                        u32Value = 0xF001u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0xF001,
                        s32Mask = 0xF00F,
                        Fields = ["FR", "FR"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["FRm", "FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FTRC",
                Name = "FTRC",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FTRC FRn,FPUL",
                        BinValue = "1111000000111101",
                        BinMask = "1111000011111111",
                        u32Value = 0xF03Du,
                        u32Mask = 0xF0FFu,
                        s32Value = 0xF03D,
                        s32Mask = 0xF0FF,
                        Fields = ["FR"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["FRn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "FTRV",
                Name = "FTRV",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "FTRV XMTRX,FVn",
                        BinValue = "1111000111111101",
                        BinMask = "1111001111111111",
                        u32Value = 0xF1FDu,
                        u32Mask = 0xF3FFu,
                        s32Value = 0xF1FD,
                        s32Mask = 0xF3FF,
                        Fields = ["FV"],
                        FieldSize = [2],
                        RegisterCount = 1,
                        RegShiftAmount = [10u, 0u, 0u, 0u],
                        RegMask = [0x3u, 0u, 0u, 0u],
                        RegOrder = ["FVn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "JMP",
                Name = "JMP",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "JMP @Rm",
                        BinValue = "0100000000101011",
                        BinMask = "1111000011111111",
                        u32Value = 0x402Bu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x402B,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "JSR",
                Name = "JSR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "JSR @Rm",
                        BinValue = "0100000000001011",
                        BinMask = "1111000011111111",
                        u32Value = 0x400Bu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x400B,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "LDC",
                Name = "LDC",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "LDC Rm,SR",
                        BinValue = "0100000000001110",
                        BinMask = "1111000011111111",
                        u32Value = 0x400Eu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x400E,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC Rm,GBR",
                        BinValue = "0100000000011110",
                        BinMask = "1111000011111111",
                        u32Value = 0x401Eu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x401E,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC Rm,VBR",
                        BinValue = "0100000000101110",
                        BinMask = "1111000011111111",
                        u32Value = 0x402Eu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x402E,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC Rm,SSR",
                        BinValue = "0100000000111110",
                        BinMask = "1111000011111111",
                        u32Value = 0x403Eu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x403E,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC Rm,SPC",
                        BinValue = "0100000001001110",
                        BinMask = "1111000011111111",
                        u32Value = 0x404Eu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x404E,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC Rm,DBR",
                        BinValue = "0100000011111010",
                        BinMask = "1111000011111111",
                        u32Value = 0x40FAu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x40FA,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC Rm,Rb",
                        BinValue = "0100000010001110",
                        BinMask = "1111000010001111",
                        u32Value = 0x408Eu,
                        u32Mask = 0xF08Fu,
                        s32Value = 0x408E,
                        s32Mask = 0xF08F,
                        Fields = ["R", "BANK"],
                        FieldSize = [4, 3],
                        RegisterCount = 2,
                        RegShiftAmount = [8u, 4u, 0u, 0u],
                        RegMask = [0xfu, 0x7u, 0u, 0u],
                        RegOrder = ["Rm", "Rb"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "LDC.L",
                Name = "LDC.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "LDC.L @Rm+,SR",
                        BinValue = "0100000000000111",
                        BinMask = "1111000011111111",
                        u32Value = 0x4007u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4007,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC.L @Rm+,GBR",
                        BinValue = "0100000000010111",
                        BinMask = "1111000011111111",
                        u32Value = 0x4017u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4017,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC.L @Rm+,VBR",
                        BinValue = "0100000000100111",
                        BinMask = "1111000011111111",
                        u32Value = 0x4027u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4027,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC.L @Rm+,SSR",
                        BinValue = "0100000000110111",
                        BinMask = "1111000011111111",
                        u32Value = 0x4037u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4037,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC.L @Rm+,SPC",
                        BinValue = "0100000001000111",
                        BinMask = "1111000011111111",
                        u32Value = 0x4047u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4047,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC.L @Rm+,DBR",
                        BinValue = "0100000011110110",
                        BinMask = "1111000011111111",
                        u32Value = 0x40F6u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x40F6,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDC.L @Rm+,Rb",
                        BinValue = "0100000010000111",
                        BinMask = "1111000010001111",
                        u32Value = 0x4087u,
                        u32Mask = 0xF08Fu,
                        s32Value = 0x4087,
                        s32Mask = 0xF08F,
                        Fields = ["R", "BANK"],
                        FieldSize = [4, 3],
                        RegisterCount = 2,
                        RegShiftAmount = [8u, 4u, 0u, 0u],
                        RegMask = [0xfu, 0x7u, 0u, 0u],
                        RegOrder = ["Rm", "Rb"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "LDS",
                Name = "LDS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "LDS Rm,MACH",
                        BinValue = "0100000000001010",
                        BinMask = "1111000011111111",
                        u32Value = 0x400Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x400A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDS Rm,MACL",
                        BinValue = "0100000000011010",
                        BinMask = "1111000011111111",
                        u32Value = 0x401Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x401A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDS Rm,PR",
                        BinValue = "0100000000101010",
                        BinMask = "1111000011111111",
                        u32Value = 0x402Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x402A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDS Rm,FPUL",
                        BinValue = "0100000001011010",
                        BinMask = "1111000011111111",
                        u32Value = 0x405Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x405A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDS Rm,FPSCR",
                        BinValue = "0100000001101010",
                        BinMask = "1111000011111111",
                        u32Value = 0x406Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x406A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "LDS.L",
                Name = "LDS.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "LDS.L @Rm+,MACH",
                        BinValue = "0100000000000110",
                        BinMask = "1111000011111111",
                        u32Value = 0x4006u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4006,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDS.L @Rm+,MACL",
                        BinValue = "0100000000010110",
                        BinMask = "1111000011111111",
                        u32Value = 0x4016u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4016,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDS.L @Rm+,PR",
                        BinValue = "0100000000100110",
                        BinMask = "1111000011111111",
                        u32Value = 0x4026u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4026,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDS.L @Rm+,FPUL",
                        BinValue = "0100000001010110",
                        BinMask = "1111000011111111",
                        u32Value = 0x4056u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4056,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "LDS.L @Rm+,FPSCR",
                        BinValue = "0100000001100110",
                        BinMask = "1111000011111111",
                        u32Value = 0x4066u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4066,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "LDTLB",
                Name = "LDTLB",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "LDTLB",
                        BinValue = "0000000000111000",
                        BinMask = "1111111111111111",
                        u32Value = 0x0038u,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x0038,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MAC.L",
                Name = "MAC.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MAC.L @Rm+,@Rn+",
                        BinValue = "0000000000001111",
                        BinMask = "1111000000001111",
                        u32Value = 0x000Fu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x000F,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MAC.W",
                Name = "MAC.W",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MAC.W @Rm+,@Rn+",
                        BinValue = "0100000000001111",
                        BinMask = "1111000000001111",
                        u32Value = 0x400Fu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x400F,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MOV",
                Name = "MOV",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MOV Rm,Rn",
                        BinValue = "0110000000000011",
                        BinMask = "1111000000001111",
                        u32Value = 0x6003u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6003,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV #imm,Rn",
                        BinValue = "1110000000000000",
                        BinMask = "1111000000000000",
                        u32Value = 0xE000u,
                        u32Mask = 0xF000u,
                        s32Value = 0xE000,
                        s32Mask = 0xF000,
                        Fields = ["S1", "R"],
                        FieldSize = [8, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [0u, 8u, 0u, 0u],
                        RegMask = [0xffu, 0xfu, 0u, 0u],
                        RegOrder = ["imm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MOV.B",
                Name = "MOV.B",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MOV.B Rm,@(R0,Rn)",
                        BinValue = "0000000000000100",
                        BinMask = "1111000000001111",
                        u32Value = 0x0004u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x0004,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.B @(R0,Rm),Rn",
                        BinValue = "0000000000001100",
                        BinMask = "1111000000001111",
                        u32Value = 0x000Cu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x000C,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.B Rm,@Rn",
                        BinValue = "0010000000000000",
                        BinMask = "1111000000001111",
                        u32Value = 0x2000u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x2000,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.B Rm,@-Rn",
                        BinValue = "0010000000000100",
                        BinMask = "1111000000001111",
                        u32Value = 0x2004u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x2004,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.B @Rm,Rn",
                        BinValue = "0110000000000000",
                        BinMask = "1111000000001111",
                        u32Value = 0x6000u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6000,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.B @Rm+,Rn",
                        BinValue = "0110000000000100",
                        BinMask = "1111000000001111",
                        u32Value = 0x6004u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6004,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.B R0,@(disp,Rn)",
                        BinValue = "1000000000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0x8000u,
                        u32Mask = 0xFF00u,
                        s32Value = 0x8000,
                        s32Mask = 0xFF00,
                        Fields = ["U1", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [0u, 4u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["disp", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.B @(disp,Rm),R0",
                        BinValue = "1000010000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0x8400u,
                        u32Mask = 0xFF00u,
                        s32Value = 0x8400,
                        s32Mask = 0xFF00,
                        Fields = ["U1", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [0u, 4u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["disp", "Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.B R0,@(disp,GBR)",
                        BinValue = "1100000000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC000u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC000,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.B @(disp,GBR),R0",
                        BinValue = "1100010000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC400u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC400,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MOV.L",
                Name = "MOV.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MOV.L Rm,@(R0,Rn)",
                        BinValue = "0000000000000110",
                        BinMask = "1111000000001111",
                        u32Value = 0x0006u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x0006,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L @(R0,Rm),Rn",
                        BinValue = "0000000000001110",
                        BinMask = "1111000000001111",
                        u32Value = 0x000Eu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x000E,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L Rm,@Rn",
                        BinValue = "0010000000000010",
                        BinMask = "1111000000001111",
                        u32Value = 0x2002u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x2002,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L Rm,@-Rn",
                        BinValue = "0010000000000110",
                        BinMask = "1111000000001111",
                        u32Value = 0x2006u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x2006,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L @Rm,Rn",
                        BinValue = "0110000000000010",
                        BinMask = "1111000000001111",
                        u32Value = 0x6002u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6002,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L @Rm+,Rn",
                        BinValue = "0110000000000110",
                        BinMask = "1111000000001111",
                        u32Value = 0x6006u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6006,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L Rm,@(disp,Rn)",
                        BinValue = "0001000000000000",
                        BinMask = "1111000000000000",
                        u32Value = 0x1000u,
                        u32Mask = 0xF000u,
                        s32Value = 0x1000,
                        s32Mask = 0xF000,
                        Fields = ["R", "U4", "R"],
                        FieldSize = [4, 4, 4],
                        RegisterCount = 3,
                        RegShiftAmount = [4u, 0u, 8u, 0u],
                        RegMask = [0xfu, 0xfu, 0xfu, 0u],
                        RegOrder = ["Rm", "disp", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L @(disp,Rm),Rn",
                        BinValue = "0101000000000000",
                        BinMask = "1111000000000000",
                        u32Value = 0x5000u,
                        u32Mask = 0xF000u,
                        s32Value = 0x5000,
                        s32Mask = 0xF000,
                        Fields = ["U4", "R", "R"],
                        FieldSize = [4, 4, 4],
                        RegisterCount = 3,
                        RegShiftAmount = [0u, 4u, 8u, 0u],
                        RegMask = [0xfu, 0xfu, 0xfu, 0u],
                        RegOrder = ["disp", "Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L @(disp,PC),Rn",
                        BinValue = "1101000000000000",
                        BinMask = "1111000000000000",
                        u32Value = 0xD000u,
                        u32Mask = 0xF000u,
                        s32Value = 0xD000,
                        s32Mask = 0xF000,
                        Fields = ["U4", "R"],
                        FieldSize = [8, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [0u, 8u, 0u, 0u],
                        RegMask = [0xffu, 0xfu, 0u, 0u],
                        RegOrder = ["disp", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L R0,@(disp,GBR)",
                        BinValue = "1100001000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC200u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC200,
                        s32Mask = 0xFF00,
                        Fields = ["U4"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.L @(disp,GBR),R0",
                        BinValue = "1100011000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC600u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC600,
                        s32Mask = 0xFF00,
                        Fields = ["U4"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MOV.W",
                Name = "MOV.W",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MOV.W Rm,@(R0,Rn)",
                        BinValue = "0000000000000101",
                        BinMask = "1111000000001111",
                        u32Value = 0x0005u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x0005,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W @(R0,Rm),Rn",
                        BinValue = "0000000000001101",
                        BinMask = "1111000000001111",
                        u32Value = 0x000Du,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x000D,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W Rm,@Rn",
                        BinValue = "0010000000000001",
                        BinMask = "1111000000001111",
                        u32Value = 0x2001u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x2001,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W Rm,@-Rn",
                        BinValue = "0010000000000101",
                        BinMask = "1111000000001111",
                        u32Value = 0x2005u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x2005,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W @Rm,Rn",
                        BinValue = "0110000000000001",
                        BinMask = "1111000000001111",
                        u32Value = 0x6001u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6001,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W @Rm+,Rn",
                        BinValue = "0110000000000101",
                        BinMask = "1111000000001111",
                        u32Value = 0x6005u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6005,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W R0,@(disp,Rn)",
                        BinValue = "1000000100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0x8100u,
                        u32Mask = 0xFF00u,
                        s32Value = 0x8100,
                        s32Mask = 0xFF00,
                        Fields = ["U2", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [0u, 4u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["disp", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W @(disp,Rm),R0",
                        BinValue = "1000010100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0x8500u,
                        u32Mask = 0xFF00u,
                        s32Value = 0x8500,
                        s32Mask = 0xFF00,
                        Fields = ["U2", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [0u, 4u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["disp", "Rm"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W @(disp,PC),Rn",
                        BinValue = "1001000000000000",
                        BinMask = "1111000000000000",
                        u32Value = 0x9000u,
                        u32Mask = 0xF000u,
                        s32Value = 0x9000,
                        s32Mask = 0xF000,
                        Fields = ["U2", "R"],
                        FieldSize = [8, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [0u, 8u, 0u, 0u],
                        RegMask = [0xffu, 0xfu, 0u, 0u],
                        RegOrder = ["disp", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W R0,@(disp,GBR)",
                        BinValue = "1100000100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC100u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC100,
                        s32Mask = 0xFF00,
                        Fields = ["U2"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "MOV.W @(disp,GBR),R0",
                        BinValue = "1100010100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC500u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC500,
                        s32Mask = 0xFF00,
                        Fields = ["U2"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MOVA",
                Name = "MOVA",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MOVA @(disp,PC),R0",
                        BinValue = "1100011100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC700u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC700,
                        s32Mask = 0xFF00,
                        Fields = ["U4"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["disp"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MOVCA.L",
                Name = "MOVCA.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MOVCA.L R0,@Rn",
                        BinValue = "0000000011000011",
                        BinMask = "1111000011111111",
                        u32Value = 0x00C3u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x00C3,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MOVT",
                Name = "MOVT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MOVT Rn",
                        BinValue = "0000000000101001",
                        BinMask = "1111000011111111",
                        u32Value = 0x0029u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0029,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MUL.L",
                Name = "MUL.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MUL.L Rm,Rn",
                        BinValue = "0000000000000111",
                        BinMask = "1111000000001111",
                        u32Value = 0x0007u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x0007,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MULS.W",
                Name = "MULS.W",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MULS.W Rm,Rn",
                        BinValue = "0010000000001111",
                        BinMask = "1111000000001111",
                        u32Value = 0x200Fu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x200F,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "MULU.W",
                Name = "MULU.W",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "MULU.W Rm,Rn",
                        BinValue = "0010000000001110",
                        BinMask = "1111000000001111",
                        u32Value = 0x200Eu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x200E,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "NEG",
                Name = "NEG",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "NEG Rm,Rn",
                        BinValue = "0110000000001011",
                        BinMask = "1111000000001111",
                        u32Value = 0x600Bu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x600B,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "NEGC",
                Name = "NEGC",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "NEGC Rm,Rn",
                        BinValue = "0110000000001010",
                        BinMask = "1111000000001111",
                        u32Value = 0x600Au,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x600A,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "NOP",
                Name = "NOP",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "NOP",
                        BinValue = "0000000000001001",
                        BinMask = "1111111111111111",
                        u32Value = 0x0009u,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x0009,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "NOT",
                Name = "NOT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "NOT Rm,Rn",
                        BinValue = "0110000000000111",
                        BinMask = "1111000000001111",
                        u32Value = 0x6007u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6007,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "OCBI",
                Name = "OCBI",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "OCBI @Rn",
                        BinValue = "0000000010010011",
                        BinMask = "1111000011111111",
                        u32Value = 0x0093u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0093,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "OCBP",
                Name = "OCBP",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "OCBP @Rn",
                        BinValue = "0000000010100011",
                        BinMask = "1111000011111111",
                        u32Value = 0x00A3u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x00A3,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "OCBWB",
                Name = "OCBWB",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "OCBWB @Rn",
                        BinValue = "0000000010110011",
                        BinMask = "1111000011111111",
                        u32Value = 0x00B3u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x00B3,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "OR",
                Name = "OR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "OR Rm,Rn",
                        BinValue = "0010000000001011",
                        BinMask = "1111000000001111",
                        u32Value = 0x200Bu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x200B,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "OR #imm,R0",
                        BinValue = "1100101100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xCB00u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xCB00,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "OR.B",
                Name = "OR.B",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "OR.B #imm,@(R0,GBR)",
                        BinValue = "1100111100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xCF00u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xCF00,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "PREF",
                Name = "PREF",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "PREF @Rn",
                        BinValue = "0000000010000011",
                        BinMask = "1111000011111111",
                        u32Value = 0x0083u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0083,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "ROTCL",
                Name = "ROTCL",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "ROTCL Rn",
                        BinValue = "0100000000100100",
                        BinMask = "1111000011111111",
                        u32Value = 0x4024u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4024,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "ROTCR",
                Name = "ROTCR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "ROTCR Rn",
                        BinValue = "0100000000100101",
                        BinMask = "1111000011111111",
                        u32Value = 0x4025u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4025,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "ROTL",
                Name = "ROTL",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "ROTL Rn",
                        BinValue = "0100000000000100",
                        BinMask = "1111000011111111",
                        u32Value = 0x4004u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4004,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "ROTR",
                Name = "ROTR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "ROTR Rn",
                        BinValue = "0100000000000101",
                        BinMask = "1111000011111111",
                        u32Value = 0x4005u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4005,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "RTE",
                Name = "RTE",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "RTE",
                        BinValue = "0000000000101011",
                        BinMask = "1111111111111111",
                        u32Value = 0x002Bu,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x002B,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "RTS",
                Name = "RTS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "RTS",
                        BinValue = "0000000000001011",
                        BinMask = "1111111111111111",
                        u32Value = 0x000Bu,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x000B,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SETS",
                Name = "SETS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SETS",
                        BinValue = "0000000001011000",
                        BinMask = "1111111111111111",
                        u32Value = 0x0058u,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x0058,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SETT",
                Name = "SETT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SETT",
                        BinValue = "0000000000011000",
                        BinMask = "1111111111111111",
                        u32Value = 0x0018u,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x0018,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHAD",
                Name = "SHAD",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHAD Rm,Rn",
                        BinValue = "0100000000001100",
                        BinMask = "1111000000001111",
                        u32Value = 0x400Cu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x400C,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHAL",
                Name = "SHAL",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHAL Rn",
                        BinValue = "0100000000100000",
                        BinMask = "1111000011111111",
                        u32Value = 0x4020u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4020,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHAR",
                Name = "SHAR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHAR Rn",
                        BinValue = "0100000000100001",
                        BinMask = "1111000011111111",
                        u32Value = 0x4021u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4021,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHLD",
                Name = "SHLD",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHLD Rm,Rn",
                        BinValue = "0100000000001101",
                        BinMask = "1111000000001111",
                        u32Value = 0x400Du,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x400D,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHLL",
                Name = "SHLL",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHLL Rn",
                        BinValue = "0100000000000000",
                        BinMask = "1111000011111111",
                        u32Value = 0x4000u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4000,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHLL16",
                Name = "SHLL16",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHLL16 Rn",
                        BinValue = "0100000000101000",
                        BinMask = "1111000011111111",
                        u32Value = 0x4028u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4028,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHLL2",
                Name = "SHLL2",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHLL2 Rn",
                        BinValue = "0100000000001000",
                        BinMask = "1111000011111111",
                        u32Value = 0x4008u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4008,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHLL8",
                Name = "SHLL8",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHLL8 Rn",
                        BinValue = "0100000000011000",
                        BinMask = "1111000011111111",
                        u32Value = 0x4018u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4018,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHLR",
                Name = "SHLR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHLR Rn",
                        BinValue = "0100000000000001",
                        BinMask = "1111000011111111",
                        u32Value = 0x4001u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4001,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHLR16",
                Name = "SHLR16",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHLR16 Rn",
                        BinValue = "0100000000101001",
                        BinMask = "1111000011111111",
                        u32Value = 0x4029u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4029,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHLR2",
                Name = "SHLR2",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHLR2 Rn",
                        BinValue = "0100000000001001",
                        BinMask = "1111000011111111",
                        u32Value = 0x4009u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4009,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SHLR8",
                Name = "SHLR8",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SHLR8 Rn",
                        BinValue = "0100000000011001",
                        BinMask = "1111000011111111",
                        u32Value = 0x4019u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4019,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SLEEP",
                Name = "SLEEP",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SLEEP",
                        BinValue = "0000000000011011",
                        BinMask = "1111111111111111",
                        u32Value = 0x001Bu,
                        u32Mask = 0xFFFFu,
                        s32Value = 0x001B,
                        s32Mask = 0xFFFF,
                        Fields = [],
                        FieldSize = [],
                        RegisterCount = 0,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0u, 0u, 0u, 0u],
                        RegOrder = [],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "STC",
                Name = "STC",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "STC SR,Rn",
                        BinValue = "0000000000000010",
                        BinMask = "1111000011111111",
                        u32Value = 0x0002u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0002,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC GBR,Rn",
                        BinValue = "0000000000010010",
                        BinMask = "1111000011111111",
                        u32Value = 0x0012u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0012,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC VBR,Rn",
                        BinValue = "0000000000100010",
                        BinMask = "1111000011111111",
                        u32Value = 0x0022u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0022,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC SSR,Rn",
                        BinValue = "0000000000110010",
                        BinMask = "1111000011111111",
                        u32Value = 0x0032u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0032,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC SPC,Rn",
                        BinValue = "0000000001000010",
                        BinMask = "1111000011111111",
                        u32Value = 0x0042u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x0042,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC SGR,Rn",
                        BinValue = "0000000000111010",
                        BinMask = "1111000011111111",
                        u32Value = 0x003Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x003A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC DBR,Rn",
                        BinValue = "0000000011111010",
                        BinMask = "1111000011111111",
                        u32Value = 0x00FAu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x00FA,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC Rb,Rn",
                        BinValue = "0000000010000010",
                        BinMask = "1111000010001111",
                        u32Value = 0x0082u,
                        u32Mask = 0xF08Fu,
                        s32Value = 0x0082,
                        s32Mask = 0xF08F,
                        Fields = ["BANK", "R"],
                        FieldSize = [3, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0x7u, 0xfu, 0u, 0u],
                        RegOrder = ["Rb", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "STC.L",
                Name = "STC.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "STC.L SR,@-Rn",
                        BinValue = "0100000000000011",
                        BinMask = "1111000011111111",
                        u32Value = 0x4003u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4003,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC.L GBR,@-Rn",
                        BinValue = "0100000000010011",
                        BinMask = "1111000011111111",
                        u32Value = 0x4013u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4013,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC.L VBR,@-Rn",
                        BinValue = "0100000000100011",
                        BinMask = "1111000011111111",
                        u32Value = 0x4023u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4023,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC.L SSR,@-Rn",
                        BinValue = "0100000000110011",
                        BinMask = "1111000011111111",
                        u32Value = 0x4033u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4033,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC.L SPC,@-Rn",
                        BinValue = "0100000001000011",
                        BinMask = "1111000011111111",
                        u32Value = 0x4043u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4043,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC.L SGR,@-Rn",
                        BinValue = "0100000000110010",
                        BinMask = "1111000011111111",
                        u32Value = 0x4032u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4032,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC.L DBR,@-Rn",
                        BinValue = "0100000011110010",
                        BinMask = "1111000011111111",
                        u32Value = 0x40F2u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x40F2,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STC.L Rb,@-Rn",
                        BinValue = "0100000010000011",
                        BinMask = "1111000010001111",
                        u32Value = 0x4083u,
                        u32Mask = 0xF08Fu,
                        s32Value = 0x4083,
                        s32Mask = 0xF08F,
                        Fields = ["BANK", "R"],
                        FieldSize = [3, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0x7u, 0xfu, 0u, 0u],
                        RegOrder = ["Rb", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "STS",
                Name = "STS",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "STS MACH,Rn",
                        BinValue = "0000000000001010",
                        BinMask = "1111000011111111",
                        u32Value = 0x000Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x000A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STS MACL,Rn",
                        BinValue = "0000000000011010",
                        BinMask = "1111000011111111",
                        u32Value = 0x001Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x001A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STS PR,Rn",
                        BinValue = "0000000000101010",
                        BinMask = "1111000011111111",
                        u32Value = 0x002Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x002A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STS FPUL,Rn",
                        BinValue = "0000000001011010",
                        BinMask = "1111000011111111",
                        u32Value = 0x005Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x005A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STS FPSCR,Rn",
                        BinValue = "0000000001101010",
                        BinMask = "1111000011111111",
                        u32Value = 0x006Au,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x006A,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "STS.L",
                Name = "STS.L",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "STS.L MACH,@-Rn",
                        BinValue = "0100000000000010",
                        BinMask = "1111000011111111",
                        u32Value = 0x4002u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4002,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STS.L MACL,@-Rn",
                        BinValue = "0100000000010010",
                        BinMask = "1111000011111111",
                        u32Value = 0x4012u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4012,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STS.L PR,@-Rn",
                        BinValue = "0100000000100010",
                        BinMask = "1111000011111111",
                        u32Value = 0x4022u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4022,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STS.L FPUL,@-Rn",
                        BinValue = "0100000001010010",
                        BinMask = "1111000011111111",
                        u32Value = 0x4052u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4052,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "STS.L FPSCR,@-Rn",
                        BinValue = "0100000001100010",
                        BinMask = "1111000011111111",
                        u32Value = 0x4062u,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x4062,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SUB",
                Name = "SUB",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SUB Rm,Rn",
                        BinValue = "0011000000001000",
                        BinMask = "1111000000001111",
                        u32Value = 0x3008u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x3008,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SUBC",
                Name = "SUBC",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SUBC Rm,Rn",
                        BinValue = "0011000000001010",
                        BinMask = "1111000000001111",
                        u32Value = 0x300Au,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x300A,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SUBV",
                Name = "SUBV",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SUBV Rm,Rn",
                        BinValue = "0011000000001011",
                        BinMask = "1111000000001111",
                        u32Value = 0x300Bu,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x300B,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SWAP.B",
                Name = "SWAP.B",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SWAP.B Rm,Rn",
                        BinValue = "0110000000001000",
                        BinMask = "1111000000001111",
                        u32Value = 0x6008u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6008,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "SWAP.W",
                Name = "SWAP.W",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "SWAP.W Rm,Rn",
                        BinValue = "0110000000001001",
                        BinMask = "1111000000001111",
                        u32Value = 0x6009u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x6009,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "TAS.B",
                Name = "TAS.B",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "TAS.B @Rn",
                        BinValue = "0100000000011011",
                        BinMask = "1111000011111111",
                        u32Value = 0x401Bu,
                        u32Mask = 0xF0FFu,
                        s32Value = 0x401B,
                        s32Mask = 0xF0FF,
                        Fields = ["R"],
                        FieldSize = [4],
                        RegisterCount = 1,
                        RegShiftAmount = [8u, 0u, 0u, 0u],
                        RegMask = [0xfu, 0u, 0u, 0u],
                        RegOrder = ["Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "TRAPA",
                Name = "TRAPA",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "TRAPA #imm",
                        BinValue = "1100001100000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC300u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC300,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "TST",
                Name = "TST",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "TST Rm,Rn",
                        BinValue = "0010000000001000",
                        BinMask = "1111000000001111",
                        u32Value = 0x2008u,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x2008,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "TST #imm,R0",
                        BinValue = "1100100000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xC800u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xC800,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "TST.B",
                Name = "TST.B",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "TST.B #imm,@(R0,GBR)",
                        BinValue = "1100110000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xCC00u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xCC00,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "XOR",
                Name = "XOR",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "XOR Rm,Rn",
                        BinValue = "0010000000001010",
                        BinMask = "1111000000001111",
                        u32Value = 0x200Au,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x200A,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                    new()
                    {
                        Syntax = "XOR #imm,R0",
                        BinValue = "1100101000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xCA00u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xCA00,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "XOR.B",
                Name = "XOR.B",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "XOR.B #imm,@(R0,GBR)",
                        BinValue = "1100111000000000",
                        BinMask = "1111111100000000",
                        u32Value = 0xCE00u,
                        u32Mask = 0xFF00u,
                        s32Value = 0xCE00,
                        s32Mask = 0xFF00,
                        Fields = ["U1"],
                        FieldSize = [8],
                        RegisterCount = 1,
                        RegShiftAmount = [0u, 0u, 0u, 0u],
                        RegMask = [0xffu, 0u, 0u, 0u],
                        RegOrder = ["imm"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
            new()
            {
                Instruction = "XTRCT",
                Name = "XTRCT",
                Processor = "SH4",
                Syntaxes =
                [
                    new()
                    {
                        Syntax = "XTRCT Rm,Rn",
                        BinValue = "0010000000001101",
                        BinMask = "1111000000001111",
                        u32Value = 0x200Du,
                        u32Mask = 0xF00Fu,
                        s32Value = 0x200D,
                        s32Mask = 0xF00F,
                        Fields = ["R", "R"],
                        FieldSize = [4, 4],
                        RegisterCount = 2,
                        RegShiftAmount = [4u, 8u, 0u, 0u],
                        RegMask = [0xfu, 0xfu, 0u, 0u],
                        RegOrder = ["Rm", "Rn"],
                        Length = 2,
                        IsOfficial = true
                    },
                ]
            },
        ];
    }
}
