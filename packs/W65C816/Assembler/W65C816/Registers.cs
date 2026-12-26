using System;
using System.Collections.Generic;

namespace Processors
{
    public static partial class W65C816
    {
        private static readonly string[] RegNames =
        [
            "A", "B", "C", "D", "DBR", "P", "PBR", "PC", "S", "X", "Y"
        ];

        private static readonly Dictionary<string, int> RegToIndex = new(StringComparer.OrdinalIgnoreCase)
        {
            ["A"] = 0, ["B"] = 1, ["C"] = 2, ["D"] = 3, ["DP"] = 3,
            ["DBR"] = 4, ["DB"] = 4, ["P"] = 5, ["PBR"] = 6, ["PB"] = 6,
            ["PC"] = 7, ["S"] = 8, ["SP"] = 8, ["X"] = 9, ["Y"] = 10
        };

        public static int GetRegVal(string name) => name != null && RegToIndex.TryGetValue(name, out int index) ? index : -1;
        public static string GetRegStr(int index) => (uint)index < (uint)RegNames.Length ? RegNames[index] : "?";

        public static int GetRegister(string name) => GetRegVal(name);
        public static string GetRegister(int index) => GetRegStr(index);
    }
}
