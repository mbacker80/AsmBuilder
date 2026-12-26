using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class GTE
    {
        [StructLayout(LayoutKind.Explicit, Size = 32)]
        public struct ICacheEntry
        {
            [FieldOffset(0)] public byte Index;
            [FieldOffset(1)] public byte Width;
            [FieldOffset(2)] public byte Rs;
            [FieldOffset(3)] public byte Rt;
            
            [FieldOffset(4)] public uint Raw32;
            [FieldOffset(4)] public byte Raw8;
            [FieldOffset(8)] public uint Flags;
            [FieldOffset(12)] public uint Immediate;
            [FieldOffset(16)] public byte Rd;
            [FieldOffset(17)] public byte SF;
            [FieldOffset(18)] public byte LM;
            [FieldOffset(19)] public byte Matrix;
            [FieldOffset(20)] public byte Vector;
            [FieldOffset(21)] public byte Translation;
            [FieldOffset(22)] public byte FakeOpcode;
            [FieldOffset(23)] public byte Opcode;
            [FieldOffset(24)] public uint Reserved0;
            [FieldOffset(28)] public uint Reserved1;
        }
        public struct AssemblyStruct { public string Instruction; public string Name; public string Processor; }
        public const int INVALID = -1;
        public const int InstructionCount = 30;
        private static readonly byte[] CommandTable = [
            0, OpIndexes.ASM_RTPS + 1, 0, 0,
            0, 0, OpIndexes.ASM_NCLIP + 1, 0,
            0, 0, 0, 0,
            OpIndexes.ASM_OP + 1, 0, 0, 0,
            OpIndexes.ASM_DPCS + 1, OpIndexes.ASM_INTPL + 1, OpIndexes.ASM_MVMVA + 1, OpIndexes.ASM_NCDS + 1,
            OpIndexes.ASM_CDP + 1, 0, OpIndexes.ASM_NCDT + 1, 0,
            0, 0, 0, OpIndexes.ASM_NCCS + 1,
            OpIndexes.ASM_CC + 1, 0, OpIndexes.ASM_NCS + 1, 0,
            OpIndexes.ASM_NCT + 1, 0, 0, 0,
            0, 0, 0, 0,
            OpIndexes.ASM_SQR + 1, OpIndexes.ASM_DCPL + 1, OpIndexes.ASM_DPCT + 1, 0,
            0, OpIndexes.ASM_AVSZ3 + 1, OpIndexes.ASM_AVSZ4 + 1, 0,
            OpIndexes.ASM_RTPT + 1, 0, 0, 0,
            0, 0, 0, 0,
            0, 0, 0, 0,
            0, OpIndexes.ASM_GPF + 1, OpIndexes.ASM_GPL + 1, OpIndexes.ASM_NCCT + 1,
        ];
    }
}
