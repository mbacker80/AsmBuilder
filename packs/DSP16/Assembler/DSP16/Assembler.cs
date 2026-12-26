using System;
using System.Globalization;
namespace Processors
{
    public static unsafe partial class DSP16
    {
        public static int InstrToIndex(string instruction)
        {
            int lo = 0, hi = Instructions.Length - 1;
            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;
                int c = string.Compare(instruction, Instructions[mid].Instruction, StringComparison.OrdinalIgnoreCase);
                if (c == 0) return mid;
                if (c < 0) hi = mid - 1; else lo = mid + 1;
            }
            return -1;
        }
        public static uint Assemble(string strInstruction)
        {
            if (string.IsNullOrWhiteSpace(strInstruction)) return uint.MaxValue;
            string text = strInstruction.Trim(); int space = text.IndexOf(' ');
            string name = space >= 0 ? text.Substring(0, space) : text;
            int index = InstrToIndex(name); if (index < 0) return uint.MaxValue;
            if (space < 0) return AssembleOperands(index, string.Empty);
            string operands = text.Substring(space + 1).Trim();
            uint raw = AssembleWords(index, operands.Split(','));
            return raw != uint.MaxValue ? raw : AssembleOperands(index, operands);
        }
        // The disassembler's form: the instruction's own words.
        private static uint AssembleWords(int index, string[] args)
        {
            if (args.Length > 2) return uint.MaxValue;
            if (!ushort.TryParse(args[0].Trim().TrimStart('#', '$'), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort word) || Fetch(word) != index) return uint.MaxValue;
            if (WidthPtr[word] == 1 && args.Length == 1) return word;
            if (WidthPtr[word] == 2 && args.Length == 2 && ushort.TryParse(args[1].Trim().TrimStart('#', '$'), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort next)) return (uint)word | (uint)next << 16;
            return uint.MaxValue;
        }
    }
}
