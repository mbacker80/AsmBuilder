using System;
namespace Processors
{
    public static unsafe partial class GSU
    {
        private static readonly string[] RegNames = [ "R0", "R1", "R2", "R3", "R4", "R5", "R6", "R7", "R8", "R9", "R10", "R11", "R12", "R13", "R14", "R15" ];
        public static int GetRegVal(string name)
        {
            if (name == null || name.Length < 2 || char.ToUpperInvariant(name[0]) != 'R') return -1;
            return int.TryParse(name.Substring(1), out int r) && (uint)r < 16 ? r : -1;
        }
        public static string GetRegStr(int value) => (uint)value < 16 ? RegNames[value] : "?";
    }
}
