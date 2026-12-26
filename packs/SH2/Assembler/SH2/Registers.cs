namespace Processors
{
    public static partial class SH2
    {
        public static readonly string[] RegisterNames =
        [
            "R0", "R1", "R2", "R3", "R4", "R5", "R6", "R7",
            "R8", "R9", "R10", "R11", "R12", "R13", "R14", "R15",
            "PC", "PR", "GBR", "VBR", "MACH", "MACL", "SR",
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
