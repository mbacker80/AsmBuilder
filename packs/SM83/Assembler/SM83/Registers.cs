using System;
using System.Collections.Generic;

namespace Processors
{
    public static partial class SM83
    {
        private static readonly string[] ByteRegisters = ["B", "C", "D", "E", "H", "L", "(HL)", "A"];
        private static readonly string[] WordRegisters = ["BC", "DE", "HL", "SP"];
        private static readonly string[] StackRegisters = ["BC", "DE", "HL", "AF"];
        private static readonly string[] Conditions = ["NZ", "Z", "NC", "C"];
        private static readonly string[] RegisterNames = ["A", "AF", "B", "BC", "C", "D", "DE", "E", "F", "H", "HL", "L", "PC", "SP"];
        private static readonly Dictionary<string, int> RegisterIndexes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["A"] = 0,
            ["AF"] = 1,
            ["B"] = 2,
            ["BC"] = 3,
            ["C"] = 4,
            ["D"] = 5,
            ["DE"] = 6,
            ["E"] = 7,
            ["F"] = 8,
            ["H"] = 9,
            ["HL"] = 10,
            ["L"] = 11,
            ["PC"] = 12,
            ["SP"] = 13,
        };

        public static int GetRegVal(string name) => name != null && RegisterIndexes.TryGetValue(name, out int index) ? index : -1;
        public static string GetRegStr(int index) => (uint)index < (uint)RegisterNames.Length ? RegisterNames[index] : "?";
        public static int GetRegister(string name) => GetRegVal(name);
        public static string GetRegister(int index) => GetRegStr(index);
    }
}
