using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Processors
{
    public static unsafe partial class R5900
    {
        // Shared 672-entry opcode lookup. No instance or explicit setup pass.
        // A zero entry is unknown; values 1..263 are instruction index + 1.
        private static readonly ushort[] OpcodeTable =
        [
                0x8040, 0x80A0, 0x0043, 0x0044, 0x0012, 0x0020, 0x001A, 0x0018, 0x0005, 0x0006, 0x00E2, 0x00E3,
                0x0009, 0x007C, 0x0107, 0x004F, 0x80C0, 0x8140, 0x0000, 0x0000, 0x0013, 0x0021, 0x001B, 0x0019,
                0x002D, 0x002E, 0x004A, 0x004B, 0x81C0, 0x0000, 0x004E, 0x00E5, 0x0047, 0x004C, 0x0052, 0x0050,
                0x0048, 0x004D, 0x0053, 0x0054, 0x00DA, 0x00DE, 0x00F1, 0x00EF, 0x00DC, 0x00DD, 0x00F2, 0x0027,
                0x0000, 0x0051, 0x0000, 0x00C2, 0x0000, 0x0000, 0x0000, 0x0049, 0x0000, 0x00F0, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x00DB, 0x00DF, 0x0000, 0x00E9, 0x00E7, 0x00E0, 0x0000, 0x00EA, 0x00E8,
                0x0046, 0x0045, 0x0066, 0x0065, 0x00F5, 0x0022, 0x0000, 0x8080, 0x005E, 0x006B, 0x0060, 0x006D,
                0x0038, 0x0000, 0x003E, 0x003B, 0x0074, 0x0076, 0x0031, 0x0034, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0002, 0x0007, 0x00EB, 0x00EE, 0x0008, 0x007B, 0x0106, 0x007A, 0x0062, 0x006F, 0x00E1, 0x00E4,
                0x002C, 0x002F, 0x003F, 0x0040, 0x00F8, 0x00FB, 0x0100, 0x0103, 0x00F6, 0x0000, 0x0104, 0x0000,
                0x0036, 0x0000, 0x003C, 0x0039, 0x0037, 0x0000, 0x003D, 0x003A, 0x00F3, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x00F4, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x001C, 0x0014, 0x001F, 0x0017, 0x0000, 0x0000, 0x0000, 0x0000,
                0x00F9, 0x00FA, 0x0101, 0x0102, 0x00F7, 0x0000, 0x0105, 0x0000, 0x001D, 0x0015, 0x001E, 0x0016,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0070, 0x0071, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x005C, 0x0000, 0x0000, 0x0000, 0x0069, 0x0000, 0x0000, 0x0000, 0x80E0, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x8100, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x000A, 0x000C, 0x000B, 0x000D,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x00FD, 0x00FE, 0x0000, 0x0000, 0x0000, 0x00FF, 0x0000,
                0x00FC, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0042, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0041, 0x0030, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x005D, 0x0000, 0x0028, 0x0000,
                0x006A, 0x0000, 0x0029, 0x0000, 0x81A0, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x8160, 0x0000, 0x0000, 0x0000, 0x002A, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0003, 0x00EC, 0x0072, 0x0032, 0x00E6, 0x0001, 0x0064, 0x0078,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x00D9, 0x0000, 0x0004, 0x00ED, 0x0073, 0x0000, 0x0056, 0x0067, 0x0058, 0x0068,
                0x0000, 0x0000, 0x0000, 0x0000, 0x002B, 0x0000, 0x0000, 0x0000, 0x005B, 0x0063, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0024, 0x0000, 0x0023, 0x0000, 0x0026, 0x0000, 0x0025, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x000E, 0x0010, 0x000F, 0x0011,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0055, 0x0059, 0x0000, 0x0000, 0x00A5, 0x0000, 0x0000, 0x0000,
                0x8220, 0x8240, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x005F, 0x006C, 0x0061, 0x006E,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0075, 0x0077, 0x0033, 0x0035, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0057, 0x005A, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x8200, 0x8260, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x8280, 0x00B7, 0x0000, 0x0000, 0x00C5, 0x0000, 0x00CB, 0x00C8,
                0x0000, 0x0000, 0x0000, 0x0000, 0x00C7, 0x0000, 0x00CD, 0x00CA, 0x0000, 0x007E, 0x008C, 0x00B3,
                0x0088, 0x007D, 0x008B, 0x00B2, 0x0000, 0x0000, 0x008A, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0086, 0x00D5, 0x00A0, 0x0000, 0x0085, 0x00D4, 0x009F, 0x0000, 0x0084, 0x00D3, 0x009E, 0x00D8,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0087, 0x00D6, 0x008F, 0x00AA, 0x0080, 0x00CF, 0x008E, 0x00A9,
                0x007F, 0x00CE, 0x008D, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0083, 0x00D2, 0x009D, 0x00C1,
                0x0082, 0x00D1, 0x009C, 0x00C0, 0x0081, 0x00D0, 0x009B, 0x00BF, 0x0000, 0x0000, 0x009A, 0x00BE,
                0x00A8, 0x0000, 0x00C6, 0x00CC, 0x00B5, 0x0000, 0x0000, 0x0000, 0x00AB, 0x00B1, 0x00A4, 0x0000,
                0x00BB, 0x0095, 0x0091, 0x0000, 0x00A6, 0x00A1, 0x0089, 0x00D7, 0x00B4, 0x00A2, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0098, 0x00C3, 0x00B9, 0x0093, 0x0099, 0x00C4, 0x00A7, 0x0000, 0x0000, 0x00C9,
                0x0000, 0x0000, 0x0000, 0x0000, 0x00B6, 0x00B8, 0x00A3, 0x0000, 0x00BA, 0x0094, 0x0092, 0x0000,
                0x0000, 0x0000, 0x00BD, 0x00BC, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0096, 0x0090,
                0x0000, 0x0000, 0x0097, 0x0000, 0x00AD, 0x00B0, 0x00AF, 0x00AC, 0x00AE, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000,
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000
        ];

        private static readonly GCHandle OpcodeTablePin = GCHandle.Alloc(OpcodeTable, GCHandleType.Pinned);
        private static readonly ushort* OpcodeTablePtr = (ushort*)OpcodeTablePin.AddrOfPinnedObject();

        private static readonly byte[] RegisterCounts;
        private static readonly GCHandle RegisterCountsPin;
        private static readonly byte* RegisterCountsPtr;

        static R5900()
        {
            RegisterCounts = new byte[Instructions.Length];
            for (int i = 0; i < RegisterCounts.Length; i++) RegisterCounts[i] = (byte)Instructions[i].RegisterCount;
            RegisterCountsPin = GCHandle.Alloc(RegisterCounts, GCHandleType.Pinned);
            RegisterCountsPtr = (byte*)RegisterCountsPin.AddrOfPinnedObject();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(uint u32)
        {
            ushort* table = OpcodeTablePtr;
            int opcode = (int)(u32 >> 26);
            ushort entry = table[opcode];

            // Direct leaf: one lookup, one signed comparison. The packed table
            // stores index+1; zero means missing, negative short means subtree.
            if ((short)entry > 0)
                return entry - 1;

            // Subtables have fixed addresses in the embedded blob. No pointer
            // decoding, masking, or indirect subtree traversal is required.
            switch (opcode)
            {
                case 0x00: // SPECIAL: function, optional shift amount
                    {
                        int function = (int)(u32 & 0x3F);
                        if (function == 0x0F)
                            return table[128 + (int)((u32 >> 6) & 0x1F)] - 1;
                        return table[64 + function] - 1;
                    }

                case 0x01: // REGIMM: rt
                    return table[160 + (int)((u32 >> 16) & 0x1F)] - 1;

                case 0x10: // COP0: rs, optionally rt or function
                    {
                        int rs = (int)((u32 >> 21) & 0x1F);
                        if (rs == 0x08)
                            return table[224 + (int)((u32 >> 16) & 0x1F)] - 1;
                        if (rs == 0x10)
                            return table[256 + (int)(u32 & 0x3F)] - 1;
                        return table[192 + rs] - 1;
                    }

                case 0x11: // COP1: rs, optionally rt or function
                    {
                        int rs = (int)((u32 >> 21) & 0x1F);
                        if (rs == 0x08)
                            return table[416 + (int)((u32 >> 16) & 0x1F)] - 1;
                        if (rs == 0x10)
                            return table[352 + (int)(u32 & 0x3F)] - 1;
                        return table[320 + rs] - 1;
                    }

                case 0x1C: // MMI: function, optionally shift amount
                    {
                        int function = (int)(u32 & 0x3F);
                        switch (function)
                        {
                            case 0x08: return table[544 + (int)((u32 >> 6) & 0x1F)] - 1;
                            case 0x09: return table[576 + (int)((u32 >> 6) & 0x1F)] - 1;
                            case 0x28: return table[512 + (int)((u32 >> 6) & 0x1F)] - 1;
                            case 0x29: return table[608 + (int)((u32 >> 6) & 0x1F)] - 1;
                            case 0x30: return table[640 + (int)((u32 >> 6) & 0x1F)] - 1;
                            default: return table[448 + function] - 1;
                        }
                    }

                case 0x12: // COP2 macro
                case 0x36: // LQC2
                case 0x3E: // SQC2
                    return -2;

                default:
                    return -1;
            }
        }
        public static string Disassemble(uint u32)
        {
            if (u32 == 0)
                return "nop";

            int index = Fetch(u32);

            if (index == -1)
                return "Uknown instruction";
            if (index == -2)
                return MacroAsm.Disassemble(u32);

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
                        syn1 = syn1.Replace(Instructions[index].RegOrder[i], GetRegister(Instructions[index].RegOrder[i], regs[i], Instructions[index].Processor));
                }

                if (syn2 != "")
                {
                    syn2 = syn2.Replace(Instructions[index].RegOrder[i], GetRegister(Instructions[index].RegOrder[i], regs[i], Instructions[index].Processor));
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

            regs[0] = (int)(((int)u32 >> (int)Instructions[index].RegShiftAmount[0]) & (int)Instructions[index].RegMask[0]);
            regs[1] = (int)(((int)u32 >> (int)Instructions[index].RegShiftAmount[1]) & (int)Instructions[index].RegMask[1]);
            regs[2] = (int)(((int)u32 >> (int)Instructions[index].RegShiftAmount[2]) & (int)Instructions[index].RegMask[2]);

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

            // Explicit-layout aliases: Fs/Rd, Ft/Rt, Fd/Sa and the raw
            // 16-bit Imm/uImm representation. No duplicate stores are needed.
            icache->Imm = unchecked((short)(u32 & 0xFFFF));

            // J/JAL target field.
            uint target = (u32 & 0x03FFFFFFu) * 4;
            icache->iTarget = (int)((target & ~baseAddress) / 4);
            icache->ReturnAddress = unchecked((int)((icache->iIndex << 2) | baseAddress) + 8);

            icache->iAddress = (uint)((icache->iIndex << 2) | baseAddress);

            // Branch Targeting
            icache->bTarget = (icache->iIndex + 1) + icache->Imm;

            //xcache.Exec = ee.ExecTable[index];

            icache->isPolling = false;

            return RegisterCountsPtr[index];
        }
    }
}
