using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Processors
{
    public static unsafe partial class R3000A
    {
        // Shared fixed opcode table; no object and no explicit initializer.
        private static readonly ushort[] OpcodeTable =
        [
                0x0000, 0x0000, 0x0015, 0x0016, 0x0009, 0x0010, 0x000D, 0x000C, 0x0002, 0x0003, 0x0032, 0x0033,
                0x0006, 0x002B, 0x004C, 0x001D, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0019, 0x001B, 0x001F, 0x001E,
                0x001A, 0x001C, 0x0020, 0x0000, 0x002D, 0x002E, 0x003C, 0x003B, 0x0000, 0x0000, 0x003D, 0x0012,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x002F, 0x0000, 0x0037, 0x0035, 0x0030, 0x0000, 0x0038, 0x0036,
                0x0018, 0x0017, 0x0000, 0x0000, 0x003E, 0x0011, 0x0000, 0x0000, 0x0022, 0x0025, 0x0023, 0x0026,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0027, 0x0028, 0x0013, 0x0014, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0001, 0x0004, 0x0039, 0x003A, 0x0005, 0x002A, 0x004B, 0x0029, 0x0000, 0x0000, 0x0031, 0x0034,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0041, 0x0044, 0x0045, 0x0048, 0x003F, 0x0000, 0x0049, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x000E, 0x000A, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0042, 0x0043, 0x0046, 0x0047, 0x0040, 0x0000, 0x004A, 0x0000,
                0x000F, 0x000B, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0021, 0x0000, 0x0000, 0x0000, 0x0024, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x002C, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0007, 0x0008, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000
        ];

        private static readonly GCHandle OpcodeTablePin = GCHandle.Alloc(OpcodeTable, GCHandleType.Pinned);
        private static readonly ushort* OpcodeTablePtr = (ushort*)OpcodeTablePin.AddrOfPinnedObject();

        private static readonly byte[] RegisterCounts;
        private static readonly GCHandle RegisterCountsPin;
        private static readonly byte* RegisterCountsPtr;

        static R3000A()
        {
            RegisterCounts = new byte[Instructions.Length];
            for (int i = 0; i < RegisterCounts.Length; i++) RegisterCounts[i] = (byte)Instructions[i].RegisterCount;
            RegisterCountsPin = GCHandle.Alloc(RegisterCounts, GCHandleType.Pinned);
            RegisterCountsPtr = (byte*)RegisterCountsPin.AddrOfPinnedObject();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(uint u32)
        {
            int opcode = (int)(u32 >> 26);
            int index = OpcodeTablePtr[opcode] - 1;
            if (index >= 0) return index;

            switch (opcode)
            {
                case 0x00: // SPECIAL
                    return OpcodeTablePtr[64 + (int)(u32 & 0x3F)] - 1;
                case 0x01: // REGIMM (RT)
                    return OpcodeTablePtr[128 + (int)((u32 >> 16) & 0x1F)] - 1;
                case 0x10: // COP0 (RS, then RT for branch)
                    {
                        int rs = (int)((u32 >> 21) & 0x1F);
                        index = OpcodeTablePtr[160 + rs] - 1;
                        if (index >= 0) return index;
                        if (rs == 0x08)
                            return OpcodeTablePtr[192 + (int)((u32 >> 16) & 0x1F)] - 1;
                        return -1;
                    }
                default:
                    return -1;
            }
        }

        public static string Disassemble(uint u32)
        {
            int index = Fetch(u32);

            if (index < 0)
                return "Uknown instruction";

            if (Instructions[index].RegisterCount == 0)
                return Instructions[index].Instruction.ToLower();

            int[] regs = new int[3];
            string syn1 = Instructions[index].Syntax;

            string syn2 = "";
            if (Instructions[index].RegDefault != null)
                syn2 = Instructions[index].Syntax2;

            FetchRegs(u32, index, ref regs);

            for (int i = 0; i < Instructions[index].RegOrder.Length; i++)
            {
                if (Instructions[index].RegOrder[i] != "")
                {
                    if (Instructions[index].RegOrder[i] == "target")
                        syn1 = syn1.Replace(Instructions[index].RegOrder[i], $"${regs[i] << 2:X8}");
                    else
                        syn1 = syn1.Replace(Instructions[index].RegOrder[i], GetRegister(Instructions[index].RegOrder[i], regs[i]));
                }

                if (syn2 != "")
                {
                    syn2 = syn2.Replace(Instructions[index].RegOrder[i], GetRegister(Instructions[index].RegOrder[i], regs[i]));

                    if (Instructions[index].RegOrder[i] == Instructions[index].RegDefault[1])
                    {
                        if (int.Parse(Instructions[index].RegDefault[0]) == regs[i])
                            syn2 = "";
                    }
                }
            }
            if (syn2 != "")
                return syn2.ToLower();


            return syn1.ToLower();
        }
        public static int FetchRegs(uint u32, int index, ref int[] regs)
        {
            if (index < 0) return -1;
            if (index >= Instructions.Length) return -1;

            regs[0] = ((int)u32 >> (int)Instructions[index].RegShiftAmount[0]) & (int)Instructions[index].RegMask[0];
            regs[1] = ((int)u32 >> (int)Instructions[index].RegShiftAmount[1]) & (int)Instructions[index].RegMask[1];
            regs[2] = ((int)u32 >> (int)Instructions[index].RegShiftAmount[2]) & (int)Instructions[index].RegMask[2];

            return Instructions[index].RegisterCount;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int FetchRegs(uint u32, int index, ICacheEntry* icache, uint baseAddress)
        {
            if (index < 0) return -1;
            if (index >= Instructions.Length) return -1;

            icache->u32 = u32;
            icache->Index = (short)index;

            icache->Rs = (byte)((u32 >> 21) & 0x1F);
            icache->Rt = (byte)((u32 >> 16) & 0x1F);
            icache->Rd = (byte)((u32 >> 11) & 0x1F);
            icache->Sa = (byte)((u32 >> 6) & 0x1F);

            // COP1 fields use the same bit positions as rd/rt/rs-style fields.
            icache->Fs = (byte)((u32 >> 11) & 0x1F);
            icache->Ft = (byte)((u32 >> 16) & 0x1F);
            icache->Fd = (byte)((u32 >> 6) & 0x1F);

            icache->Imm = unchecked((short)(u32 & 0xFFFF));
            icache->uImm = (ushort)(u32 & 0xFFFF);

            // J/JAL target field. Final PC region combine should happen in the op handler.
            uint target = (u32 & 0x03FFFFFFu) * 4;
            icache->iTarget = (int)((target &~ baseAddress) / 4);
            icache->bTarget = (icache->iIndex + 1) + icache->Imm;

            //xcache.Exec = iop.ExecTable[index];

            return RegisterCountsPtr[index];
        }
    }
}
