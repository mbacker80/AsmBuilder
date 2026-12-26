namespace AsmBuilder.Packs;

public sealed class Upd77C25Pack : UpdPack
{
    public override string Name => "upd77c25";
    public override string[] Aliases => ["dsp1"];
    public override string Description => "DSP-1 to DSP-4 in Super Nintendo cartridges";
    protected override int Words => 2048;
    protected override int DataWords => 256;
    protected override int DpBits => 8;
    protected override int RpBits => 10;
    protected override string[] Sources => Processors.UPD77C25.SourceNames;
    protected override string[] Destinations => Processors.UPD77C25.DestinationNames;
    public override bool Knows(string mnemonic) => Processors.UPD77C25.InstrToIndex(mnemonic) >= 0;
    protected override uint Assemble(string text) => Processors.UPD77C25.Assemble(text);
    protected override string Print(uint word) => Processors.UPD77C25.Disassemble(word);
    protected override uint Target(uint word) => word >> 2 & 0x7FF;
    protected override int BranchCode(string mnemonic) => Knows(mnemonic) ? Array.IndexOf(Processors.UPD77C25.JumpTable, (byte)Processors.UPD77C25.InstrToIndex(mnemonic)) : -1;
}
