using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class SH2
    {
        [StructLayout(LayoutKind.Explicit, Size = 24)]
        public struct ICacheEntry
        {
            [FieldOffset(0)] public byte Index;
            [FieldOffset(1)] public byte Form;
            [FieldOffset(2)] public byte Width;
            [FieldOffset(4)] public uint Raw32;
            [FieldOffset(4)] public byte Raw8;
            [FieldOffset(8)] public uint Reg0;
            [FieldOffset(12)] public uint Reg1;
            [FieldOffset(16)] public uint Reg2;
            [FieldOffset(20)] public uint Reg3;
        }

        public struct AssemblyStruct
        {
            public string Instruction;
            public string Name;
            public string Processor;
            public AssemblyForm[] Syntaxes;
        }

        public struct AssemblyForm
        {
            public string Syntax;
            public string BinValue;
            public string BinMask;
            public uint u32Value;
            public uint u32Mask;
            public int s32Value;
            public int s32Mask;
            public string[] Fields;
            public int[] FieldSize;
            public int RegisterCount;
            public uint[] RegShiftAmount;
            public uint[] RegMask;
            public string[] RegOrder;
            public byte Length;
            public bool IsOfficial;
        }

    }
}
