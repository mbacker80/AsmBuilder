using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.InteropServices;

namespace Processors
{
    public static partial class R5900
    {

        private static readonly string[] EE_RegNames =
        {
            "zero","at","v0","v1","a0","a1","a2","a3",
            "t0","t1","t2","t3","t4","t5","t6","t7",
            "s0","s1","s2","s3","s4","s5","s6","s7",
            "t8","t9","k0","k1","gp","sp","fp","ra"
        };

        private static readonly string[] Cop0Names =
        {
            "index","random","entrylo0","entrylo1","context","pagemask","wired","7",
            "badvaddr","count","entryhi","compare","status","cause","epc","prid",
            "config","lladr","watchlo","watchhi","xcontext","21","22","badpaddr",
            "debug","perf","ecc","cacheerr","taglo","taghi","errepc","31"
        };

        private static readonly string[] CacheVarNames =
        {
            "ixltg","ixldt","bxlbt",null,"ixstg","ixsdt","bxsbt","ixin",
            null,null,"bhinbt","ihin","bfh",null,"ifl",null,
            "dxltg","dxldt","dxstg","dxsdt","dxwbin",null,"dxin",null,
            "dhwbin",null,"dhin",null,"dhwoin",null,null,null
        };

        private static readonly Dictionary<string, int> EERegToIndex =
            EE_RegNames
                .Select((n, i) => new { n, i })
                .SelectMany(x => x.n == "zero"
                    ? new[] { ("zero", 0), ("0", 0) }
                    : new[] { (x.n, x.i) })
                .ToDictionary(x => x.Item1, x => x.Item2, StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, int> Cop0RegToIndex =
            Cop0Names
                .Select((n, i) => new { n, i })
                .ToDictionary(x => x.n, x => x.i, StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, int> CacheVarToValue =
            CacheVarNames
                .Select((n, i) => new { n, i })
                .Where(x => x.n != null)
                .ToDictionary(x => x.n!, x => x.i, StringComparer.OrdinalIgnoreCase);
        public static int GetEERegVal(string r)
        {
            return EERegToIndex.TryGetValue(r, out int v) ? v : -1;
        }

        public static int GetCOP0RegVal(string r)
        {
            return Cop0RegToIndex.TryGetValue(r, out int v) ? v : -1;
        }

        public static int GetCOP1RegVal(string r)
        {
            r = r.ToLower().Replace("$", "").Replace("f", "");
            return int.TryParse(r, out int v) ? v : -1;
        }

        public static int GetCACHEVarVal(string r)
        {
            return CacheVarToValue.TryGetValue(r, out int v) ? v : -1;
        }

        public static string GetEERegStr(int i)
        {
            if (i < 0 || i >= EE_RegNames.Length)
                return "zero";

            return EE_RegNames[i];
        }

        public static string GetCOP0RegStr(int i)
        {
            if (i < 0 || i >= Cop0Names.Length)
                return "0";

            return Cop0Names[i];
        }

        public static string GetCOP1RegStr(int i)
        {
            return "f" + i;
        }

        public static string GetCACHEVarStr(int i)
        {
            string s = CacheVarNames[(uint)i];
            return s ?? i.ToString();
        }

        public static string GetRegister(string reg, int rVal, string cpu)
        {
            if (cpu != "COP2")
            {
                switch (reg)
                {
                    // EE GPRs
                    case "rs":
                    case "rt":
                    case "rd":
                    case "base":
                        return GetEERegStr(rVal);

                    // COP1 / FPR
                    case "fd":
                    case "fs":
                    case "ft":
                        return GetCOP1RegStr(rVal);

                    // COP0
                    case "reg":
                        return GetCOP0RegStr(rVal);

                    // CACHE op
                    case "cvar":
                        return GetCACHEVarStr(rVal);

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
            else
            {
                switch (reg)
                {
                    // EE GPRs
                    case "rs":
                    case "rt":
                    case "rd":
                    case "base":
                        return GetEERegStr(rVal);

                    // COP2 / INT
                    case "it":
                    case "is":
                    case "id":
                        return GetCOP2IntStr(rVal);


                    // COP2 / FPR
                    case "fd":
                    case "fs":
                    case "ft":
                        return GetCOP2FloatStr(rVal);

                    // immediates / offsets / shift amounts
                    case "%i":
                    case "Imm5":
                    case "Imm15":
                    case "offset":
                    case "immediate":
                        return "$" + rVal.ToString("X4");

                    case "%d":      // 5‑bit immediate hex
                        return rVal.ToString("X5");

                    case "target":  // 26‑bit jump target
                        return "$" + (rVal << 2).ToString("X8");

                    case "sel":     // COP0 select field
                        return rVal.ToString();

                    default:
                        return rVal.ToString();
                }
            }
        }

        public static string GetCOP2IntStr(int rVal)
        {
            return "$vi" + rVal.ToString();
        }
        public static string GetCOP2FloatStr(int rVal)
        {
            return "$vf" + rVal.ToString();
        }
    }
}
