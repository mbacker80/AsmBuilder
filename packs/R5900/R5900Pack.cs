namespace AsmBuilder.Packs;

public sealed class R5900Pack : MipsPack
{
    public override string Name => "r5900";
    public override string[] Aliases => ["ee", "ps2"];
    public override string Description => "PlayStation 2 Emotion Engine, with COP1 and VU macro mode";
    public override uint ElfFlags => 0x20924001;

    protected override uint Word(string text)
    {
        string name = text.Split(' ')[0];
        return Processors.R5900.InstrToIndex(name, Processors.R5900.Instructions) < 0 && Macro(name) is { } syntax ? Processors.R5900.Assemble(Punctuated(text, syntax)) : Processors.R5900.Assemble(text);
    }

    // VU macro mode: the assembler reads "vaddx.xy vf1, vf2, vf3x" with its commas and brackets, which are gone by now.
    private static string Macro(string name) =>
        Processors.MacroAsm.Instructions.Select(i => i.Syntax).FirstOrDefault(s => s.Split(' ')[0].Split('.')[0].Equals(name.Split('.')[0], StringComparison.OrdinalIgnoreCase));

    private static string Punctuated(string text, string syntax)
    {
        string[] words = text.Split(' '), fields = syntax.Contains(' ') ? syntax[(syntax.IndexOf(' ') + 1)..].Split(',', StringSplitOptions.TrimEntries) : [];
        var operands = new List<string>();
        int next = 1;
        foreach (string field in fields)
        {
            if (next >= words.Length) return text;
            string word = words[next++];
            if (field == "offset(base)") { if (next < words.Length) word += $"({words[next++]})"; }
            else if (field.StartsWith('('))
            {
                if (field.Contains("++") && next < words.Length && words[next] == "++") word += words[next++];
                word = $"({word})";
            }
            operands.Add(word);
        }
        return next == words.Length && operands.Count > 0 ? $"{words[0]} {string.Join(", ", operands)}" : text;
    }

    protected override string Print(uint word) => Processors.R5900.Disassemble(word);
    public override bool Knows(string mnemonic) => Processors.R5900.InstrToIndex(mnemonic, Processors.R5900.Instructions) >= 0 || Macro(mnemonic) != null;

    // Whole quadwords are saved.
    protected override string MoveOp => "daddu";
    protected override string Store => "sq";
    protected override string LoadOp => "lq";
    protected override int Slot => 16;
    protected override int Area => 0;
}
