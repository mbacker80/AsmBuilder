namespace AsmBuilder.Packs;

public sealed class Armv3Pack : ArmPack
{
    public override string Name => "armv3";
    public override string[] Aliases => ["arm60"];
    public override string Description => "ARMv3, before Thumb";
    protected override string Back => "mov pc, lr";
    protected override uint Assemble(string text) => Processors.ARMv3.Assemble(text);
    protected override string Print(uint word) => Processors.ARMv3.Disassemble(word);
}
