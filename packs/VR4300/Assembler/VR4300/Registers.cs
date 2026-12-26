using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class VR4300
    {
        private static readonly string[] RegisterNames =
        [
            "$zero", "$at", "$v0", "$v1", "$a0", "$a1", "$a2", "$a3",
            "$t0", "$t1", "$t2", "$t3", "$t4", "$t5", "$t6", "$t7",
            "$s0", "$s1", "$s2", "$s3", "$s4", "$s5", "$s6", "$s7",
            "$t8", "$t9", "$k0", "$k1", "$gp", "$sp", "$fp", "$ra"
        ];
        public static string GetRegStr(int value) => (uint)value < 32u ? RegisterNames[value] : "?";
        public static int GetRegVal(string name)
        {
            if (name == null) return -1;
            name = name.Trim();
            if (name.StartsWith("$r", StringComparison.OrdinalIgnoreCase) && int.TryParse(name.AsSpan(2), out int number) && (uint)number < 32u) return number;
            if (name.StartsWith("$f", StringComparison.OrdinalIgnoreCase) && int.TryParse(name.AsSpan(2), out number) && (uint)number < 32u) return number;
            if (name.StartsWith("$v", StringComparison.OrdinalIgnoreCase) && int.TryParse(name.AsSpan(2), out number) && (uint)number < 32u) return number;
            if (name.StartsWith("$c", StringComparison.OrdinalIgnoreCase) && int.TryParse(name.AsSpan(2), out number) && (uint)number < 32u) return number;
            for (int i = 0; i < 32; i++) if (string.Equals(name, RegisterNames[i], StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }
    }
}
