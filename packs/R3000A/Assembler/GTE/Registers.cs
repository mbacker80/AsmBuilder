using System;
namespace Processors
{
    public static unsafe partial class GTE
    {
        public static readonly string[] DataRegisters = ["VXY0", "VZ0", "VXY1", "VZ1", "VXY2", "VZ2", "RGBC", "OTZ", "IR0", "IR1", "IR2", "IR3", "SXY0", "SXY1", "SXY2", "SXYP", "SZ0", "SZ1", "SZ2", "SZ3", "RGB0", "RGB1", "RGB2", "RES1", "MAC0", "MAC1", "MAC2", "MAC3", "IRGB", "ORGB", "LZCS", "LZCR"];
        public static readonly string[] ControlRegisters = ["RT11RT12", "RT13RT21", "RT22RT23", "RT31RT32", "RT33", "TRX", "TRY", "TRZ", "L11L12", "L13L21", "L22L23", "L31L32", "L33", "RBK", "GBK", "BBK", "LR1LR2", "LR3LG1", "LG2LG3", "LB1LB2", "LB3", "RFC", "GFC", "BFC", "OFX", "OFY", "H", "DQA", "DQB", "ZSF3", "ZSF4", "FLAG"];
        public static int GetRegVal(string name, bool control = false)
        {
            string[] source = control ? ControlRegisters : DataRegisters;
            for (int i = 0; i < source.Length; i++) if (string.Equals(name, source[i], StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }
        public static string GetRegStr(int index, bool control = false)
        {
            string[] source = control ? ControlRegisters : DataRegisters;
            return (uint)index < (uint)source.Length ? source[index] : "?";
        }
    }
}
