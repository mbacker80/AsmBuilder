using System;
using System.Globalization;
namespace Processors
{
    public static unsafe partial class UPD96050
    {
        public static int InstrToIndex(string instruction) => Array.BinarySearch(OpIndexes.Instr, instruction, StringComparer.OrdinalIgnoreCase);
        public static uint Assemble(string strInstruction)
        {
            if (string.IsNullOrWhiteSpace(strInstruction)) return uint.MaxValue;
            int split = strInstruction.IndexOf(' ');
            string name = split < 0 ? strInstruction.Trim() : strInstruction.Substring(0, split).Trim();
            int index = InstrToIndex(name); if (index < 0) return uint.MaxValue;
            string arg = split < 0 ? "" : strInstruction.Substring(split + 1).Trim();
            string[] pieces = arg.Split(',');
            if (index == OpIndexes.ASM_LD)
            {
                if (pieces.Length != 2 || !Number(pieces[0], out uint imm) || !Field(pieces[1], "DST", out uint dst) || dst > 15 || imm > 65535) return uint.MaxValue;
                return 0xC00000u | (imm << 6) | dst;
            }
            if (name.StartsWith("J", StringComparison.OrdinalIgnoreCase) || string.Equals(name, "CALL", StringComparison.OrdinalIgnoreCase))
            {
                if (pieces.Length != 2 || !Number(pieces[0], out uint target) || !Field(pieces[1], "BRC", out uint br) || br > 511 || target > 8191) return uint.MaxValue;
                uint raw = 0x800000u | (br << 13) | ((target & 2047u) << 2) | (target >> 11);
                return Fetch(raw) == index ? raw : uint.MaxValue;
            }
            if (pieces.Length != 8) return uint.MaxValue;
            string[] labels = [ "P", "A", "DPL", "DPH", "RP", "SRC", "DST", "RT" ];
            uint[] values = new uint[8];
            for (int i = 0; i < 8; i++) if (!Field(pieces[i], labels[i], out values[i])) return uint.MaxValue;
            if (values[0] > 3 || values[1] > 1 || values[2] > 3 || values[3] > 15 || values[4] > 1 || values[5] > 15 || values[6] > 15 || values[7] > 1) return uint.MaxValue;
            for (int alu = 0; alu < 16; alu++)
                if (AluPtr[alu] == index) return (values[7] << 22) | (values[0] << 20) | ((uint)alu << 16) | (values[1] << 15) | (values[2] << 13) | (values[3] << 9) | (values[4] << 8) | (values[5] << 4) | values[6];
            return uint.MaxValue;
        }
        private static bool Field(string text, string label, out uint value)
        {
            value = 0;
            text = text.Trim();
            if (!text.StartsWith(label + "=", StringComparison.OrdinalIgnoreCase)) return false;
            return Number(text.Substring(label.Length+1), out value);
        }
        private static bool Number(string text, out uint value)
        {
            text = text.Trim().TrimStart('#');
            if (text.StartsWith("$")) return uint.TryParse(text.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
            return uint.TryParse(text, out value);
        }
    }
}
