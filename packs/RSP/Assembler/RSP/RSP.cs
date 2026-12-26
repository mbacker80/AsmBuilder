using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class RSP
    {
        // 64 bytes, as the VR4300's: the first 40 are the decode; the rest is the
        // recompiler's (the compiled block headed here, the blocks that contain this
        // instruction, and the entry's freshness and eligibility flags).
        [StructLayout(LayoutKind.Explicit, Size = 64)]
        public unsafe struct ICacheEntry
        {
            [FieldOffset(0)] public ushort Index;
            [FieldOffset(2)] public byte Width;
            [FieldOffset(3)] public byte Flags;
            
            [FieldOffset(4)] public uint Raw32;
            [FieldOffset(4)] public byte Raw8;
            [FieldOffset(8)] public uint PC;
            [FieldOffset(12)] public uint Target;
            [FieldOffset(16)] public ushort uImm;
            [FieldOffset(18)] public short Imm;
            [FieldOffset(20)] public byte Rs;
            [FieldOffset(21)] public byte Rt;
            [FieldOffset(22)] public byte Rd;
            [FieldOffset(23)] public byte Sa;
            [FieldOffset(24)] public byte Fs;
            [FieldOffset(25)] public byte Ft;
            [FieldOffset(26)] public byte Fd;
            [FieldOffset(27)] public byte Element;
            [FieldOffset(28)] public byte Vd;
            [FieldOffset(29)] public byte Vs;
            [FieldOffset(30)] public byte Vt;
            [FieldOffset(31)] public sbyte VectorOffset;
            [FieldOffset(32)] public uint ScalarReadMask;
            [FieldOffset(36)] public uint Flags2;

            [FieldOffset(40)] public IntPtr x86DelegatePtr;
            [FieldOffset(48)] public int* blockOwners;
            [FieldOffset(56)] public int ownerCount;
            [FieldOffset(60)] public bool cacheValid;
            [FieldOffset(61)] public bool canJIT;
            [FieldOffset(62)] public bool isBlockHead;
            [FieldOffset(63)] public bool isBlockJit;
        }

        public struct AssemblyStruct
        {
            public string Instruction;
            public string Name;
            public string Processor;
        }

        public struct AssemblyForm
        {
            public ushort Index;
            public uint Value;
            public uint Mask;
            public byte Kind;
            public string Syntax;
        }

        public const int INVALID = -1;
        public const byte DelayedScalarResult = 1;
        public const byte PipelineLoad = 2;
        public const byte PipelineStore = 4;
        public const int InstructionCount = 123;
        private static readonly ushort[] Primary =
        [
            0, 0, 18, 19, 7, 14, 11, 10, 2, 3, 58, 59,
            6, 48, 123, 36, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 22, 27, 39, 38,
            23, 28, 40, 0, 49, 53, 75, 74, 0, 0, 76, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0,
        ];
        private static readonly ushort[] Special =
        [
            55, 0, 66, 64, 56, 0, 67, 65, 21, 20, 0, 0,
            0, 15, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 1, 4, 71, 72,
            5, 47, 122, 46, 0, 0, 57, 60, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0,
        ];
        private static readonly ushort[] RegImm =
        [
            12, 8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 13, 9, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0,
        ];
        private static readonly ushort[] VectorFunction =
        [
            101, 103, 114, 102, 98, 99, 100, 97, 88, 90, 113, 89,
            92, 93, 94, 91, 79, 119, 0, 78, 80, 120, 0, 0,
            0, 0, 0, 0, 0, 118, 0, 0, 87, 85, 105, 86,
            83, 82, 84, 96, 81, 104, 109, 107, 121, 108, 0, 0,
            110, 112, 111, 95, 115, 117, 116, 106, 0, 0, 0, 0,
            0, 0, 0, 0,
        ];
        private static readonly ushort[] VectorLoad =
        [
            24, 34, 30, 25, 32, 33, 31, 37, 29, 26, 41, 35,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0,
        ];
        private static readonly ushort[] VectorStore =
        [
            50, 69, 61, 51, 63, 68, 62, 73, 54, 52, 77, 70,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0,
        ];

        private static readonly GCHandle[] TablePins;
        private static readonly ushort* PrimaryPtr, SpecialPtr, RegImmPtr;
        private static readonly ushort* VectorFunctionPtr;
        private static readonly ushort* VectorLoadPtr;
        private static readonly ushort* VectorStorePtr;

        static RSP()
        {
            ushort[][] arrays = [Primary, Special, RegImm, VectorFunction, VectorLoad, VectorStore];
            TablePins = new GCHandle[arrays.Length];
            for (int i = 0; i < arrays.Length; i++) TablePins[i] = GCHandle.Alloc(arrays[i], GCHandleType.Pinned);
            PrimaryPtr = (ushort*)TablePins[0].AddrOfPinnedObject();
            SpecialPtr = (ushort*)TablePins[1].AddrOfPinnedObject();
            RegImmPtr = (ushort*)TablePins[2].AddrOfPinnedObject();
            VectorFunctionPtr = (ushort*)TablePins[3].AddrOfPinnedObject();
            VectorLoadPtr = (ushort*)TablePins[4].AddrOfPinnedObject();
            VectorStorePtr = (ushort*)TablePins[5].AddrOfPinnedObject();
        }

    }
}
