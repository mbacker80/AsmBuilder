using System;
namespace Processors
{
    public static unsafe partial class Gekko
    {
        public static int GetRegVal(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return -1;
            name = name.Trim(); if (name.Length < 2) return -1;
            if (name.StartsWith("fr", StringComparison.OrdinalIgnoreCase) && int.TryParse(name.Substring(2), out int f) && (uint)f < 32) return f;
            if ((name[0] == 'r' || name[0] == 'R' || name[0] == 'f' || name[0] == 'F') && int.TryParse(name.Substring(1), out int r) && (uint)r < 32) return r;
            return -1;
        }
        public static string GetRegStr(int index, bool floating = false) => (uint)index < 32 ? (floating ? "f" : "r") + index : "?";
    }
}
