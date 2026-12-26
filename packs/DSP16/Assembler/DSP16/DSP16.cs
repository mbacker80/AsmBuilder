using System;
using System.Runtime.InteropServices;
namespace Processors
{
    public static unsafe partial class DSP16
    {
        [StructLayout(LayoutKind.Explicit, Size = 88)]
        public struct ICacheEntry
        {
            [FieldOffset(0)] public byte Index;
            [FieldOffset(1)] public byte ExtIndex;
            [FieldOffset(2)] public byte OperandCount;
            [FieldOffset(4)] public int Width;
            [FieldOffset(8)] public ushort Opcode;
            [FieldOffset(10)] public ushort Immediate;
            [FieldOffset(12)] public ushort Raw0;
            [FieldOffset(14)] public ushort Raw1;
            [FieldOffset(12)] public uint Raw32;
            [FieldOffset(12)] public byte Raw8;
            [FieldOffset(16)] public uint Reg0;
            [FieldOffset(20)] public uint Reg1;
            [FieldOffset(24)] public uint Reg2;
            [FieldOffset(28)] public uint Flags;
            [FieldOffset(32)] public uint Reserved;
            [FieldOffset(36)] public uint ExtReg0;
            [FieldOffset(40)] public uint ExtReg1;
            [FieldOffset(44)] public uint ExtReg2;
            [FieldOffset(48)] public uint PrimaryWriteMask;
            // Native DSP cache-head fields. Reverse owners are on the physical
            // instruction entry, never as a list on the compiled block.
            [FieldOffset(56)] public nint nativeEntry;
            [FieldOffset(64)] public byte cacheValid;
            [FieldOffset(65)] public byte isBlockHead;
            [FieldOffset(66)] public byte pageMayHoldCode;
            [FieldOffset(68)] public int ownerCount;
            [FieldOffset(72)] public int* blockOwners;
            [FieldOffset(80)] public int nativeCount;
            [FieldOffset(84)] public int nativeSlowOffset;
        }
        public struct AssemblyStruct { public string Instruction; public string Name; public string Processor; }
        public struct AssemblyForm { public byte Index; public ushort Value; public ushort Mask; public byte Width; }
        public const int INVALID = -1;
        public const int InstructionCount = 125;
        private static readonly byte[] OpcodeTable;
        public static readonly byte[] WidthTable;
        private static readonly GCHandle OpcodeTablePin;
        private static readonly GCHandle WidthPin;
        private static readonly byte* OpcodeTablePtr;
        private static readonly byte* WidthPtr;
        public static byte* NativeWidthTable => WidthPtr;
        static DSP16()
        {
            OpcodeTable = CreateOpcodeTable();
            WidthTable = CreateWidthTable();
            OpcodeTablePin = GCHandle.Alloc(OpcodeTable, GCHandleType.Pinned);
            WidthPin = GCHandle.Alloc(WidthTable, GCHandleType.Pinned);
            OpcodeTablePtr = (byte*)OpcodeTablePin.AddrOfPinnedObject();
            WidthPtr = (byte*)WidthPin.AddrOfPinnedObject();
        }
        private static readonly byte[] ExtensionTable = [
            0, 0, 0, 0, 1, 1, 1, 1, 2, 2, 2, 2, 3, 3, 3, 3,
            4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4, 4,
            5, 5, 5, 5, 6, 6, 6, 6, 5, 5, 5, 5, 6, 6, 6, 6,
            5, 5, 5, 5, 6, 6, 6, 6, 5, 5, 5, 5, 6, 6, 6, 6,
            7, 7, 7, 7, 8, 8, 8, 8, 7, 7, 7, 7, 8, 8, 8, 8,
            7, 7, 7, 7, 8, 8, 8, 8, 7, 7, 7, 7, 8, 8, 8, 8,
            7, 7, 7, 7, 8, 8, 8, 8, 7, 7, 7, 7, 8, 8, 8, 8,
            7, 7, 7, 7, 8, 8, 8, 8, 7, 7, 7, 7, 8, 8, 8, 8,
            9, 9, 10, 10, 11, 11, 12, 12, 13, 13, 14, 14, 15, 15, 16, 16,
            9, 9, 10, 10, 11, 11, 12, 12, 13, 13, 14, 14, 15, 15, 16, 16,
            9, 9, 10, 10, 11, 11, 12, 12, 13, 13, 14, 14, 15, 15, 16, 16,
            9, 9, 10, 10, 11, 11, 12, 12, 13, 13, 14, 14, 15, 15, 16, 16,
            21, 21, 21, 17, 22, 22, 22, 18, 23, 23, 23, 19, 24, 24, 24, 20,
            21, 21, 21, 17, 22, 22, 22, 18, 23, 23, 23, 19, 24, 24, 24, 20,
            21, 21, 21, 17, 22, 22, 22, 18, 23, 23, 23, 19, 24, 24, 24, 20,
            21, 21, 21, 17, 22, 22, 22, 18, 23, 23, 23, 19, 24, 24, 24, 20,
        ];
        private static readonly GCHandle ExtensionPin = GCHandle.Alloc(ExtensionTable, GCHandleType.Pinned);
        private static readonly byte* ExtensionPtr = (byte*)ExtensionPin.AddrOfPinnedObject();
        private static byte[] CreateOpcodeTable()
        {
            byte[] table = new byte[65536];
            for (int w = 0; w < 65536; w++)
            {
                int best = -1, bits = -1;
                for (int i = 0; i < EncodingForms.Length; i++)
                {
                    AssemblyForm form = EncodingForms[i];
                    if (((uint)w & form.Mask) != form.Value) continue;
                    int n = System.Numerics.BitOperations.PopCount((uint)form.Mask);
                    if (n > bits) { bits = n; best = form.Index; }
                }
                table[w] = (byte)(best + 1);
            }
            return table;
        }
        private static byte[] CreateWidthTable()
        {
            byte[] table = new byte[65536];
            for (int w = 0; w < 65536; w++)
            {
                int bits = -1, width = 0;
                for (int i = 0; i < EncodingForms.Length; i++)
                {
                    AssemblyForm form = EncodingForms[i];
                    if (((uint)w & form.Mask) != form.Value) continue;
                    int n = System.Numerics.BitOperations.PopCount((uint)form.Mask);
                    if (n > bits) { bits = n; width = form.Width; }
                }
                table[w] = (byte)width;
            }
            return table;
        }
    }
}
