namespace AsmBuilder.Packs;

public sealed class Upd96050Pack : UpdPack
{
    public override string Name => "upd96050";
    public override string[] Aliases => ["st010"];
    public override string Description => "ST010 and ST011 in Super Nintendo cartridges";
    protected override int Words => 8192;
    protected override int DataWords => 2048;
    protected override int DpBits => 11;
    protected override int RpBits => 11;
    protected override string[] Sources => Processors.UPD96050.SourceNames;
    protected override string[] Destinations => Processors.UPD96050.DestinationNames;
    public override bool Knows(string mnemonic) => Processors.UPD96050.InstrToIndex(mnemonic) >= 0;
    protected override uint Assemble(string text) => Processors.UPD96050.Assemble(text);
    protected override string Print(uint word) => Processors.UPD96050.Disassemble(word);
    protected override uint Target(uint word) => word >> 2 & 0x7FF | (word & 3) << 11;
    protected override int BranchCode(string mnemonic) => Knows(mnemonic) ? Array.IndexOf(Processors.UPD96050.JumpTable, (byte)Processors.UPD96050.InstrToIndex(mnemonic)) : -1;
}
