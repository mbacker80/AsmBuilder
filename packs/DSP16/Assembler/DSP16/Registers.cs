using System;
namespace Processors
{
    public static unsafe partial class DSP16
    {
        public static readonly string[] Registers = ["AR0", "AR1", "AR2", "AR3", "IX0", "IX1", "IX2", "IX3", "WR0", "WR1", "WR2", "WR3", "ST0", "ST1", "ST2", "ST3", "ACH0", "ACH1", "CR", "SR", "PRODL", "PRODM", "PRODH", "PRODM2", "AX0L", "AX1L", "AX0H", "AX1H", "AC0L", "AC1L", "AC0M", "AC1M"];
        public static int GetRegVal(string name)
        {
            for (int i = 0; i < Registers.Length; i++) if (string.Equals(name, Registers[i], StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }
        public static string GetRegStr(int index) => (uint)index < (uint)Registers.Length ? Registers[index] : "?";
    }
}
