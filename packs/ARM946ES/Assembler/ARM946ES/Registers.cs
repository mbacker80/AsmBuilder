using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class ARM946ES
    {
        private static readonly string[] RegNames =
        [
            "r0", "r1", "r2", "r3", "r4", "r5", "r6", "r7",
            "r8", "r9", "r10", "r11", "r12", "sp", "lr", "pc"
        ];
        public static string GetRegStr(int index) => (uint)index < 16u ? RegNames[index] : "?";
        public static int GetRegVal(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return -1;
            name = name.Trim();
            if (name.Equals("sp", StringComparison.OrdinalIgnoreCase)) return 13;
            if (name.Equals("lr", StringComparison.OrdinalIgnoreCase)) return 14;
            if (name.Equals("pc", StringComparison.OrdinalIgnoreCase)) return 15;
            if (name.StartsWith("r", StringComparison.OrdinalIgnoreCase) && int.TryParse(name.AsSpan(1), out int value) && (uint)value < 16u) return value;
            return -1;
        }
    }
}
