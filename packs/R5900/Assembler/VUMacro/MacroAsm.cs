using System;
using System.Collections.Generic;
using System.Text;

namespace Processors
{
    public static partial class MacroAsm
    {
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
        }

        public struct OPTable
        {
            public int opType;
            public int count;

            public int index;

            public OPTable[] subs;
            public OPTable[] subsL6;
            public OPTable[] subsRS;
            public OPTable[] subsRT;
            public OPTable[] subsSA;
            public OPTable[] bc;
        }

    }
}
