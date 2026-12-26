using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;

namespace Processors
{
    public static partial class R3000A
    {
        public static readonly Dictionary<string, int> IOPRegVal =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["zero"] = 0,
                ["at"] = 1,
                ["v0"] = 2,
                ["v1"] = 3,
                ["a0"] = 4,
                ["a1"] = 5,
                ["a2"] = 6,
                ["a3"] = 7,
                ["t0"] = 8,
                ["t1"] = 9,
                ["t2"] = 10,
                ["t3"] = 11,
                ["t4"] = 12,
                ["t5"] = 13,
                ["t6"] = 14,
                ["t7"] = 15,
                ["s0"] = 16,
                ["s1"] = 17,
                ["s2"] = 18,
                ["s3"] = 19,
                ["s4"] = 20,
                ["s5"] = 21,
                ["s6"] = 22,
                ["s7"] = 23,
                ["t8"] = 24,
                ["t9"] = 25,
                ["k0"] = 26,
                ["k1"] = 27,
                ["gp"] = 28,
                ["sp"] = 29,
                ["fp"] = 30,
                ["ra"] = 31
            };


        static readonly string[] IOPRegNames =
        {
            "zero","at","v0","v1","a0","a1","a2","a3",
            "t0","t1","t2","t3","t4","t5","t6","t7",    
            "s0","s1","s2","s3","s4","s5","s6","s7",
            "t8","t9","k0","k1","gp","sp","fp","ra"
        };

        public static readonly Dictionary<string, int> COP0Index =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["0"] = 0,
                ["index"] = 0,
                ["1"] = 1,
                ["random"] = 1,
                ["2"] = 2,
                ["entrylo0"] = 2,
                ["3"] = 3,
                ["entrylo1"] = 3,
                ["4"] = 4,
                ["context"] = 4,
                ["5"] = 5,
                ["pagemask"] = 5,
                ["6"] = 6,
                ["wired"] = 6,
                ["7"] = 7,

                ["8"] = 8,
                ["badvaddr"] = 8,
                ["9"] = 9,
                ["count"] = 9,

                ["10"] = 10,
                ["11"] = 11,
                ["compare"] = 11,

                ["12"] = 12,
                ["status"] = 12,
                ["13"] = 13,
                ["cause"] = 13,
                ["14"] = 14,
                ["epc"] = 14,
                ["15"] = 15,
                ["prid"] = 15,

                ["16"] = 16,
                ["17"] = 17,
                ["18"] = 18,
                ["19"] = 19,
                ["20"] = 20,
                ["21"] = 21,
                ["22"] = 22,
                ["23"] = 23,
                ["24"] = 24,
                ["25"] = 25,
                ["26"] = 26,
                ["27"] = 27,
                ["28"] = 28,
                ["29"] = 29,
                ["30"] = 30,
                ["31"] = 31
            };
        public static readonly string[] COP0Names =
        {
            "Index", "Random", "EntryLo0", "EntryLo1",
            "Context", "PageMask", "Wired", "7",
            "BadVAddr", "Count", "10", "Compare",
            "Status", "Cause", "EPC", "PRId",
            "16", "17", "18", "19",
            "20", "21", "22", "23",
            "24", "25", "26", "27",
            "28", "29", "30", "31"
        };

        public static int GetIOPRegVal(string name)
            => IOPRegVal.TryGetValue(name, out int idx) ? idx : -1;

        public static string GetIOPRegStr(int idx)
            => (uint)idx < 32 ? IOPRegNames[idx] : "zero";

        public static int GetCOP0RegVal(string name)
            => COP0Index.TryGetValue(name, out int idx) ? idx : -1;

        public static string GetCOP0RegStr(int idx)
            => (uint)idx < 32 ? COP0Names[idx] : "0";


        public static string GetRegister(string reg, int rVal)
        {
            switch (reg)
            {
                // EE GPRs
                case "rs":
                case "rt":
                case "rd":
                case "base":
                    return GetIOPRegStr(rVal);

                // COP0
                case "reg":
                    return GetCOP0RegStr(rVal);

                // immediates / offsets / shift amounts
                case "%i":
                case "offset":
                case "immediate":
                    return "$" + rVal.ToString("X4");

                case "%d":      // 5‑bit immediate hex
                    return rVal.ToString("X5");

                case "target":  // 26‑bit jump target
                    return "$" + rVal.ToString("X8");

                case "sel":     // COP0 select field
                    return rVal.ToString();

                default:
                    return rVal.ToString();
            }
        }
    }
}
