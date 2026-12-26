using System;
using System.Collections.Generic;

namespace Processors
{
    public static partial class Z80
    {
        private static readonly string[] ByteRegisters = ["B", "C", "D", "E", "H", "L", "(HL)", "A"];
        private static readonly string[] WordRegisters = ["BC", "DE", "HL", "SP"];
        private static readonly string[] StackRegisters = ["BC", "DE", "HL", "AF"];
        private static readonly string[] Conditions = ["NZ", "Z", "NC", "C", "PO", "PE", "P", "M"];
        private static readonly string[] JRConditions = ["", "", "", "", "NZ", "Z", "NC", "C"];
        private static readonly string[] ByteRegistersIX = ["B", "C", "D", "E", "IXH", "IXL", "", "A"];
        private static readonly string[] ByteRegistersIY = ["B", "C", "D", "E", "IYH", "IYL", "", "A"];
        private static readonly string[] WordRegistersIX = ["BC", "DE", "IX", "SP"];
        private static readonly string[] WordRegistersIY = ["BC", "DE", "IY", "SP"];
        private static readonly string[] StackRegistersIX = ["BC", "DE", "IX", "AF"];
        private static readonly string[] StackRegistersIY = ["BC", "DE", "IY", "AF"];

        private static readonly string[] RegisterNames =
        [
            "A", "AF", "B", "BC", "C", "D", "DE", "E",
            "F", "H", "HL", "L", "PC", "SP", "IX", "IY",
            "IXH", "IXL", "IYH", "IYL", "I", "R", "AF'", "BC'",
            "DE'", "HL'",
        ];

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
            ["IX"] = 14,
            ["IY"] = 15,
            ["IXH"] = 16,
            ["IXL"] = 17,
            ["IYH"] = 18,
            ["IYL"] = 19,
            ["I"] = 20,
            ["R"] = 21,
            ["AF'"] = 22,
            ["BC'"] = 23,
            ["DE'"] = 24,
            ["HL'"] = 25,
        };

        public static int GetRegVal(string name)
        {
            return name != null && RegisterIndexes.TryGetValue(name, out int index) ? index : -1;
        }

        public static string GetRegStr(int index)
        {
            return (uint)index < (uint)RegisterNames.Length ? RegisterNames[index] : "?";
        }
    }
}
