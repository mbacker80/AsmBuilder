using System;
using System.Runtime.CompilerServices;
namespace Processors
{
    public static unsafe partial class DSP16
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(ushort opcode) => OpcodeTablePtr[opcode] - 1;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegs(ushort[] execRAM, int offset, int index, ICacheEntry* icache)
        {
            if ((uint)index >= InstructionCount || icache == null || (uint)offset >= (uint)execRAM.Length) return INVALID;
            ushort word = execRAM[offset]; int width = WidthPtr[word];
            if (width == 0 || offset > execRAM.Length - width) return INVALID;
            // Only the decoder-owned prefix (bytes 0..55) may be reset here.
            // Bytes 56..87 hold the physical instruction-cache head, validity,
            // reverse owners, and the compiled native entry. Re-decoding an
            // instruction must not silently discard them: only the DSP IRAM
            // write invalidator may revoke native code ownership.
            new Span<byte>((byte*)icache, 56).Clear();
            icache->Index = (byte)index;
            icache->Width = width;
            icache->Opcode = word;
            icache->Raw0 = word;
            icache->Raw1 = width == 2 ? execRAM[offset + 1] : (ushort)0;
            icache->Immediate = width == 2 ? icache->Raw1 : (ushort)(word & 255);
            icache->Flags = (uint)(word & 15); // Branch condition.
            icache->Reserved = (uint)(word & 255); // Short count / offset.
            icache->Reg0 = (uint)(word & 31);
            icache->Reg1 = (uint)((word >> 5) & 31);
            icache->Reg2 = (uint)((word >> 10) & 3);
            icache->OperandCount = 3;
            icache->ExtIndex = (byte)(word >= 0x3000
                ? ExtensionPtr[(word & 0xF000) == 0x3000 ? word & 127 : word & 255] : 0);

            // Extract operands here once; execution handlers do not decode opcodes.
            switch (index)
            {
                case OpIndexes.ASM_MRR:
                    icache->Reg0 = (uint)((word >> 5) & 31);
                    icache->Reg1 = (uint)(word & 31);
                    break;
                case OpIndexes.ASM_LRIS:
                    icache->Reg0 = (uint)(24 + ((word >> 8) & 7));
                    icache->Immediate = unchecked((ushort)(sbyte)word);
                    break;
                case OpIndexes.ASM_LRS:
                    icache->Reg0 = (uint)(24 + ((word >> 8) & 7));
                    break;
                case OpIndexes.ASM_SRS:
                    icache->Reg0 = (uint)(28 + ((word >> 8) & 3));
                    break;
                case OpIndexes.ASM_SRSH:
                    icache->Reg0 = (uint)(16 + ((word >> 8) & 1));
                    break;
                case OpIndexes.ASM_SI:
                    icache->Reg2 = unchecked((ushort)(sbyte)word);
                    break;
                case OpIndexes.ASM_LRR:
                case OpIndexes.ASM_LRRD:
                case OpIndexes.ASM_LRRI:
                case OpIndexes.ASM_LRRN:
                case OpIndexes.ASM_SRR:
                case OpIndexes.ASM_SRRD:
                case OpIndexes.ASM_SRRI:
                case OpIndexes.ASM_SRRN:
                    icache->Reg2 = (uint)((word >> 5) & 3);
                    break;
                case OpIndexes.ASM_ILRR:
                case OpIndexes.ASM_ILRRD:
                case OpIndexes.ASM_ILRRI:
                case OpIndexes.ASM_ILRRN:
                    icache->Reg0 = (uint)(30 + ((word >> 8) & 1));
                    icache->Reg2 = (uint)(word & 3);
                    break;
                case OpIndexes.ASM_IAR:
                case OpIndexes.ASM_DAR:
                case OpIndexes.ASM_SUBARN:
                    icache->Reg0 = (uint)(word & 3);
                    icache->Reg1 = icache->Reg0 + 4;
                    break;
                case OpIndexes.ASM_ADDARN:
                    icache->Reg0 = (uint)(word & 3);
                    icache->Reg1 = (uint)(4 + ((word >> 2) & 3));
                    break;
                case OpIndexes.ASM_JR:
                case OpIndexes.ASM_CALLR:
                    icache->Reg0 = (uint)((word >> 5) & 7);
                    break;
                case OpIndexes.ASM_SBCLR:
                case OpIndexes.ASM_SBSET:
                    icache->Reg0 = 1u << ((word & 7) + 6);
                    break;
                case OpIndexes.ASM_ANDF:
                case OpIndexes.ASM_ANDCF:
                case OpIndexes.ASM_ANDI:
                case OpIndexes.ASM_ORI:
                case OpIndexes.ASM_XORI:
                case OpIndexes.ASM_ADDI:
                case OpIndexes.ASM_CMPI:
                case OpIndexes.ASM_INC:
                case OpIndexes.ASM_INCM:
                case OpIndexes.ASM_DEC:
                case OpIndexes.ASM_DECM:
                case OpIndexes.ASM_NEG:
                case OpIndexes.ASM_CLRL:
                case OpIndexes.ASM_LSL16:
                case OpIndexes.ASM_LSR16:
                case OpIndexes.ASM_ADDP:
                case OpIndexes.ASM_SUBP:
                case OpIndexes.ASM_MOVP:
                case OpIndexes.ASM_MOVNP:
                case OpIndexes.ASM_MOVPZ:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    break;
                case OpIndexes.ASM_ADDIS:
                case OpIndexes.ASM_CMPIS:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Immediate = unchecked((ushort)(sbyte)word);
                    break;
                case OpIndexes.ASM_ADD:
                case OpIndexes.ASM_SUB:
                case OpIndexes.ASM_MOV:
                case OpIndexes.ASM_ANDC:
                case OpIndexes.ASM_ORC:
                case OpIndexes.ASM_XORC:
                case OpIndexes.ASM_NOT:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Reg1 = icache->Reg0 ^ 1;
                    break;
                case OpIndexes.ASM_ADDAX:
                case OpIndexes.ASM_ADDAXL:
                case OpIndexes.ASM_SUBAX:
                case OpIndexes.ASM_MOVAX:
                case OpIndexes.ASM_ANDR:
                case OpIndexes.ASM_ORR:
                case OpIndexes.ASM_XORR:
                case OpIndexes.ASM_ADDPAXZ:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Reg1 = (uint)((word >> 9) & 1);
                    break;
                case OpIndexes.ASM_ADDR:
                case OpIndexes.ASM_SUBR:
                case OpIndexes.ASM_MOVR:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Reg1 = (uint)(24 + ((word >> 9) & 3));
                    break;
                case OpIndexes.ASM_CLR:
                case OpIndexes.ASM_ABS:
                case OpIndexes.ASM_TST:
                case OpIndexes.ASM_ASR16:
                    icache->Reg0 = (uint)((word >> 11) & 1);
                    break;
                case OpIndexes.ASM_CMP:
                    icache->Reg0 = 0;
                    icache->Reg1 = 1;
                    break;
                case OpIndexes.ASM_CMPAXH:
                    icache->Reg0 = (uint)((word >> 11) & 1);
                    icache->Reg1 = (uint)(26 + ((word >> 12) & 1));
                    break;
                case OpIndexes.ASM_TSTAXH:
                    icache->Reg0 = (uint)(26 + ((word >> 8) & 1));
                    break;
                case OpIndexes.ASM_LSL:
                case OpIndexes.ASM_ASL:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Immediate = (ushort)(word & 63);
                    break;
                case OpIndexes.ASM_LSR:
                case OpIndexes.ASM_ASR:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Immediate = (ushort)((-word) & 63);
                    break;
                case OpIndexes.ASM_LSRN:
                case OpIndexes.ASM_ASRN:
                    icache->Reg0 = 0;
                    icache->Reg1 = 31;
                    break;
                case OpIndexes.ASM_LSRNR:
                case OpIndexes.ASM_ASRNR:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Reg1 = 31 - icache->Reg0;
                    break;
                case OpIndexes.ASM_LSRNRX:
                case OpIndexes.ASM_ASRNRX:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Reg1 = (uint)(26 + ((word >> 9) & 1));
                    break;
                case OpIndexes.ASM_MUL:
                case OpIndexes.ASM_MULAC:
                case OpIndexes.ASM_MULMV:
                case OpIndexes.ASM_MULMVZ:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Reg1 = (uint)(24 + ((word >> 11) & 1));
                    icache->Reg2 = icache->Reg1 + 2;
                    break;
                case OpIndexes.ASM_MULAXH:
                    icache->Reg1 = icache->Reg2 = 26;
                    break;
                case OpIndexes.ASM_MULC:
                case OpIndexes.ASM_MULCAC:
                case OpIndexes.ASM_MULCMV:
                case OpIndexes.ASM_MULCMVZ:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Reg1 = (uint)(30 + ((word >> 12) & 1));
                    icache->Reg2 = (uint)(26 + ((word >> 11) & 1));
                    break;
                case OpIndexes.ASM_MULX:
                case OpIndexes.ASM_MULXAC:
                case OpIndexes.ASM_MULXMV:
                case OpIndexes.ASM_MULXMVZ:
                    icache->Reg0 = (uint)((word >> 8) & 1);
                    icache->Reg1 = (uint)(24 + ((word >> 11) & 2));
                    icache->Reg2 = (uint)(25 + ((word >> 10) & 2));
                    // SU applies only to low auxiliary words for MULX forms.
                    icache->Flags = (uint)(((word & 0x1000) == 0 ? 1 : 0) |
                        ((word & 0x0800) == 0 ? 2 : 0));
                    break;
                case OpIndexes.ASM_MADD:
                case OpIndexes.ASM_MSUB:
                    icache->Reg1 = (uint)(24 + ((word >> 8) & 1));
                    icache->Reg2 = icache->Reg1 + 2;
                    break;
                case OpIndexes.ASM_MADDC:
                case OpIndexes.ASM_MSUBC:
                    icache->Reg1 = (uint)(30 + ((word >> 9) & 1));
                    icache->Reg2 = (uint)(26 + ((word >> 8) & 1));
                    break;
                case OpIndexes.ASM_MADDX:
                case OpIndexes.ASM_MSUBX:
                    icache->Reg1 = (uint)(24 + ((word >> 8) & 2));
                    icache->Reg2 = (uint)(25 + ((word >> 7) & 2));
                    break;
            }

            // Parallel operands and overlapping write ports are decoded with the
            // primary instruction, never rediscovered by either execution handler.
            switch (index)
            {
                case OpIndexes.ASM_ADD:
                case OpIndexes.ASM_ADDAX:
                case OpIndexes.ASM_ADDAXL:
                case OpIndexes.ASM_ADDI:
                case OpIndexes.ASM_ADDIS:
                case OpIndexes.ASM_ADDR:
                case OpIndexes.ASM_SUB:
                case OpIndexes.ASM_SUBAX:
                case OpIndexes.ASM_SUBR:
                case OpIndexes.ASM_INC:
                case OpIndexes.ASM_INCM:
                case OpIndexes.ASM_DEC:
                case OpIndexes.ASM_DECM:
                case OpIndexes.ASM_NEG:
                case OpIndexes.ASM_CLR:
                case OpIndexes.ASM_ABS:
                case OpIndexes.ASM_CLRL:
                case OpIndexes.ASM_MOV:
                case OpIndexes.ASM_MOVAX:
                case OpIndexes.ASM_MOVR:
                case OpIndexes.ASM_LSL:
                case OpIndexes.ASM_ASL:
                case OpIndexes.ASM_LSR:
                case OpIndexes.ASM_ASR:
                case OpIndexes.ASM_LSL16:
                case OpIndexes.ASM_LSR16:
                case OpIndexes.ASM_ASR16:
                case OpIndexes.ASM_LSRN:
                case OpIndexes.ASM_ASRN:
                case OpIndexes.ASM_LSRNR:
                case OpIndexes.ASM_ASRNR:
                case OpIndexes.ASM_LSRNRX:
                case OpIndexes.ASM_ASRNRX:
                case OpIndexes.ASM_ADDP:
                case OpIndexes.ASM_SUBP:
                case OpIndexes.ASM_MOVP:
                case OpIndexes.ASM_MOVNP:
                case OpIndexes.ASM_MOVPZ:
                case OpIndexes.ASM_ADDPAXZ:
                case OpIndexes.ASM_MULAC:
                case OpIndexes.ASM_MULMV:
                case OpIndexes.ASM_MULMVZ:
                case OpIndexes.ASM_MULXAC:
                case OpIndexes.ASM_MULXMV:
                case OpIndexes.ASM_MULXMVZ:
                case OpIndexes.ASM_MULCAC:
                case OpIndexes.ASM_MULCMV:
                case OpIndexes.ASM_MULCMVZ:
                    icache->PrimaryWriteMask = (1u << (16 + (int)icache->Reg0)) |
                        (1u << (28 + (int)icache->Reg0)) | (1u << (30 + (int)icache->Reg0));
                    break;
                case OpIndexes.ASM_ANDC:
                case OpIndexes.ASM_ANDI:
                case OpIndexes.ASM_ANDR:
                case OpIndexes.ASM_ORC:
                case OpIndexes.ASM_ORI:
                case OpIndexes.ASM_ORR:
                case OpIndexes.ASM_XORC:
                case OpIndexes.ASM_XORI:
                case OpIndexes.ASM_XORR:
                case OpIndexes.ASM_NOT:
                    icache->PrimaryWriteMask = 1u << (30 + (int)icache->Reg0);
                    break;
            }
            switch (icache->ExtIndex)
            {
                case ExtensionOpIndexes.ASM_DR:
                case ExtensionOpIndexes.ASM_IR:
                case ExtensionOpIndexes.ASM_NR:
                    icache->ExtReg2 = (uint)(word & 3);
                    break;
                case ExtensionOpIndexes.ASM_MV:
                    icache->ExtReg0 = (uint)(24 + ((word >> 2) & 3));
                    icache->ExtReg1 = (uint)(28 + (word & 3));
                    break;
                case ExtensionOpIndexes.ASM_S:
                case ExtensionOpIndexes.ASM_SN:
                    icache->ExtReg1 = (uint)(28 + ((word >> 3) & 3));
                    icache->ExtReg2 = (uint)(word & 3);
                    break;
                case ExtensionOpIndexes.ASM_L:
                case ExtensionOpIndexes.ASM_LN:
                    icache->ExtReg0 = (uint)(24 + ((word >> 3) & 7));
                    icache->ExtReg2 = (uint)(word & 3);
                    break;
                case ExtensionOpIndexes.ASM_LS:
                case ExtensionOpIndexes.ASM_SL:
                case ExtensionOpIndexes.ASM_LSN:
                case ExtensionOpIndexes.ASM_SLN:
                case ExtensionOpIndexes.ASM_LSM:
                case ExtensionOpIndexes.ASM_SLM:
                case ExtensionOpIndexes.ASM_LSNM:
                case ExtensionOpIndexes.ASM_SLNM:
                    icache->ExtReg0 = (uint)(24 + ((word >> 4) & 3));
                    icache->ExtReg1 = (uint)(30 + (word & 1));
                    break;
                case ExtensionOpIndexes.ASM_LDAX:
                case ExtensionOpIndexes.ASM_LDAXN:
                case ExtensionOpIndexes.ASM_LDAXM:
                case ExtensionOpIndexes.ASM_LDAXNM:
                    icache->ExtReg0 = (uint)(26 + ((word >> 4) & 1));
                    icache->ExtReg1 = icache->ExtReg0 - 2;
                    icache->ExtReg2 = (uint)((word >> 5) & 1);
                    break;
                case ExtensionOpIndexes.ASM_LD:
                case ExtensionOpIndexes.ASM_LDN:
                case ExtensionOpIndexes.ASM_LDM:
                case ExtensionOpIndexes.ASM_LDNM:
                    icache->ExtReg0 = (uint)(24 + ((word >> 4) & 2));
                    icache->ExtReg1 = (uint)(25 + ((word >> 3) & 2));
                    icache->ExtReg2 = (uint)(word & 3);
                    break;
            }
            return width;
        }
        public static string Disassemble(ushort[] data, int offset)
        {
            if ((uint)offset >= (uint)data.Length) return "UNKNOWN";
            ushort word = data[offset]; int index = Fetch(word);
            if (index < 0) return "UNKNOWN";
            int width = WidthPtr[word];
            if (offset > data.Length - width) return "TRUNCATED";
            string text = Instructions[index].Instruction;
            if (width == 2) text += " #$" + word.ToString("X4") + ", #$" + data[offset + 1].ToString("X4");
            if (width == 1) text += " #$" + word.ToString("X4");
            return text;
        }
    }
}
