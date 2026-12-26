using System;
using System.Runtime.CompilerServices;
namespace Processors
{
    public static unsafe partial class UPD96050
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(uint word)
        {
            word &= 0xFFFFFFu;
            uint family = word >> 22;
            if (family < 2) return AluPtr[(word >> 16) & 15];
            if (family == 3) return OpIndexes.ASM_LD;
            byte index = JumpPtr[(word >> 13) & 511];
            return index == 255 ? -1 : index;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegs(uint word, int index, ICacheEntry* icache)
        {
            if (icache == null || (uint)index >= InstructionCount) return -1;
            word &= 0xFFFFFFu;
            uint family = word >> 22;
            icache->Index = (byte)index; icache->Width = 3; icache->Raw32 = word;
            icache->Type = (byte)(family < 2 ? 0 : family == 2 ? 1 : 2);
            icache->Return = (byte)((word >> 22) & 1);
            icache->P = (byte)((word >> 20) & 3);
            icache->ALU = (byte)((word >> 16) & 15);
            icache->Acc = (byte)((word >> 15) & 1);
            icache->DPL = (byte)((word >> 13) & 3);
            icache->DPH = (byte)((word >> 9) & 15);
            icache->RP = (byte)((word >> 8) & 1);
            icache->SRC = (byte)((word >> 4) & 15);
            icache->DST = (byte)(word & 15);
            icache->Reserved = 0;
            icache->Branch = (ushort)((word >> 13) & 511);
            icache->Immediate = (word >> 6) & 0xFFFFu;
            icache->Target = (word >> 2) & 0x7FFu | ((word & 3u) << 11);
            icache->Flags = (ushort)(word & 3);
            return 3;
        }
        public static string Disassemble(uint word)
        {
            int index = Fetch(word); if (index < 0) return "illegal";
            ICacheEntry entry = default; FetchRegs(word, index, &entry);
            string name = Instructions[index].Instruction;
            if (entry.Type == 1) return name + " $" + entry.Target.ToString("X4") + ", BRC=$" + entry.Branch.ToString("X3");
            if (entry.Type == 2) return name + " #$" + entry.Immediate.ToString("X4") + ", DST=$" + entry.DST.ToString("X1");
            return name + " P=" + entry.P + ",A=" + entry.Acc + ",DPL=" + entry.DPL + ",DPH=" + entry.DPH + ",RP=" + entry.RP + ",SRC=" + entry.SRC + ",DST=" + entry.DST + ",RT=" + entry.Return;
        }
    }
}
