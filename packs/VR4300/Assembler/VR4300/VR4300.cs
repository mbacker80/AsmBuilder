using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class VR4300
    {
        // 64 bytes, so the native chain dispatcher indexes the cache with a shift. The
        // first 40 are the decode; the rest is the recompiler's: the compiled block
        // headed here (x86DelegatePtr, published last), the blocks that contain this
        // instruction (blockOwners, ownerCount -- the store and DMA invalidation list),
        // and the entry's freshness and eligibility flags.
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
            [FieldOffset(32)] public uint Condition;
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
        public const int InstructionCount = 207;
        private static readonly ushort[] Primary =
        [
            0, 0, 113, 114, 15, 29, 23, 21, 6, 7, 167, 168,
            10, 151, 207, 127, 0, 0, 0, 0, 16, 30, 24, 22,
            82, 83, 121, 122, 0, 0, 0, 0, 117, 123, 130, 128,
            118, 124, 131, 132, 156, 163, 182, 180, 161, 162, 183, 64,
            125, 129, 0, 0, 126, 120, 0, 119, 157, 181, 0, 0,
            158, 160, 0, 159,
        ];
        private static readonly ushort[] Special =
        [
            164, 0, 174, 172, 165, 0, 175, 173, 116, 115, 0, 0,
            185, 31, 0, 184, 135, 141, 136, 142, 99, 0, 105, 102,
            145, 146, 87, 90, 95, 96, 85, 86, 3, 8, 176, 179,
            9, 150, 206, 149, 0, 0, 166, 169, 81, 84, 106, 107,
            188, 191, 196, 199, 186, 0, 200, 0, 97, 0, 103, 100,
            98, 0, 104, 101,
        ];
        private static readonly ushort[] RegImm =
        [
            25, 17, 28, 20, 0, 0, 0, 0, 189, 190, 197, 198,
            187, 0, 201, 0, 26, 18, 27, 19, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0,
        ];
        private static readonly ushort[] Cop0Rs =
        [
            133, 91, 0, 0, 139, 93, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0,
        ];
        private static readonly ushort[] Cop0Function =
        [
            0, 193, 194, 0, 0, 0, 195, 0, 192, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            108, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0,
        ];
        private static readonly ushort[] Cop1Rs =
        [
            134, 92, 69, 0, 140, 94, 70, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0,
        ];
        private static readonly ushort[] Cop1Branch =
        [
            11, 13, 12, 14,
        ];
        private static readonly ushort[] Cop1S =
        [
            5, 178, 144, 89, 171, 2, 138, 148, 153, 203, 66, 110,
            155, 205, 68, 112, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 72, 0, 0,
            80, 75, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            35, 63, 33, 57, 51, 61, 49, 59, 55, 45, 53, 43,
            39, 41, 37, 47,
        ];
        private static readonly ushort[] Cop1D =
        [
            4, 177, 143, 88, 170, 1, 137, 147, 152, 202, 65, 109,
            154, 204, 67, 111, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 76, 0, 0, 0,
            79, 74, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            34, 62, 32, 56, 50, 60, 48, 58, 54, 44, 52, 42,
            38, 40, 36, 46,
        ];
        private static readonly ushort[] Cop1W =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 78, 73, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0,
        ];
        private static readonly ushort[] Cop1L =
        [
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 77, 71, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0,
        ];

        private static readonly GCHandle[] TablePins;
        private static readonly ushort* PrimaryPtr, SpecialPtr, RegImmPtr;
        private static readonly ushort* Cop0RsPtr;
        private static readonly ushort* Cop0FunctionPtr;
        private static readonly ushort* Cop1RsPtr;
        private static readonly ushort* Cop1BranchPtr;
        private static readonly ushort* Cop1SPtr;
        private static readonly ushort* Cop1DPtr;
        private static readonly ushort* Cop1WPtr;
        private static readonly ushort* Cop1LPtr;

        static VR4300()
        {
            ushort[][] arrays = [Primary, Special, RegImm, Cop0Rs, Cop0Function, Cop1Rs, Cop1Branch, Cop1S, Cop1D, Cop1W, Cop1L];
            TablePins = new GCHandle[arrays.Length];
            for (int i = 0; i < arrays.Length; i++) TablePins[i] = GCHandle.Alloc(arrays[i], GCHandleType.Pinned);
            PrimaryPtr = (ushort*)TablePins[0].AddrOfPinnedObject();
            SpecialPtr = (ushort*)TablePins[1].AddrOfPinnedObject();
            RegImmPtr = (ushort*)TablePins[2].AddrOfPinnedObject();
            Cop0RsPtr = (ushort*)TablePins[3].AddrOfPinnedObject();
            Cop0FunctionPtr = (ushort*)TablePins[4].AddrOfPinnedObject();
            Cop1RsPtr = (ushort*)TablePins[5].AddrOfPinnedObject();
            Cop1BranchPtr = (ushort*)TablePins[6].AddrOfPinnedObject();
            Cop1SPtr = (ushort*)TablePins[7].AddrOfPinnedObject();
            Cop1DPtr = (ushort*)TablePins[8].AddrOfPinnedObject();
            Cop1WPtr = (ushort*)TablePins[9].AddrOfPinnedObject();
            Cop1LPtr = (ushort*)TablePins[10].AddrOfPinnedObject();
        }

    }
}
