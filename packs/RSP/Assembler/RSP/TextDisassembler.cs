using System;
using System.Runtime.InteropServices;

namespace Processors
{
    public static unsafe partial class RSP
    {
        // A vector load's or store's offset field counts units of what it moves: 1 to 16 bytes.
        public static int VectorShift(uint word) => ((word >> 11) & 31) switch { 0 => 0, 1 => 1, 2 => 2, 3 or 6 or 7 => 3, _ => 4 };

        public static string Disassemble(uint word)
        {
            if (word == 0) return "nop";
            int index = Fetch(word);
            if (index < 0) return "illegal";
            for (int i = 0; i < TextForms.Length; i++)
            {
                AssemblyForm form = TextForms[i];
                if (form.Index != index || (word & form.Mask) != form.Value) continue;
                string text = form.Syntax;
                int rs = (int)((word >> 21) & 31), rt = (int)((word >> 16) & 31), rd = (int)((word >> 11) & 31);
                int fs = rd, ft = rt, fd = (int)((word >> 6) & 31);
                int vs = rd, vt = rt, vd = fd;
                int e = form.Kind == 2 ? (int)((word >> 7) & 15) : (int)((word >> 21) & 15);
                int off = (int)(word << 25) >> 25 << VectorShift(word);
                text = text.Replace("{base}", GetRegStr(rs)).Replace("{vo}", (off < 0 ? "-$" : "$") + Math.Abs(off).ToString("X"));
                text = text.Replace("{vd}", "$v" + vd).Replace("{vs}", "$v" + vs).Replace("{vt}", "$v" + vt).Replace("{ve}", e.ToString(System.Globalization.CultureInfo.InvariantCulture));
                text = text.Replace("{fd}", "$f" + fd).Replace("{fs}", "$f" + fs).Replace("{ft}", "$f" + ft);
                bool coprocessorReg = form.Syntax.StartsWith("mfc", StringComparison.Ordinal) ||
                    form.Syntax.StartsWith("mtc", StringComparison.Ordinal) ||
                    form.Syntax.StartsWith("dmfc", StringComparison.Ordinal) ||
                    form.Syntax.StartsWith("dmtc", StringComparison.Ordinal) ||
                    form.Syntax.StartsWith("cfc", StringComparison.Ordinal) ||
                    form.Syntax.StartsWith("ctc", StringComparison.Ordinal);
                text = text.Replace("{rs}", GetRegStr(rs)).Replace("{rt}", GetRegStr(rt))
                    .Replace("{rd}", coprocessorReg ? "$c" + rd : GetRegStr(rd));
                text = text.Replace("{sa}", ((word >> 6) & 31).ToString(System.Globalization.CultureInfo.InvariantCulture));
                text = text.Replace("{imm}", "$" + ((ushort)word).ToString("X4"));
                text = text.Replace("{rel}", "$" + ((ushort)word).ToString("X4"));
                text = text.Replace("{target}", "$" + ((word & 0x03FFFFFFu) << 2).ToString("X8"));
                return text;
            }
            return "illegal";
        }
    }
}
