namespace AsmBuilder.Packs;

public sealed class Arm9Pack : ArmPack
{
    public override string Name => "arm946es";
    public override string[] Aliases => ["arm9", "nds"];
    public override string Description => "Nintendo DS main processor, 32 bit ARM code (ARMv5TE)";
    protected override uint Assemble(string text) => Processors.ARM946ES.Assemble(text);
    protected override string Print(uint word) => Processors.ARM946ES.Disassemble(word);
}

public sealed class Arm9ThumbPack : ThumbPack
{
    public override string Name => "arm946es-thumb";
    public override string[] Aliases => ["arm9-thumb", "nds-thumb"];
    public override string Description => "Nintendo DS main processor, 16 bit Thumb code (ARMv5TE)";
    protected override bool PopReturns => true;
    protected override ushort Assemble(string text) => Processors.ARM946ES.AssembleThumb(text);
    protected override string Print(ushort word) => Processors.ARM946ES.DisassembleThumb(word);
}
