namespace Processors
{
    public static partial class SH4
    {
        public static readonly string[] RegisterNames =
        [
            "R0", "R1", "R2", "R3", "R4", "R5", "R6", "R7",
            "R8", "R9", "R10", "R11", "R12", "R13", "R14", "R15",
            "PC", "PR", "GBR", "VBR", "MACH", "MACL", "SR", "SSR",
            "SPC", "SGR", "DBR", "FPUL", "FPSCR", "R0_BANK", "R1_BANK", "R2_BANK",
            "R3_BANK", "R4_BANK", "R5_BANK", "R6_BANK", "R7_BANK", "FR0", "FR1", "FR2",
            "FR3", "FR4", "FR5", "FR6", "FR7", "FR8", "FR9", "FR10",
            "FR11", "FR12", "FR13", "FR14", "FR15", "XF0", "XF1", "XF2",
            "XF3", "XF4", "XF5", "XF6", "XF7", "XF8", "XF9", "XF10",
            "XF11", "XF12", "XF13", "XF14", "XF15",
        ];

        public static int GetRegVal(string name)
        {
            for (int i = 0; i < RegisterNames.Length; i++)
                if (string.Equals(RegisterNames[i], name, StringComparison.OrdinalIgnoreCase))
                    return i;
            return -1;
        }

        public static string GetRegStr(int index)
        {
            return (uint)index < (uint)RegisterNames.Length ? RegisterNames[index] : "?";
        }
    }
}
