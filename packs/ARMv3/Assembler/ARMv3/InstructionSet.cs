using System;
namespace Processors {
public static unsafe partial class ARMv3 {
public struct AssemblyForm { public string Syntax; public string Form; public uint u32Value; public uint u32Mask; public bool Thumb; }
public static readonly AssemblyStruct[] Instructions = [
  new() { Instruction = "ADC", Name = "ADC", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "ADC{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00A00000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "ADD", Name = "ADD", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "ADD{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00800000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "AND", Name = "AND", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "AND{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00000000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "B", Name = "B", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "B{cond} Relative24", Form = "BRANCH", u32Value = 0x0A000000u, u32Mask = 0x0F000000u, Thumb = false },
  ] },
  new() { Instruction = "BIC", Name = "BIC", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "BIC{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x01C00000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "BL", Name = "BL", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "BL{cond} Relative24", Form = "BRANCH", u32Value = 0x0B000000u, u32Mask = 0x0F000000u, Thumb = false },
  ] },
  new() { Instruction = "CDP", Name = "CDP", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "CDP{cond} P#, Op, CRd, CRn, CRm, Op2", Form = "CPDP", u32Value = 0x0E000000u, u32Mask = 0x0F000010u, Thumb = false },
  ] },
  new() { Instruction = "CMN", Name = "CMN", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "CMN{cond} Rn, Operand2", Form = "DP", u32Value = 0x01700000u, u32Mask = 0x0DF00000u, Thumb = false },
  ] },
  new() { Instruction = "CMP", Name = "CMP", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "CMP{cond} Rn, Operand2", Form = "DP", u32Value = 0x01500000u, u32Mask = 0x0DF00000u, Thumb = false },
  ] },
  new() { Instruction = "EOR", Name = "EOR", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "EOR{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00200000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "LDC", Name = "LDC", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "LDC{cond} P#, CRd, [Rn, Offset]", Form = "CPMEM", u32Value = 0x0C100000u, u32Mask = 0x0E100000u, Thumb = false },
  ] },
  new() { Instruction = "LDM", Name = "LDM", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "LDM{cond} Rn!, {Rlist}", Form = "BLOCK", u32Value = 0x08100000u, u32Mask = 0x0E100000u, Thumb = false },
  ] },
  new() { Instruction = "LDR", Name = "LDR", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "LDR{cond} Rd, [Rn, Offset]", Form = "MEM", u32Value = 0x04100000u, u32Mask = 0x0C500000u, Thumb = false },
  ] },
  new() { Instruction = "LDRB", Name = "LDRB", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "LDRB{cond} Rd, [Rn, Offset]", Form = "MEM", u32Value = 0x04500000u, u32Mask = 0x0C500000u, Thumb = false },
  ] },
  new() { Instruction = "MCR", Name = "MCR", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "MCR{cond} P#, Op, Rd, CRn, CRm, Op2", Form = "CPMOVE", u32Value = 0x0E000010u, u32Mask = 0x0F100010u, Thumb = false },
  ] },
  new() { Instruction = "MLA", Name = "MLA", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "MLA{cond} Rd, Rm, Rs", Form = "MUL", u32Value = 0x00200090u, u32Mask = 0x0FE000F0u, Thumb = false },
  ] },
  new() { Instruction = "MOV", Name = "MOV", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "MOV{cond} Rd, Operand2", Form = "DP", u32Value = 0x01A00000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "MRC", Name = "MRC", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "MRC{cond} P#, Op, Rd, CRn, CRm, Op2", Form = "CPMOVE", u32Value = 0x0E100010u, u32Mask = 0x0F100010u, Thumb = false },
  ] },
  new() { Instruction = "MRS", Name = "MRS", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "MRS{cond} Rd, CPSR", Form = "MRS", u32Value = 0x010F0000u, u32Mask = 0x0FBF0FFFu, Thumb = false },
  ] },
  new() { Instruction = "MSR", Name = "MSR", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "MSR{cond} CPSR_mask, Operand", Form = "MSR", u32Value = 0x0120F000u, u32Mask = 0x0DB0F000u, Thumb = false },
  ] },
  new() { Instruction = "MUL", Name = "MUL", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "MUL{cond} Rd, Rm, Rs", Form = "MUL", u32Value = 0x00000090u, u32Mask = 0x0FE000F0u, Thumb = false },
  ] },
  new() { Instruction = "MVN", Name = "MVN", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "MVN{cond} Rd, Operand2", Form = "DP", u32Value = 0x01E00000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "ORR", Name = "ORR", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "ORR{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x01800000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "RSB", Name = "RSB", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "RSB{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00600000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "RSC", Name = "RSC", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "RSC{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00E00000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "SBC", Name = "SBC", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "SBC{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00C00000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "SMLAL", Name = "SMLAL", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "SMLAL{cond} RdLo, RdHi, Rm, Rs", Form = "MULL", u32Value = 0x00E00090u, u32Mask = 0x0FE000F0u, Thumb = false },
  ] },
  new() { Instruction = "SMULL", Name = "SMULL", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "SMULL{cond} RdLo, RdHi, Rm, Rs", Form = "MULL", u32Value = 0x00C00090u, u32Mask = 0x0FE000F0u, Thumb = false },
  ] },
  new() { Instruction = "STC", Name = "STC", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "STC{cond} P#, CRd, [Rn, Offset]", Form = "CPMEM", u32Value = 0x0C000000u, u32Mask = 0x0E100000u, Thumb = false },
  ] },
  new() { Instruction = "STM", Name = "STM", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "STM{cond} Rn!, {Rlist}", Form = "BLOCK", u32Value = 0x08000000u, u32Mask = 0x0E100000u, Thumb = false },
  ] },
  new() { Instruction = "STR", Name = "STR", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "STR{cond} Rd, [Rn, Offset]", Form = "MEM", u32Value = 0x04000000u, u32Mask = 0x0C500000u, Thumb = false },
  ] },
  new() { Instruction = "STRB", Name = "STRB", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "STRB{cond} Rd, [Rn, Offset]", Form = "MEM", u32Value = 0x04400000u, u32Mask = 0x0C500000u, Thumb = false },
  ] },
  new() { Instruction = "SUB", Name = "SUB", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "SUB{cond} Rd, Rn, Operand2", Form = "DP", u32Value = 0x00400000u, u32Mask = 0x0DE00000u, Thumb = false },
  ] },
  new() { Instruction = "SWI", Name = "SWI", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "SWI{cond} Immediate24", Form = "SWI", u32Value = 0x0F000000u, u32Mask = 0x0F000000u, Thumb = false },
  ] },
  new() { Instruction = "SWP", Name = "SWP", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "SWP{cond} Rd, Rm, [Rn]", Form = "SWP", u32Value = 0x01000090u, u32Mask = 0x0FF00FF0u, Thumb = false },
  ] },
  new() { Instruction = "SWPB", Name = "SWPB", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "SWPB{cond} Rd, Rm, [Rn]", Form = "SWP", u32Value = 0x01400090u, u32Mask = 0x0FF00FF0u, Thumb = false },
  ] },
  new() { Instruction = "TEQ", Name = "TEQ", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "TEQ{cond} Rn, Operand2", Form = "DP", u32Value = 0x01300000u, u32Mask = 0x0DF00000u, Thumb = false },
  ] },
  new() { Instruction = "TST", Name = "TST", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "TST{cond} Rn, Operand2", Form = "DP", u32Value = 0x01100000u, u32Mask = 0x0DF00000u, Thumb = false },
  ] },
  new() { Instruction = "UMLAL", Name = "UMLAL", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "UMLAL{cond} RdLo, RdHi, Rm, Rs", Form = "MULL", u32Value = 0x00A00090u, u32Mask = 0x0FE000F0u, Thumb = false },
  ] },
  new() { Instruction = "UMULL", Name = "UMULL", Processor = "ARMv3", Syntaxes = [

                    new() { Syntax = "UMULL{cond} RdLo, RdHi, Rm, Rs", Form = "MULL", u32Value = 0x00800090u, u32Mask = 0x0FE000F0u, Thumb = false },
  ] },
]; } }
