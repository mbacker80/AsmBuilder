namespace AsmBuilder.Packs;

public sealed class R3000APack : MipsPack
{
    public override string Name => "r3000a";
    public override string[] Aliases => ["iop", "r3000", "ps1"];
    public override string Description => "PlayStation with its GTE, and the PlayStation 2 I/O processor";
    public override uint ElfFlags => 0x20924001;
    protected override bool HasFloat => false;

    public override bool Knows(string mnemonic) => Processors.R3000A.InstrToIndex(mnemonic, Processors.R3000A.Instructions) >= 0 || Processors.GTE.InstrToIndex(mnemonic) >= 0;

    protected override uint Word(string text)
    {
        uint word = Processors.R3000A.Assemble(text);
        if (word != uint.MaxValue) return word;
        // The GTE assembler has numbers for the CPU's registers: MFC2 r2,VXY0 and LWC2 r2,$10(r4).
        string[] sp = text.Split(' ');
        string Plain(string name) => System.Array.IndexOf(Names, name.ToLowerInvariant()) is >= 0 and var n ? "r" + n : name;
        return sp switch
        {
            [_, var rt, var offset, var rs] when sp[0].ToLowerInvariant() is "lwc2" or "swc2" =>
                Processors.GTE.GetRegVal(rt) is >= 0 and var data ? Processors.GTE.Assemble($"{sp[0]} r{data},{offset}({Plain(rs)})") : uint.MaxValue,
            [_, var rt, var register] => Processors.GTE.Assemble($"{sp[0]} {Plain(rt)},{register}"),
            _ => Processors.GTE.Assemble(text)
        };
    }

    protected override string Print(uint word)
    {
        string text = Processors.R3000A.Disassemble(word);
        if (!NoText(text)) return text;
        text = Processors.GTE.Disassemble(word);
        if (NoText(text)) return null;
        // The CPU's registers have numbers there, and so has the GTE's in LWC2 and SWC2.
        bool memory = text.StartsWith("LWC2") || text.StartsWith("SWC2");
        int first = memory ? text.IndexOf('r') : -1;
        text = System.Text.RegularExpressions.Regex.Replace(text, @"\br(\d+)\b", m => m.Index == first ? Processors.GTE.DataRegisters[int.Parse(m.Groups[1].Value)] : Names[int.Parse(m.Groups[1].Value)]);
        int space = text.IndexOf(' ');
        return space < 0 ? text.ToLowerInvariant() : text[..space].ToLowerInvariant() + text[space..];
    }
}
