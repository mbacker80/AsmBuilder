using System;
using System.Collections.Generic;

namespace Processors
{
    public static partial class SPC700
    {
        private static readonly string[] RegNames = ["A", "C", "PC", "PSW", "SP", "X", "Y", "YA"];
        private static readonly Dictionary<string, int> RegToIndex = new(StringComparer.OrdinalIgnoreCase)
        {
            ["A"] = 0, ["C"] = 1, ["PC"] = 2, ["PSW"] = 3, ["SP"] = 4, ["X"] = 5, ["Y"] = 6, ["YA"] = 7
        };

        public static int GetRegVal(string name) => name != null && RegToIndex.TryGetValue(name, out int index) ? index : -1;
        public static string GetRegStr(int index) => (uint)index < (uint)RegNames.Length ? RegNames[index] : "?";
        public static int GetRegister(string name) => GetRegVal(name);
        public static string GetRegister(int index) => GetRegStr(index);
    }
}
