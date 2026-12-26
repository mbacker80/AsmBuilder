using System;
using System.Collections.Generic;

namespace Processors
{
    public static partial class M6502
    {
        private static readonly string[] RegisterNames = ["A", "P", "PC", "SP", "X", "Y"];
        private static readonly Dictionary<string, int> RegisterIndexes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["A"] = 0,
            ["P"] = 1,
            ["PC"] = 2,
            ["SP"] = 3,
            ["X"] = 4,
            ["Y"] = 5,
        };

        public static int GetRegVal(string name) => name != null && RegisterIndexes.TryGetValue(name, out int index) ? index : -1;
        public static string GetRegStr(int index) => (uint)index < (uint)RegisterNames.Length ? RegisterNames[index] : "?";
        public static int GetRegister(string name) => GetRegVal(name);
        public static string GetRegister(int index) => GetRegStr(index);
    }
}
