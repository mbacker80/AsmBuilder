namespace AsmBuilder.Packs;

public abstract class MipsTextPack : MipsPack
{
    protected abstract IEnumerable<string> Templates { get; }
    protected abstract uint Assemble(string text);
    private ILookup<string, string[]> forms;

    // Each template as its pieces: "{rt}", ",", "{imm}", "("...
    private ILookup<string, string[]> Forms => forms ??= Templates.Distinct()
        .ToLookup(t => t.Split(' ')[0], t => System.Text.RegularExpressions.Regex.Matches(t.Substring(t.IndexOf(' ') + 1), @"\{\w+\}|[^{]+").Select(m => m.Value).ToArray(), StringComparer.OrdinalIgnoreCase);

    public override bool Knows(string mnemonic) => mnemonic.Equals("nop", StringComparison.OrdinalIgnoreCase) || Forms.Contains(mnemonic);

    protected override uint Word(string text)
    {
        if (text.Equals("nop", StringComparison.OrdinalIgnoreCase)) return 0;
        string[] sp = text.Replace('[', ' ').Replace(']', ' ').Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string op = sp[0].ToLowerInvariant();
        if (op is "syscall" or "break") return System.Globalization.CultureInfo.InvariantCulture is var c && uint.TryParse(sp[1].TrimStart('$'), System.Globalization.NumberStyles.HexNumber, c, out uint code) && code < 1 << 20 ? code << 6 | (op == "break" ? 13u : 12u) : uint.MaxValue;
        if (op == "jalr" && sp.Length == 2) sp = [op, "ra", sp[1]];
        if (op is "j" or "jal" && sp.Length == 2 && uint.TryParse(sp[1].TrimStart('$'), System.Globalization.NumberStyles.HexNumber, null, out uint target) && sp[1][0] == '$')
            sp[1] = "$" + (target & 0x0FFFFFFF).ToString("X8");
        foreach (string[] form in Forms[op])
        {
            int next = 1;
            bool fits = true;
            string line = "";
            foreach (string piece in form)
            {
                if (piece[0] != '{') { if (form.Any(p => p[0] == '{')) line += piece; continue; }
                if (next >= sp.Length) { fits = false; break; }
                line += Value(piece, sp[next++]);
            }
            if (!fits || next != sp.Length) continue;
            uint word = Assemble(line == "" ? op : op + " " + line);
            if (word != uint.MaxValue) return word;
        }
        return uint.MaxValue;
    }

    // Registers have no $ in CodeDesigner's syntax. $a0 is one, and $A0 a number.
    protected static string Bare(string text) => System.Text.RegularExpressions.Regex.Replace(text, @"\$(?=[a-z])", "");

    private static string Value(string field, string word)
    {
        if (field is "{imm}" or "{rel}")
        {
            // The field holds 16 bits: a number with a sign has to be cut to them first.
            string digits = word.TrimStart('-');
            bool hex = digits.StartsWith('$');
            if (!long.TryParse(hex ? digits.Substring(1) : digits, hex ? System.Globalization.NumberStyles.HexNumber : System.Globalization.NumberStyles.None, null, out long value)) return word;
            if (word[0] == '-') value = -value;
            return value is >= -0x8000 and <= 0xFFFF ? "$" + (value & 0xFFFF).ToString("X4") : word;
        }
        if (field is "{rs}" or "{rt}" or "{rd}" or "{fd}" or "{fs}" or "{ft}" or "{vd}" or "{vs}" or "{vt}" or "{base}")
            return word == "0" ? "$zero" : word.StartsWith('$') ? word : (char.IsAsciiDigit(word[0]) ? "$r" : "$") + word;
        return word;
    }
}
