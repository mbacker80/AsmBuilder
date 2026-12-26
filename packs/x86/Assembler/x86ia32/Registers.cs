namespace Processors
{
    public static unsafe partial class x86ia32
    {
        private static readonly string[] R32 = ["EAX", "ECX", "EDX", "EBX", "ESP", "EBP", "ESI", "EDI"];
        private static readonly string[] R16 = ["AX", "CX", "DX", "BX", "SP", "BP", "SI", "DI"];
        private static readonly string[] R8 = ["AL", "CL", "DL", "BL", "AH", "CH", "DH", "BH"];
        public static string GetRegStr(int index, int width = 32) => (uint)index < 8 ? (width == 8 ? R8 : width == 16 ? R16 : R32)[index] : "?";
        public static int GetRegVal(string name, int width = 32) => Array.FindIndex(width == 8 ? R8 : width == 16 ? R16 : R32, s => s.Equals(name, StringComparison.OrdinalIgnoreCase));
    }
}
