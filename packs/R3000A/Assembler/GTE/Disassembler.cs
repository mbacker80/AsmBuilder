using System;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class GTE
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(uint word)
        {
            int primary = (int)(word >> 26);
            if (primary == 0x12)
            {
                int rs = (int)((word >> 21) & 31);
                if ((rs & 16) != 0) return CommandTable[word & 63] - 1;
                if (rs == 0) return OpIndexes.ASM_MFC2;
                if (rs == 2) return OpIndexes.ASM_CFC2;
                if (rs == 4) return OpIndexes.ASM_MTC2;
                if (rs == 6) return OpIndexes.ASM_CTC2;
                if (rs == 8) return (word & 0x10000) == 0 ? OpIndexes.ASM_BC2F : OpIndexes.ASM_BC2T;
                return INVALID;
            }
            if (primary == 0x32) return OpIndexes.ASM_LWC2;
            if (primary == 0x3A) return OpIndexes.ASM_SWC2;
            return INVALID;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegs(uint word, int index, ICacheEntry* icache)
        {
            if ((uint)index >= InstructionCount || icache == null) return INVALID;
            icache->Index = (byte)index; icache->Width = 4; icache->Raw32 = word;
            icache->Opcode = (byte)(word & 63); icache->FakeOpcode = (byte)((word >> 20) & 31);
            icache->Rs = (byte)((word >> 21) & 31); icache->Rt = (byte)((word >> 16) & 31);
            icache->Rd = (byte)((word >> 11) & 31);
            icache->SF = (byte)((word >> 19) & 1); icache->LM = (byte)((word >> 10) & 1);
            icache->Matrix = (byte)((word >> 17) & 3); icache->Vector = (byte)((word >> 15) & 3);
            icache->Translation = (byte)((word >> 13) & 3);
            icache->Immediate = (uint)(ushort)word; icache->Flags = word & 0x01FFFFFF;
            icache->Reserved0 = 0; icache->Reserved1 = 0;
            return 4;
        }

        public static string Disassemble(uint word)
        {
            int index = Fetch(word);
            if (index < 0) return "UNKNOWN";
            string name = Instructions[index].Instruction;
            uint op = word >> 26;
            if (op == 0x12 && ((word >> 25) & 1) != 0) return name + " #$" + (word & 0x01FFFFFF).ToString("X7");
            if (name == "LWC2" || name == "SWC2") return name + " r" + ((word >> 16) & 31) + ", " + unchecked((short)word) + "(r" + ((word >> 21) & 31) + ")";
            if (name == "BC2T" || name == "BC2F") return name + " #$" + ((ushort)word).ToString("X4");
            bool ctrl = name == "CFC2" || name == "CTC2";
            return name + " r" + ((word >> 16) & 31) + ", " + (ctrl ? ControlRegisters[(word >> 11) & 31] : DataRegisters[(word >> 11) & 31]);
        }
    }
}
