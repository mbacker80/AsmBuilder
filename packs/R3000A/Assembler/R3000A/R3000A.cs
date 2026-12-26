using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;

namespace Processors
{
    public static partial class R3000A
    {
        // One decoded instruction (see R5900.ICacheEntry): the interpreter's, or the
        // recompiler's own while it compiles.
        [StructLayout(LayoutKind.Explicit, Size = 40)]
        public unsafe struct ICacheEntry
        {
            [FieldOffset(0)] public int iIndex;
            [FieldOffset(4)] public uint u32;
            [FieldOffset(4)] public uint Raw32;
            [FieldOffset(4)] public byte Raw8;
            [FieldOffset(8)] public short Index;
            // The interpreter's polling loops.
            [FieldOffset(10)] public bool isPolling;
            // An interpreter that decodes in place marks the entry decoded.
            [FieldOffset(11)] public bool cacheValid;
            [FieldOffset(12)] public int pollStart;
            [FieldOffset(16)] public int pollEnd;
            [FieldOffset(20)] public byte Rs;
            [FieldOffset(21)] public byte Rt;
            [FieldOffset(22)] public byte Rd;
            [FieldOffset(23)] public byte Sa;
            [FieldOffset(24)] public byte Fs;
            [FieldOffset(25)] public byte Ft;
            [FieldOffset(26)] public byte Fd;
            [FieldOffset(28)] public short Imm;
            [FieldOffset(28)] public ushort uImm;
            [FieldOffset(32)] public int bTarget;
            [FieldOffset(36)] public int iTarget;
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
