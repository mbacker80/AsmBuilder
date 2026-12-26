namespace AsmBuilder.Packs;

public sealed class Sm83Pack : Z80Family
{
    public override string Name => "sm83";
    public override string[] Aliases => ["gb", "gbc", "lr35902"];
    public override string Description => "Game Boy and Game Boy Color";
    // STOP is followed by a byte that nothing reads.
    protected override uint Assemble(string text) => Processors.SM83.Assemble(text.Trim().Equals("stop", StringComparison.OrdinalIgnoreCase) ? "STOP $00" : text);
    protected override string Print(byte[] data, int offset) => Processors.SM83.Disassemble(data, offset);
    protected override int Width(uint code) => Processors.SM83.Fetch((byte)code, (byte)(code >> 8), out var layout) < 0 ? 0 : layout.Width;

    public override string Number(Symbol s) => s.Mnemonic switch
    {
        "rst" => s.Within(0, 0x38).ToString("X2") + "h",
        "ldh" => "$" + (s.Value is >= 0xFF00 and <= 0xFFFF ? s.Value & 0xFF : s.Within(0, 0xFF)).ToString("X2"),
        _ => base.Number(s)
    };
}
