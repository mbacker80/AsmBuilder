using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;

namespace Processors
{
    public static partial class R5900
    {
        // One decoded instruction: what the interpreter's handlers (and the recompiler's
        // emitters, from their own decode) read. A CPU's interpreter keeps one per word it
        // executed; the recompiler's and the breakpoints' per-word state live in caches of their own.
        [StructLayout(LayoutKind.Explicit, Size = 52)]
        public unsafe struct ICacheEntry
        {
            [FieldOffset(0)] public int iIndex;
            [FieldOffset(4)] public uint iAddress;

            [FieldOffset(8)] public uint u32;
            [FieldOffset(8)] public uint Raw32;
            [FieldOffset(8)] public byte Raw8;
            [FieldOffset(12)] public short Index;

            // The interpreter's polling loops.
            [FieldOffset(14)] public bool isPolling;
            [FieldOffset(16)] public int pollStart;
            [FieldOffset(20)] public int pollEnd;

            // Aliases are identical raw instruction bits across EE and VU macro decoders.
            [FieldOffset(24)] public byte Rs;
            [FieldOffset(25)] public byte Rt;
            [FieldOffset(26)] public byte Rd;
            [FieldOffset(27)] public byte Sa;

            [FieldOffset(26)] public byte Fs; // same bits as Rd
            [FieldOffset(25)] public byte Ft; // same bits as Rt
            [FieldOffset(27)] public byte Fd; // same bits as Sa
            [FieldOffset(27)] public byte MacroImm5; // same bits as Sa and Fd

            [FieldOffset(28)] public short Imm;
            [FieldOffset(28)] public ushort uImm; // same low 16 bits, interpreted unsigned
            [FieldOffset(28)] public short MacroOffset16; // same low 16 bits as Imm and uImm

            [FieldOffset(30)] public short MacroIndex;

            [FieldOffset(32)] public int bTarget;
            [FieldOffset(36)] public int iTarget;
            [FieldOffset(40)] public int ReturnAddress;

            [FieldOffset(44)] public byte MacroDest;   // xyzw mask
            [FieldOffset(45)] public byte MacroFsf;    // fs component selector
            [FieldOffset(46)] public byte MacroFtf;    // ft component selector

            [FieldOffset(47)] public byte MacroId;     // VI dest
            [FieldOffset(48)] public byte MacroIs;     // VI source
            [FieldOffset(49)] public byte MacroIt;     // VI target/source

            [FieldOffset(50)] public ushort MacroImm15;
        }
        public struct AssemblyStruct
        {
            public string Instruction;
            public string Name;
            public string Syntax;
            public string Syntax2;
            public string Processor;

            public string BinValue;
            public string BinMask;

            public uint u32Value;
            public uint u32Mask;
            public int s32Value;
            public int s32Mask;

            public string[] Fields;
            public int[] FieldSize;

            public string[] RegDefault;

            public int RegisterCount;
            public uint[] RegShiftAmount;
            public uint[] RegMask;

            public string[] RegOrder;
        }

        public struct OPTable
        {
            public int opType;
            public int count;

            public int index;

            public OPTable[] subsL6;
            public OPTable[] subsRS;
            public OPTable[] subsRT;
            public OPTable[] subsSA;
        }

        public static readonly AssemblyStruct[] Instructions = MasterInstructionsTemplate;
    }
}
