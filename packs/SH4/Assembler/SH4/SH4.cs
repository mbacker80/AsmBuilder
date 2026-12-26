using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class SH4
    {
        // Native SH4 dispatch/invalidation uses this exact 64-byte stride. Keep the four
        // one-byte dispatch gates adjacent: emitted x64 compares them as one 0x01010101 dword.
        [StructLayout(LayoutKind.Explicit, Size = 64)]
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

            // Recompiler metadata (the interpreter uses none of it).
            [FieldOffset(24)] public bool cacheValid;
            [FieldOffset(25)] public bool canJIT;
            [FieldOffset(26)] public bool isBlockHead;
            [FieldOffset(27)] public bool isBlockJit;
            // First instruction of a loop that only polls memory (X86BlockScanner).
            [FieldOffset(28)] public bool isPolling;
            // On the first entry of each 2048-entry (4 KB) page only: set once any entry of the
            // page was decoded. Never cleared but by clearing the whole cache.
            [FieldOffset(29)] public byte pageMayHoldCode;
            // A literal-pool halfword that was rewritten after a block compiled it in: it is
            // data, and blocks load it from then on.
            [FieldOffset(30)] public bool literalRewritten;

            // The block heads that own this halfword (JITx86.OwnerStore).
            [FieldOffset(32)] public int* blockOwners;
            [FieldOffset(40)] public int ownerCount;
            [FieldOffset(44)] public int iIndex;
            // Branch target (BT/BF/BT.S/BF.S) and BRA/BSR target as cache indices.
            [FieldOffset(48)] public int bTarget;
            [FieldOffset(52)] public int iTarget;
            [FieldOffset(56)] public IntPtr x86DelegatePtr;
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
