namespace AsmBuilder.Packs;

public sealed class Arm7Pack : ArmPack
{
    public override string Name => "arm7tdmi";
    public override string[] Aliases => ["arm", "gba"];
    public override string Description => "Game Boy Advance, 32 bit ARM code (ARMv4T)";
    protected override uint Assemble(string text) => Processors.ARM7TDMI.Assemble(text);
    protected override string Print(uint word) => Processors.ARM7TDMI.Disassemble(word);
}

public sealed class Arm7ThumbPack : ThumbPack
{
    public override string Name => "arm7tdmi-thumb";
    public override string[] Aliases => ["thumb", "gba-thumb"];
    public override string Description => "Game Boy Advance, 16 bit Thumb code (ARMv4T)";
    protected override ushort Assemble(string text) => Processors.ARM7TDMI.AssembleThumb(text);
    protected override string Print(ushort word) => Processors.ARM7TDMI.DisassembleThumb(word);
}
