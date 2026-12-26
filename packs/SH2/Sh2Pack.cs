namespace AsmBuilder.Packs;

public sealed class Sh2Pack : SuperHPack
{
    public override string Name => "sh2";
    public override string[] Aliases => ["saturn"];
    public override string Description => "Sega Saturn and 32X";
    public override bool BigEndian => true;
    protected override uint Assemble(string text) => Processors.SH2.Assemble(text);
    protected override string Print(ushort word) => Processors.SH2.Disassemble(word);
}
