using System;
namespace Processors
{
    public static unsafe partial class UPD77C25
    {
        public static readonly string[] SourceNames = [ "TRB", "A", "B", "TR", "DP", "RP", "RO", "SGN", "DR", "DRNF", "SR", "SIM", "SIL", "K", "L", "MEM" ];
        public static readonly string[] DestinationNames = [ "NON", "A", "B", "TR", "DP", "RP", "DR", "SR", "SOL", "SOM", "K", "KLR", "KLM", "L", "TRB", "MEM" ];
        public static int GetRegVal(string text, bool destination = false)
        {
            return Array.FindIndex(destination ? DestinationNames : SourceNames, name => string.Equals(name, text, StringComparison.OrdinalIgnoreCase));
        }
        public static string GetRegStr(int index, bool destination = false)
        {
            string[] regs = destination ? DestinationNames : SourceNames;
            return (uint)index < (uint)regs.Length ? regs[index] : "?";
        }
    }
}
