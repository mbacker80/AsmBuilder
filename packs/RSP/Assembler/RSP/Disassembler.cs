using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class RSP
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(uint word)
        {
            int opcode = (int)(word >> 26);
            ushort value;
            switch (opcode)
            {
                case 0: value = SpecialPtr[(int)(word & 63)]; break;
                case 1: value = RegImmPtr[(int)((word >> 16) & 31)]; break;
                case 16:
                    {
                        int rs = (int)((word >> 21) & 31);
                        return rs == 0 ? OpIndexes.ASM_MFC0 : rs == 4 ? OpIndexes.ASM_MTC0 : INVALID;
                    }
                case 18:
                    {
                        int rs = (int)((word >> 21) & 31);
                        if (rs >= 16) { value = VectorFunctionPtr[(int)(word & 63)]; break; }
                        switch (rs)
                        {
                            case 0: return OpIndexes.ASM_MFC2;
                            case 2: return OpIndexes.ASM_CFC2;
                            case 4: return OpIndexes.ASM_MTC2;
                            case 6: return OpIndexes.ASM_CTC2;
                            default: return INVALID;
                        }
                    }
                case 50: value = VectorLoadPtr[(int)((word >> 11) & 31)]; break;
                case 58: value = VectorStorePtr[(int)((word >> 11) & 31)]; break;
                default: value = PrimaryPtr[opcode]; break;
            }
            return value == 0 ? INVALID : value - 1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegs(uint word, int index, ICacheEntry* icache, uint baseAddress)
        {
            if ((uint)index >= (uint)InstructionCount || icache == null) return -1;
            icache->Index = (ushort)index;
            icache->Width = 4;
            icache->Flags = 0;
            icache->Raw32 = word;
            icache->PC = baseAddress;
            icache->Target = word & 0x03FFFFFFu;
            icache->uImm = (ushort)word;
            icache->Imm = unchecked((short)word);
            icache->Rs = (byte)((word >> 21) & 31);
            icache->Rt = (byte)((word >> 16) & 31);
            icache->Rd = (byte)((word >> 11) & 31);
            icache->Sa = (byte)((word >> 6) & 31);
            icache->Fs = (byte)((word >> 11) & 31);
            icache->Ft = (byte)((word >> 16) & 31);
            icache->Fd = (byte)((word >> 6) & 31);
            icache->Element = (byte)((word >> 21) & 15);
            icache->Vd = (byte)((word >> 6) & 31);
            icache->Vs = (byte)((word >> 11) & 31);
            icache->Vt = (byte)((word >> 16) & 31);
            icache->VectorOffset = unchecked((sbyte)((int)(word << 25) >> 25));
            // Scalar ALU results bypass the pipeline. Loads and coprocessor
            // transfers do not; retain their dependencies with the decoded op.
            uint reads = 0;
            uint rs = 1u << icache->Rs;
            uint rt = 1u << icache->Rt;
            switch (word >> 26)
            {
                case 0:
                    switch (word & 63)
                    {
                        case 0: case 2: case 3: reads = rt; break;
                        case 8: case 9: reads = rs; break;
                        case 4: case 6: case 7:
                        case 0x20: case 0x21: case 0x22: case 0x23:
                        case 0x24: case 0x25: case 0x26: case 0x27:
                        case 0x2a: case 0x2b: reads = rs | rt; break;
                    }
                    break;
                case 1: case 6: case 7:
                case 8: case 9: case 10: case 11: case 12: case 13: case 14:
                    reads = rs;
                    break;
                case 4: case 5:
                    reads = rs | rt;
                    break;
                case 16: case 18:
                    if (icache->Rs == 0 || icache->Rs == 2)
                        icache->Flags = DelayedScalarResult | PipelineLoad | PipelineStore;
                    else if (icache->Rs == 4 || icache->Rs == 6)
                    {
                        reads = rt;
                        icache->Flags = PipelineLoad | PipelineStore;
                    }
                    break;
                case 0x20: case 0x21: case 0x23:
                case 0x24: case 0x25: case 0x27:
                    reads = rs;
                    icache->Flags = DelayedScalarResult | PipelineLoad;
                    break;
                case 0x22: case 0x26:
                    reads = rs | rt;
                    icache->Flags = DelayedScalarResult | PipelineLoad;
                    break;
                case 0x28: case 0x29: case 0x2a: case 0x2b: case 0x2e:
                    reads = rs | rt;
                    icache->Flags = PipelineStore;
                    break;
                case 0x32:
                    reads = rs;
                    icache->Flags = PipelineLoad;
                    break;
                case 0x3a:
                    reads = rs;
                    icache->Flags = PipelineStore;
                    break;
            }
            icache->ScalarReadMask = reads & ~1u;
            icache->Flags2 = 0;
            return 4;
        }
    }
}
