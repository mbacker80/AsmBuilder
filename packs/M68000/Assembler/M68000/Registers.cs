using System;
using System.Collections.Generic;

namespace Processors
{
    public static partial class M68000
    {
        private static readonly string[] DataRegisters = ["D0", "D1", "D2", "D3", "D4", "D5", "D6", "D7"];
        private static readonly string[] AddressRegisters = ["A0", "A1", "A2", "A3", "A4", "A5", "A6", "A7"];
        private static readonly string[] IndexRegisters = ["D0", "D1", "D2", "D3", "D4", "D5", "D6", "D7", "A0", "A1", "A2", "A3", "A4", "A5", "A6", "A7"];
        private static readonly string[] IndexSizes = ["W", "L"];

        private static readonly string[] RegisterNames =
        [
            "D0", "D1", "D2", "D3", "D4", "D5", "D6", "D7",
            "A0", "A1", "A2", "A3", "A4", "A5", "A6", "A7",
            "PC", "SR", "CCR", "USP", "SSP",
        ];

        private static readonly Dictionary<string, int> RegisterIndexes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["D0"] = 0,
            ["D1"] = 1,
            ["D2"] = 2,
            ["D3"] = 3,
            ["D4"] = 4,
            ["D5"] = 5,
            ["D6"] = 6,
            ["D7"] = 7,
            ["A0"] = 8,
            ["A1"] = 9,
            ["A2"] = 10,
            ["A3"] = 11,
            ["A4"] = 12,
            ["A5"] = 13,
            ["A6"] = 14,
            ["A7"] = 15,
            ["PC"] = 16,
            ["SR"] = 17,
            ["CCR"] = 18,
            ["USP"] = 19,
            ["SSP"] = 20,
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
