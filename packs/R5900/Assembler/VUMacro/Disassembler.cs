using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Processors
{
    public static partial class MacroAsm
    {
        // Shared fixed opcode table; no object and no explicit initializer.
        private static readonly ushort[] OpcodeTable =
        [
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0007, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x000A, 0x0000, 0x0017, 0x0018, 0x0019, 0x0016, 0x007F, 0x0080, 0x0081, 0x007E, 
                0x003A, 0x003B, 0x003C, 0x0039, 0x0057, 0x0058, 0x0059, 0x0056, 0x0040, 0x0041, 0x0042, 0x003F, 
                0x0047, 0x0048, 0x0049, 0x0046, 0x0066, 0x0067, 0x0068, 0x0065, 0x0064, 0x003E, 0x0063, 0x0045, 
                0x0015, 0x0038, 0x0014, 0x0037, 0x007D, 0x0055, 0x007C, 0x0054, 0x000C, 0x002F, 0x005B, 0x003D, 
                0x0074, 0x004C, 0x0000, 0x0044, 0x0022, 0x0027, 0x0023, 0x0000, 0x0024, 0x0026, 0x0000, 0x0000, 
                0x001A, 0x001B, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0008, 0x0005, 0x0000, 
                0x0000, 0x0009, 0x0006, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0011, 0x0079, 0x0034, 0x0051, 0x0029, 0x001E, 0x0060, 0x005E, 
                0x000F, 0x0077, 0x000D, 0x0075, 0x004A, 0x002E, 0x001D, 0x005A, 0x006E, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0012, 0x007A, 0x0035, 0x0052, 0x002C, 0x0021, 0x0061, 0x000B, 0x0032, 0x004F, 0x0030, 0x004D, 
                0x004B, 0x0072, 0x0073, 0x0043, 0x006C, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0013, 0x007B, 0x0036, 0x0053, 
                0x002A, 0x001F, 0x0062, 0x005D, 0x000E, 0x0076, 0x005C, 0x0000, 0x0000, 0x002D, 0x006F, 0x0025, 
                0x006D, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0010, 0x0078, 0x0033, 0x0050, 0x002B, 0x0020, 0x005F, 0x001C, 
                0x0031, 0x004E, 0x0000, 0x0069, 0x0000, 0x0071, 0x0082, 0x0028, 0x0070, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x006A, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x006B, 0x0000, 0x0001, 0x0003, 0x0002, 0x0004, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 
                0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000, 0x0000
        ];

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int Fetch(uint u32)
        {
            int opcode = (int)(u32 >> 26);
            int index = OpcodeTable[opcode] - 1;
            if (index >= 0) return index;
            if (opcode != 0x12) return -1;

            int rs = (int)((u32 >> 21) & 0x1F);
            if (rs == 0x08)
            {
                index = OpcodeTable[128 + rs] - 1;
                if (index >= 0) return index;
                return OpcodeTable[352 + (int)((u32 >> 16) & 0x1F)] - 1;
            }
            if (rs >= 0x10)
            {
                int l6 = (int)(u32 & 0x3F);
                index = OpcodeTable[64 + l6] - 1;
                if (index >= 0) return index;
                if ((uint)(l6 - 60) < 4)
                {
                    index = OpcodeTable[160 + ((l6 - 60) << 5) + (int)((u32 >> 6) & 0x1F)] - 1;
                    if (index >= 0) return index;
                }
                if (rs == 0x10) return -1;
            }

            index = OpcodeTable[128 + rs] - 1;
            if (index >= 0) return index;
            if (rs == 0x1E)
                return OpcodeTable[288 + (int)(u32 & 0x3F)] - 1;
            return -1;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MacroOPCacheEntry
        {
            public uint u32;
            public short Index;

            // CPU Specifier
            //  0 = EE
            //  2 = COP2
            public byte cpuType;

            // EE decoded fields
            public byte Rs;
            public byte Rt;
            public byte Rd;
            public byte Sa;

            // COP1/COP2-style decoded fields
            public byte Fs;
            public byte Ft;
            public byte Fd;

            public short Imm;
            public ushort uImm;
            public uint Raw;

            // Jump Targets and Addressing
            public int bTarget;
            public int iTarget;
            public uint Target;

            // VU0 macro cached dispatch
            public short MacroIndex;

            // VU macro decoded fields
            public byte MacroDest;   // xyzw mask
            public byte MacroBc;     // x/y/z/w broadcast or component selector

            public byte MacroFsf;    // fs component selector
            public byte MacroFtf;    // ft component selector

            public byte MacroId;     // VI dest
            public byte MacroIs;     // VI source
            public byte MacroIt;     // VI target/source

            public byte MacroImm5;
            public ushort MacroImm15;

            public short MacroOffset16;
        }


        public static string Disassemble(uint u32)
        {
            MacroOPCacheEntry macro = default;
            int index = Fetch(u32);
            if (index < 0 || DecodeMacroOp(u32, index, ref macro) < 0)
                return "Invalid Macro";

            string syntax = Instructions[index].Syntax;
            int space = syntax.IndexOf(' ');
            string[] name = (space < 0 ? syntax : syntax[..space]).Split('.');
            StringBuilder text = new(name[0].ToLowerInvariant());
            if (name.Length > 1)
            {
                if (name[1] == "dest")
                {
                    // The fields written. None is a legal encoding too: a bare dot.
                    text.Append('.');
                    for (int i = 0; i < 4; i++)
                        if ((macro.MacroDest & 8 >> i) != 0) text.Append("xyzw"[i]);
                }
                // .i waits for VU0; bit 0 clear does not.
                else if (name[1] != "i" || (u32 & 1) != 0) text.Append('.').Append(name[1]);
            }
            if (space < 0)
                return text.ToString();

            string[] operands = syntax[(space + 1)..].Split(',', StringSplitOptions.TrimEntries);
            for (int i = 0; i < operands.Length; i++)
                text.Append(i == 0 ? " " : ", ").Append(OperandText(operands[i], name[0], in macro));
            return text.ToString();
        }

        private static string OperandText(string field, string name, in MacroOPCacheEntry macro) => field switch
        {
            "ACCdest" or "ACCxyz" => "ACC",
            "fddest" or "fdxyz" => $"vf{macro.Fd}",
            "fsdest" or "fsxyz" => $"vf{macro.Fs}",
            "ftdest" or "ftxyz" or "ft" => $"vf{macro.Ft}",
            // Broadcast: the field is the last letter of the name.
            "ftx" or "ftw" => $"vf{macro.Ft}{name[^1]}",
            "fsfsf" => $"vf{macro.Fs}{"xyzw"[macro.MacroFsf]}",
            "ftftf" => $"vf{macro.Ft}{"xyzw"[macro.MacroFtf]}",
            // The transfers have the VU register in rd: a float one, or one of the 32 control registers.
            "fd" => $"vf{macro.Rd}",
            "id" when name is "CFC2" or "CTC2" => $"vi{macro.Rd}",
            "id" => $"vi{macro.MacroId}",
            "is" => $"vi{macro.MacroIs}",
            "it" => $"vi{macro.MacroIt}",
            "(is)dest" => $"(vi{macro.MacroIs})",
            "(is++)dest" => $"(vi{macro.MacroIs}++)",
            "(--is)dest" => $"(--vi{macro.MacroIs})",
            "(it++)dest" => $"(vi{macro.MacroIt}++)",
            "(--it)dest" => $"(--vi{macro.MacroIt})",
            "VI27" => "vi27",
            "rt" => R5900.GetEERegStr(macro.Rt),
            "Imm5" => ((sbyte)(macro.MacroImm5 << 3) >> 3).ToString(),
            "Imm15" => $"${macro.MacroImm15 << 3:X4}", // the microprogram's address, not its 64-bit word
            "offset" => $"${macro.uImm:X4}",
            "offset(base)" => $"${macro.uImm:X4}({R5900.GetEERegStr(macro.Rs)})",
            _ => field // I, Q, R
        };

        private static int DecodeMacroOp(uint u32, int index, ref MacroOPCacheEntry macroOp)
        {
            if (index < 0) return -1;
            if (index >= Instructions.Length) return -1;

            macroOp.u32 = u32;
            macroOp.Raw = u32;

            // EE instruction index remains COP2 marker.
            macroOp.Index = -2;

            // VU macro instruction index/table dispatch.
            macroOp.MacroIndex = (short)index;

            // Normal MIPS/COP2 register fields.
            macroOp.Rs = (byte)((u32 >> 21) & 0x1F);
            macroOp.Rt = (byte)((u32 >> 16) & 0x1F);
            macroOp.Rd = (byte)((u32 >> 11) & 0x1F);
            macroOp.Sa = (byte)((u32 >> 6) & 0x1F);

            // VU float register fields.
            macroOp.Ft = (byte)((u32 >> 16) & 0x1F);
            macroOp.Fs = (byte)((u32 >> 11) & 0x1F);
            macroOp.Fd = (byte)((u32 >> 6) & 0x1F);

            // Branch/load/store immediates.
            macroOp.Imm = unchecked((short)(u32 & 0xFFFF));
            macroOp.uImm = (ushort)(u32 & 0xFFFF);
            macroOp.MacroOffset16 = unchecked((short)(u32 & 0xFFFF));

            // VU dest mask: x/y/z/w.
            macroOp.MacroDest = (byte)((u32 >> 21) & 0x0F);

            // Broadcast/component selectors.
            macroOp.MacroBc = (byte)(u32 & 0x03);
            macroOp.MacroFsf = (byte)((u32 >> 21) & 0x03);
            macroOp.MacroFtf = (byte)((u32 >> 23) & 0x03);

            // VI register fields.
            macroOp.MacroIt = (byte)((u32 >> 16) & 0x0F);
            macroOp.MacroIs = (byte)((u32 >> 11) & 0x0F);
            macroOp.MacroId = (byte)((u32 >> 6) & 0x0F);

            // VI immediate / VCALLMS immediate.
            macroOp.MacroImm5 = (byte)((u32 >> 6) & 0x1F);
            macroOp.MacroImm15 = (ushort)((u32 >> 6) & 0x7FFF);

            return 0;
        }

        public static unsafe int FetchRegs(uint u32, int index, ref R5900.ICacheEntry icache, uint baseAddress)
        {
            if (index < 0) return -1;
            if (index >= Instructions.Length) return -1;

            icache.u32 = u32;
            
            // EE instruction index remains COP2 marker.
            icache.Index = -2;

            // VU macro instruction index/table dispatch.
            icache.MacroIndex = (short)index;
            //xcache.MacroExec = ee.VectorUnit0.MacroTable[index];

            // Normal MIPS/COP2 register fields.
            icache.Rs = (byte)((u32 >> 21) & 0x1F);
            icache.Rt = (byte)((u32 >> 16) & 0x1F);
            icache.Rd = (byte)((u32 >> 11) & 0x1F);
            icache.Sa = (byte)((u32 >> 6) & 0x1F);

            // Explicit-layout aliases: Ft/Rt, Fs/Rd, Fd/Sa/MacroImm5,
            // and the shared raw 16-bit Imm/uImm/MacroOffset16 representation.
            icache.Imm = unchecked((short)(u32 & 0xFFFF));

            // VU dest mask: x/y/z/w.
            icache.MacroDest = (byte)((u32 >> 21) & 0x0F);

            // Broadcast/component selectors.
            icache.MacroFsf = (byte)((u32 >> 21) & 0x03);
            icache.MacroFtf = (byte)((u32 >> 23) & 0x03);

            // VI register fields.
            icache.MacroIt = (byte)((u32 >> 16) & 0x0F);
            icache.MacroIs = (byte)((u32 >> 11) & 0x0F);
            icache.MacroId = (byte)((u32 >> 6) & 0x0F);

            // VI immediate / VCALLMS immediate.
            icache.MacroImm15 = (ushort)((u32 >> 6) & 0x7FFF);

            // Not used by macro, but keep consistent with EE cache.
            uint target = (u32 & 0x03FFFFFFu) * 4;
            icache.iTarget = (int)((target & ~baseAddress) / 4);

            // Derive position-relative fields from this entry's OWN index, exactly as
            // MIPS/R5900 FetchRegs does. The recompiler decodes ahead of execution, so
            // runState->GlobalIndex / ee.Position are the block head, not this instruction:
            // taking them made every BC2 branch target resolve relative to the wrong PC.
            icache.ReturnAddress = unchecked((int)((icache.iIndex << 2) | baseAddress) + 8);
            icache.iAddress = (uint)((icache.iIndex << 2) | baseAddress);
            icache.bTarget = (icache.iIndex + 1) + icache.Imm;

            return 0;
        }
    }
}
