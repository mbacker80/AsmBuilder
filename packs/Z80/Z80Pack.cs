namespace AsmBuilder.Packs;

public sealed class Z80Pack : Z80Family
{
    public override string Name => "z80";
    public override string[] Aliases => ["sms", "gamegear"];
    public override string Description => "Zilog Z80: Master System, Game Gear, and the Genesis's sound processor";
    public override ushort ElfMachine => 220;
    protected override string[] Pairs => ["BC", "DE", "HL", "IX", "IY"];
    protected override uint Assemble(string text) => Processors.Z80.Assemble(text);
    // A prefix does nothing before an instruction without HL.
    protected override string Print(byte[] data, int offset)
    {
        string text = Processors.Z80.Disassemble(data, offset);
        return data[offset] is 0xDD or 0xFD && (data[offset + 1 < data.Length ? offset + 1 : offset] is 0xDD or 0xFD or 0xED || !text.Contains("ix") && !text.Contains("iy")) ? null : text;
    }

    public override string Register(string name) => name.ToUpperInvariant() is "IXH" or "IXL" or "IYH" or "IYL" ? name.ToUpperInvariant() : base.Register(name);

    protected override int Width(uint code)
    {
        int page = (byte)code switch { 0xCB => 1, 0xED => 2, 0xDD => 3, 0xFD => 4, _ => 0 };
        byte opcode = page == 0 ? (byte)code : (byte)(code >> 8);
        if (page >= 3 && opcode == 0xCB) (page, opcode) = (page + 2, (byte)(code >> 24));
        return Processors.Z80.Fetch(page, opcode, out var layout) < 0 ? 0 : layout.Width;
    }
}
