namespace AsmBuilder.Packs;

public sealed class Sh4Pack : SuperHPack
{
    public override string Name => "sh4";
    public override string[] Aliases => ["dreamcast"];
    public override string Description => "Sega Dreamcast, with its floating point unit";
    protected override uint Assemble(string text) => Processors.SH4.Assemble(text);
    protected override string Print(ushort word) => Processors.SH4.Disassemble(word);

    public override string FloatRegister(string name)
    {
        name = name.ToUpperInvariant();
        if (!name.StartsWith("FR") && name.StartsWith('F')) name = "FR" + name.Substring(1);
        return name.StartsWith("FR") && int.TryParse(name.AsSpan(2), out int n) && n is >= 0 and < 16 ? "FR" + n : null;
    }

    public override void LoadFloat(ICode c, string register, Operand value, bool convert)
    {
        Load(c, "R1", value, true);
        c.Emit("LDS R1,FPUL");
        c.Emit($"{(convert ? "FLOAT" : "FSTS")} FPUL,{register}");
    }

    public override void MoveFloat(ICode c, string to, string from) => c.Emit($"FMOV {from},{to}");
}
