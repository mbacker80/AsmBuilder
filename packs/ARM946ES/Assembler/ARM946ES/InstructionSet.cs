using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class ARM946ES
    {
        public struct AssemblyForm
        {
            public string Syntax;
            public string Form;
            public uint u32Value;
            public uint u32Mask;
            public bool Thumb;
        }
        public static readonly AssemblyStruct[] Instructions =
        [
            new() { Instruction = "ADC", Name = "ADC", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "ADC{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00A00000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "ADC Rd, Rs", Form = "T_ALU", u32Value = 0x00004140u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "ADD", Name = "ADD", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "ADD{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00800000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "ADD Rd, Rs, RnOrImm3", Form = "T_ADDSUB", u32Value = 0x00001800u, u32Mask = 0x0000FA00u, Thumb = true },
                    new() { Syntax = "ADD Rd, #Immediate8", Form = "T_IMM8", u32Value = 0x00003000u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "ADD Hd, Hs", Form = "T_HI", u32Value = 0x00004400u, u32Mask = 0x0000FF00u, Thumb = true },
                    new() { Syntax = "ADD Rd, PC, #Offset8", Form = "T_ADDPC", u32Value = 0x0000A000u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "ADD Rd, SP, #Offset8", Form = "T_ADDSP", u32Value = 0x0000A800u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "ADD SP, #Offset7", Form = "T_SPADJ", u32Value = 0x0000B000u, u32Mask = 0x0000FF80u, Thumb = true },
                ] },
            new() { Instruction = "AND", Name = "AND", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "AND{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00000000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "AND Rd, Rs", Form = "T_ALU", u32Value = 0x00004000u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "ASR", Name = "ASR", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "ASR Rd, Rs, #Shift5", Form = "T_SHIFT", u32Value = 0x00001000u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "ASR Rd, Rs", Form = "T_ALU", u32Value = 0x00004100u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "B", Name = "B", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "B{cond} Relative24", Form = "BRANCH", u32Value = 0x0A000000u, u32Mask = 0x0F000000u, Thumb = false },
                    new() { Syntax = "B {cond}Relative8", Form = "T_BCOND", u32Value = 0x0000D000u, u32Mask = 0x0000F000u, Thumb = true },
                    new() { Syntax = "B Relative11", Form = "T_B", u32Value = 0x0000E000u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "BIC", Name = "BIC", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "BIC{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x01C00000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "BIC Rd, Rs", Form = "T_ALU", u32Value = 0x00004380u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "BKPT", Name = "BKPT", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "BKPT{cond} Immediate16", Form = "BKPT", u32Value = 0x01200070u, u32Mask = 0x0FF000F0u, Thumb = false },
                    new() { Syntax = "BKPT Immediate8", Form = "T_BKPT", u32Value = 0x0000BE00u, u32Mask = 0x0000FF00u, Thumb = true },
                ] },
            new() { Instruction = "BL", Name = "BL", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "BL{cond} Relative24", Form = "BRANCH", u32Value = 0x0B000000u, u32Mask = 0x0F000000u, Thumb = false },
                    new() { Syntax = "BL Relative11", Form = "T_BLHI", u32Value = 0x0000F000u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "BL Relative11", Form = "T_BLLO", u32Value = 0x0000F800u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "BLX", Name = "BLX", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "BLX{cond} Rm", Form = "BX", u32Value = 0x012FFF30u, u32Mask = 0x0FFFFFF0u, Thumb = false },
                    new() { Syntax = "BLX Relative24", Form = "BRANCHX", u32Value = 0xFA000000u, u32Mask = 0xFE000000u, Thumb = false },
                    new() { Syntax = "BLX Rm", Form = "T_BLXREG", u32Value = 0x00004780u, u32Mask = 0x0000FF87u, Thumb = true },
                    new() { Syntax = "BLX Relative11", Form = "T_BLXLO", u32Value = 0x0000E800u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "BX", Name = "BX", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "BX{cond} Rm", Form = "BX", u32Value = 0x012FFF10u, u32Mask = 0x0FFFFFF0u, Thumb = false },
                    new() { Syntax = "BX Hd, Hs", Form = "T_HI", u32Value = 0x00004700u, u32Mask = 0x0000FF00u, Thumb = true },
                ] },
            new() { Instruction = "CDP", Name = "CDP", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "CDP{cond} P#, Op, CRd, CRn, CRm, Op2", Form = "CPDP", u32Value = 0x0E000000u, u32Mask = 0x0F000010u, Thumb = false },
                ] },
            new() { Instruction = "CLZ", Name = "CLZ", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "CLZ{cond} Rd, Rm", Form = "CLZ", u32Value = 0x016F0F10u, u32Mask = 0x0FFF0FF0u, Thumb = false },
                ] },
            new() { Instruction = "CMN", Name = "CMN", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "CMN{cond} Rn, Operand2", Form = "DP", u32Value = 0x01600000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "CMN Rd, Rs", Form = "T_ALU", u32Value = 0x000042C0u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "CMP", Name = "CMP", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "CMP{cond} Rn, Operand2", Form = "DP", u32Value = 0x01400000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "CMP Rd, #Immediate8", Form = "T_IMM8", u32Value = 0x00002800u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "CMP Rd, Rs", Form = "T_ALU", u32Value = 0x00004280u, u32Mask = 0x0000FFC0u, Thumb = true },
                    new() { Syntax = "CMP Hd, Hs", Form = "T_HI", u32Value = 0x00004500u, u32Mask = 0x0000FF00u, Thumb = true },
                ] },
            new() { Instruction = "EOR", Name = "EOR", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "EOR{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00200000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "EOR Rd, Rs", Form = "T_ALU", u32Value = 0x00004040u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "LDC", Name = "LDC", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LDC{cond} P#, CRd, [Rn, Offset]", Form = "CPMEM", u32Value = 0x0C100000u, u32Mask = 0x0E100000u, Thumb = false },
                ] },
            new() { Instruction = "LDM", Name = "LDM", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LDM{cond} Rn!, {Rlist}", Form = "BLOCK", u32Value = 0x08100000u, u32Mask = 0x0E100000u, Thumb = false },
                    new() { Syntax = "LDM Rb!, {Rlist}", Form = "T_BLOCK", u32Value = 0x0000C800u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "LDR", Name = "LDR", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LDR{cond} Rd, [Rn, Offset]", Form = "MEM", u32Value = 0x04100000u, u32Mask = 0x0C500000u, Thumb = false },
                    new() { Syntax = "LDR Rd, [PC, #Offset8]", Form = "T_PC", u32Value = 0x00004800u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "LDR Rd, [Rb, Ro]", Form = "T_REGMEM", u32Value = 0x00005800u, u32Mask = 0x0000FE00u, Thumb = true },
                    new() { Syntax = "LDR Rd, [Rb, #Offset5]", Form = "T_IMMMEM", u32Value = 0x00006800u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "LDR Rd, [SP, #Offset8]", Form = "T_SPMEM", u32Value = 0x00009800u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "LDRB", Name = "LDRB", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LDRB{cond} Rd, [Rn, Offset]", Form = "MEM", u32Value = 0x04500000u, u32Mask = 0x0C500000u, Thumb = false },
                    new() { Syntax = "LDRB Rd, [Rb, Ro]", Form = "T_REGMEM", u32Value = 0x00005C00u, u32Mask = 0x0000FE00u, Thumb = true },
                    new() { Syntax = "LDRB Rd, [Rb, #Offset5]", Form = "T_IMMMEM", u32Value = 0x00007800u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "LDRD", Name = "LDRD", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LDRD{cond} Rd, [Rn, Offset]", Form = "HWD", u32Value = 0x000000D0u, u32Mask = 0x0E1000F0u, Thumb = false },
                ] },
            new() { Instruction = "LDRH", Name = "LDRH", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LDRH{cond} Rd, [Rn, Offset]", Form = "HWD", u32Value = 0x001000B0u, u32Mask = 0x0E1000F0u, Thumb = false },
                    new() { Syntax = "LDRH Rd, [Rb, Ro]", Form = "T_REGMEM", u32Value = 0x00005A00u, u32Mask = 0x0000FE00u, Thumb = true },
                    new() { Syntax = "LDRH Rd, [Rb, #Offset5]", Form = "T_HMEM", u32Value = 0x00008800u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "LDRSB", Name = "LDRSB", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LDRSB{cond} Rd, [Rn, Offset]", Form = "HWD", u32Value = 0x001000D0u, u32Mask = 0x0E1000F0u, Thumb = false },
                    new() { Syntax = "LDRSB Rd, [Rb, Ro]", Form = "T_REGMEM", u32Value = 0x00005600u, u32Mask = 0x0000FE00u, Thumb = true },
                ] },
            new() { Instruction = "LDRSH", Name = "LDRSH", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LDRSH{cond} Rd, [Rn, Offset]", Form = "HWD", u32Value = 0x001000F0u, u32Mask = 0x0E1000F0u, Thumb = false },
                    new() { Syntax = "LDRSH Rd, [Rb, Ro]", Form = "T_REGMEM", u32Value = 0x00005E00u, u32Mask = 0x0000FE00u, Thumb = true },
                ] },
            new() { Instruction = "LSL", Name = "LSL", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LSL Rd, Rs, #Shift5", Form = "T_SHIFT", u32Value = 0x00000000u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "LSL Rd, Rs", Form = "T_ALU", u32Value = 0x00004080u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "LSR", Name = "LSR", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "LSR Rd, Rs, #Shift5", Form = "T_SHIFT", u32Value = 0x00000800u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "LSR Rd, Rs", Form = "T_ALU", u32Value = 0x000040C0u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "MCR", Name = "MCR", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "MCR{cond} P#, Op, Rd, CRn, CRm, Op2", Form = "CPMOVE", u32Value = 0x0E000010u, u32Mask = 0x0F100010u, Thumb = false },
                ] },
            new() { Instruction = "MLA", Name = "MLA", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "MLA{cond} Rd, Rm, Rs", Form = "MUL", u32Value = 0x00200090u, u32Mask = 0x0FE000F0u, Thumb = false },
                ] },
            new() { Instruction = "MOV", Name = "MOV", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "MOV{cond} Rd, Operand2", Form = "DP", u32Value = 0x01A00000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "MOV Rd, #Immediate8", Form = "T_IMM8", u32Value = 0x00002000u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "MOV Hd, Hs", Form = "T_HI", u32Value = 0x00004600u, u32Mask = 0x0000FF00u, Thumb = true },
                ] },
            new() { Instruction = "MRC", Name = "MRC", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "MRC{cond} P#, Op, Rd, CRn, CRm, Op2", Form = "CPMOVE", u32Value = 0x0E100010u, u32Mask = 0x0F100010u, Thumb = false },
                ] },
            new() { Instruction = "MRS", Name = "MRS", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "MRS{cond} Rd, CPSR", Form = "MRS", u32Value = 0x010F0000u, u32Mask = 0x0FBF0FFFu, Thumb = false },
                ] },
            new() { Instruction = "MSR", Name = "MSR", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "MSR{cond} CPSR_mask, Operand", Form = "MSR", u32Value = 0x0120F000u, u32Mask = 0x0DB0F000u, Thumb = false },
                ] },
            new() { Instruction = "MUL", Name = "MUL", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "MUL{cond} Rd, Rm, Rs", Form = "MUL", u32Value = 0x00000090u, u32Mask = 0x0FE000F0u, Thumb = false },
                    new() { Syntax = "MUL Rd, Rs", Form = "T_ALU", u32Value = 0x00004340u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "MVN", Name = "MVN", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "MVN{cond} Rd, Operand2", Form = "DP", u32Value = 0x01E00000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "MVN Rd, Rs", Form = "T_ALU", u32Value = 0x000043C0u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "NEG", Name = "NEG", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "NEG Rd, Rs", Form = "T_ALU", u32Value = 0x00004240u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "ORR", Name = "ORR", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "ORR{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x01800000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "ORR Rd, Rs", Form = "T_ALU", u32Value = 0x00004300u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "PLD", Name = "PLD", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "PLD{cond} [Rn, Offset]", Form = "PLD", u32Value = 0x0550F000u, u32Mask = 0x0D70F000u, Thumb = false },
                ] },
            new() { Instruction = "POP", Name = "POP", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "POP {Rlist}", Form = "T_STACK", u32Value = 0x0000BC00u, u32Mask = 0x0000FE00u, Thumb = true },
                ] },
            new() { Instruction = "PUSH", Name = "PUSH", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "PUSH {Rlist}", Form = "T_STACK", u32Value = 0x0000B400u, u32Mask = 0x0000FE00u, Thumb = true },
                ] },
            new() { Instruction = "QADD", Name = "QADD", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "QADD{cond} Rd, Rm, Rn", Form = "Q", u32Value = 0x01000050u, u32Mask = 0x0FF00FF0u, Thumb = false },
                ] },
            new() { Instruction = "QDADD", Name = "QDADD", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "QDADD{cond} Rd, Rm, Rn", Form = "Q", u32Value = 0x01400050u, u32Mask = 0x0FF00FF0u, Thumb = false },
                ] },
            new() { Instruction = "QDSUB", Name = "QDSUB", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "QDSUB{cond} Rd, Rm, Rn", Form = "Q", u32Value = 0x01600050u, u32Mask = 0x0FF00FF0u, Thumb = false },
                ] },
            new() { Instruction = "QSUB", Name = "QSUB", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "QSUB{cond} Rd, Rm, Rn", Form = "Q", u32Value = 0x01200050u, u32Mask = 0x0FF00FF0u, Thumb = false },
                ] },
            new() { Instruction = "ROR", Name = "ROR", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "ROR Rd, Rs", Form = "T_ALU", u32Value = 0x000041C0u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "RSB", Name = "RSB", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "RSB{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00600000u, u32Mask = 0x0DE00000u, Thumb = false },
                ] },
            new() { Instruction = "RSC", Name = "RSC", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "RSC{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00E00000u, u32Mask = 0x0DE00000u, Thumb = false },
                ] },
            new() { Instruction = "SBC", Name = "SBC", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SBC{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00C00000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "SBC Rd, Rs", Form = "T_ALU", u32Value = 0x00004180u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "SMLA", Name = "SMLA", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SMLA{cond} Rd, Rm, Rs, Rn", Form = "SMLA", u32Value = 0x01000080u, u32Mask = 0x0FF00090u, Thumb = false },
                ] },
            new() { Instruction = "SMLAL", Name = "SMLAL", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SMLAL{cond} RdLo, RdHi, Rm, Rs", Form = "MULL", u32Value = 0x00E00090u, u32Mask = 0x0FE000F0u, Thumb = false },
                    new() { Syntax = "SMLAL{cond} RdLo, RdHi, Rm, Rs", Form = "SMLALXY", u32Value = 0x01400080u, u32Mask = 0x0FF00090u, Thumb = false },
                ] },
            new() { Instruction = "SMLAW", Name = "SMLAW", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SMLAW{cond} Rd, Rm, Rs, Rn", Form = "SMLAW", u32Value = 0x01200080u, u32Mask = 0x0FF000B0u, Thumb = false },
                ] },
            new() { Instruction = "SMUL", Name = "SMUL", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SMUL{cond} Rd, Rm, Rs", Form = "SMUL", u32Value = 0x01600080u, u32Mask = 0x0FF00090u, Thumb = false },
                ] },
            new() { Instruction = "SMULL", Name = "SMULL", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SMULL{cond} RdLo, RdHi, Rm, Rs", Form = "MULL", u32Value = 0x00C00090u, u32Mask = 0x0FE000F0u, Thumb = false },
                ] },
            new() { Instruction = "SMULW", Name = "SMULW", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SMULW{cond} Rd, Rm, Rs", Form = "SMULW", u32Value = 0x012000A0u, u32Mask = 0x0FF000B0u, Thumb = false },
                ] },
            new() { Instruction = "STC", Name = "STC", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "STC{cond} P#, CRd, [Rn, Offset]", Form = "CPMEM", u32Value = 0x0C000000u, u32Mask = 0x0E100000u, Thumb = false },
                ] },
            new() { Instruction = "STM", Name = "STM", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "STM{cond} Rn!, {Rlist}", Form = "BLOCK", u32Value = 0x08000000u, u32Mask = 0x0E100000u, Thumb = false },
                    new() { Syntax = "STM Rb!, {Rlist}", Form = "T_BLOCK", u32Value = 0x0000C000u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "STR", Name = "STR", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "STR{cond} Rd, [Rn, Offset]", Form = "MEM", u32Value = 0x04000000u, u32Mask = 0x0C500000u, Thumb = false },
                    new() { Syntax = "STR Rd, [Rb, Ro]", Form = "T_REGMEM", u32Value = 0x00005000u, u32Mask = 0x0000FE00u, Thumb = true },
                    new() { Syntax = "STR Rd, [Rb, #Offset5]", Form = "T_IMMMEM", u32Value = 0x00006000u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "STR Rd, [SP, #Offset8]", Form = "T_SPMEM", u32Value = 0x00009000u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "STRB", Name = "STRB", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "STRB{cond} Rd, [Rn, Offset]", Form = "MEM", u32Value = 0x04400000u, u32Mask = 0x0C500000u, Thumb = false },
                    new() { Syntax = "STRB Rd, [Rb, Ro]", Form = "T_REGMEM", u32Value = 0x00005400u, u32Mask = 0x0000FE00u, Thumb = true },
                    new() { Syntax = "STRB Rd, [Rb, #Offset5]", Form = "T_IMMMEM", u32Value = 0x00007000u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "STRD", Name = "STRD", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "STRD{cond} Rd, [Rn, Offset]", Form = "HWD", u32Value = 0x000000F0u, u32Mask = 0x0E1000F0u, Thumb = false },
                ] },
            new() { Instruction = "STRH", Name = "STRH", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "STRH{cond} Rd, [Rn, Offset]", Form = "HWD", u32Value = 0x000000B0u, u32Mask = 0x0E1000F0u, Thumb = false },
                    new() { Syntax = "STRH Rd, [Rb, Ro]", Form = "T_REGMEM", u32Value = 0x00005200u, u32Mask = 0x0000FE00u, Thumb = true },
                    new() { Syntax = "STRH Rd, [Rb, #Offset5]", Form = "T_HMEM", u32Value = 0x00008000u, u32Mask = 0x0000F800u, Thumb = true },
                ] },
            new() { Instruction = "SUB", Name = "SUB", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SUB{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00400000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "SUB Rd, Rs, RnOrImm3", Form = "T_ADDSUB", u32Value = 0x00001A00u, u32Mask = 0x0000FA00u, Thumb = true },
                    new() { Syntax = "SUB Rd, #Immediate8", Form = "T_IMM8", u32Value = 0x00003800u, u32Mask = 0x0000F800u, Thumb = true },
                    new() { Syntax = "SUB SP, #Offset7", Form = "T_SPADJ", u32Value = 0x0000B080u, u32Mask = 0x0000FF80u, Thumb = true },
                ] },
            new() { Instruction = "SWI", Name = "SWI", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SWI{cond} Immediate24", Form = "SWI", u32Value = 0x0F000000u, u32Mask = 0x0F000000u, Thumb = false },
                    new() { Syntax = "SWI Immediate8", Form = "T_SWI", u32Value = 0x0000DF00u, u32Mask = 0x0000FF00u, Thumb = true },
                ] },
            new() { Instruction = "SWP", Name = "SWP", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SWP{cond} Rd, Rm, [Rn]", Form = "SWP", u32Value = 0x01000090u, u32Mask = 0x0FF00FF0u, Thumb = false },
                ] },
            new() { Instruction = "SWPB", Name = "SWPB", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "SWPB{cond} Rd, Rm, [Rn]", Form = "SWP", u32Value = 0x01400090u, u32Mask = 0x0FF00FF0u, Thumb = false },
                ] },
            new() { Instruction = "TEQ", Name = "TEQ", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "TEQ{cond} Rn, Operand2", Form = "DP", u32Value = 0x01200000u, u32Mask = 0x0DE00000u, Thumb = false },
                ] },
            new() { Instruction = "TST", Name = "TST", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "TST{cond} Rn, Operand2", Form = "DP", u32Value = 0x01000000u, u32Mask = 0x0DE00000u, Thumb = false },
                    new() { Syntax = "TST Rd, Rs", Form = "T_ALU", u32Value = 0x00004200u, u32Mask = 0x0000FFC0u, Thumb = true },
                ] },
            new() { Instruction = "UMLAL", Name = "UMLAL", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "UMLAL{cond} RdLo, RdHi, Rm, Rs", Form = "MULL", u32Value = 0x00A00090u, u32Mask = 0x0FE000F0u, Thumb = false },
                ] },
            new() { Instruction = "UMULL", Name = "UMULL", Processor = "ARM946ES", Syntaxes =
                [
                    new() { Syntax = "UMULL{cond} RdLo, RdHi, Rm, Rs", Form = "MULL", u32Value = 0x00800090u, u32Mask = 0x0FE000F0u, Thumb = false },
                ] },
        ];
    }
}
