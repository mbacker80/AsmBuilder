using System;
using System.Runtime.CompilerServices;

namespace Processors
{
    public static unsafe partial class GSU
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(byte opcode, byte alt, byte withFlag)
        {
            return OpcodePtr[((withFlag & 1) << 10) | ((alt & 3) << 8) | opcode] == 255 ? -1 : OpcodePtr[((withFlag & 1) << 10) | ((alt & 3) << 8) | opcode];
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegs(byte[] execRAM, int offset, int index, byte alt, byte withFlag, ICacheEntry* icache)
        {
            if (execRAM == null || icache == null || (uint)offset >= (uint)execRAM.Length || (uint)index >= InstructionCount) return -1;
            byte op = execRAM[offset];
            DecodeEntry* entry = DecodePtr + (((withFlag & 1) << 10) | ((alt & 3) << 8) | op);
            int width = entry->Width;
            if (width == 0 || offset > execRAM.Length - width) return -1;
            icache->Index = (byte)index; icache->Opcode = op; icache->Alt = (byte)(alt & 3);
            icache->With = (byte)(withFlag & 1); icache->Width = width; icache->Flags = entry->Kind;
            uint raw = op;
            if (width > 1) raw |= (uint)execRAM[offset + 1] << 8;
            if (width > 2) raw |= (uint)execRAM[offset + 2] << 16;
            icache->Raw32 = raw;
            icache->Reg0 = 0; icache->Reg1 = 0; icache->Immediate = 0;
            if (entry->Kind != 0) icache->Reg0 = (uint)(op & 15);
            if (entry->Kind == 2) icache->Immediate = (uint)(op & 15);
            if (entry->Kind == 3) icache->Immediate = unchecked((uint)(sbyte)execRAM[offset + 1]);
            if (entry->Kind == 5)
            {
                icache->Immediate = execRAM[offset + 1];
                if (width == 3) icache->Immediate |= (uint)execRAM[offset + 2] << 8;
            }
            return width;
        }
        public static string Disassemble(byte[] data, int offset, byte alt = 0, byte withFlag = 0)
        {
            if (data == null || (uint)offset >= (uint)data.Length) return "illegal";
            int index = Fetch(data[offset], alt, withFlag);
            if (index < 0) return "illegal";
            ICacheEntry cache = default;
            if (FetchRegs(data, offset, index, alt, withFlag, &cache) < 0) return "truncated";
            string instruction = Instructions[index].Instruction;
            byte kind = (byte)cache.Flags;
            if (kind == 3) return instruction + " " + unchecked((sbyte)cache.Immediate).ToString();
            if (kind == 2) return instruction + " #$" + cache.Immediate.ToString("X1");
            if (kind == 1) return instruction + " R" + cache.Reg0;
            if (kind == 5) return instruction + " R" + cache.Reg0 + ", #$" + cache.Immediate.ToString(cache.Width == 3 ? "X4" : "X2");
            return instruction;
        }
    }
}
