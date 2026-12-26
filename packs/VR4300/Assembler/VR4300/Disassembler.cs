using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class VR4300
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
                        value = rs == 16 ? Cop0FunctionPtr[(int)(word & 63)] : Cop0RsPtr[rs];
                        break;
                    }
                case 17:
                    {
                        int rs = (int)((word >> 21) & 31);
                        switch (rs)
                        {
                            case 8: value = Cop1BranchPtr[(int)((word >> 16) & 3)]; break;
                            case 16: value = Cop1SPtr[(int)(word & 63)]; break;
                            case 17: value = Cop1DPtr[(int)(word & 63)]; break;
                            case 20: value = Cop1WPtr[(int)(word & 63)]; break;
                            case 21: value = Cop1LPtr[(int)(word & 63)]; break;
                            default: value = Cop1RsPtr[rs]; break;
                        }
                        break;
                    }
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
            icache->Condition = (word >> 16) & 3;
            icache->Flags2 = 0;
            return 4;
        }
    }
}
