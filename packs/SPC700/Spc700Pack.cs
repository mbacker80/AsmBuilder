namespace AsmBuilder.Packs;

public sealed class Spc700Pack : MosFamily
{
    public override string Name => "spc700";
    public override string[] Aliases => ["snes-apu"];
    public override string Description => "Super Nintendo sound processor";

    // The ! that other assemblers want before a 16 bit address is not in the assembler's syntax: here it may be there.
    public override byte[] Encode(string text) =>
        Packed(Processors.SPC700.Assemble(text.Replace("!", "")), text.Trim().Equals("nop", StringComparison.OrdinalIgnoreCase), code => Processors.SPC700.DecodeTable[(byte)code].Width);

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        string text = Processors.SPC700.Disassemble(data, offset);
        if (NoText(text)) return null;
        byte code = data[offset];
        Decoded Is(Flow flow = Flow.None, bool ends = false, bool relative = false) => Decoded(text, Processors.SPC700.DecodeTable[code].Width, data, offset, address, flow, ends, relative);
        return code switch
        {
            0x5F => Is(Flow.Jump, true),
            0x3F => Is(Flow.Call),
            0x2F => Is(Flow.Branch, true, true),
            0x2E or 0xDE or 0x6E or 0xFE => Is(Flow.Branch, relative: true),
            0x1F or 0x6F or 0x7F or 0xEF or 0xFF => Is(ends: true),
            _ => (code & 0x1F) == 0x10 || (code & 0x0F) == 3 ? Is(Flow.Branch, relative: true) : Is()
        };
    }

    public override string Number(Symbol s)
    {
        string name = s.Mnemonic, after = s.After.Replace(" ", "").ToLowerInvariant(), before = s.Before.Replace(" ", "").ToLowerInvariant();
        // The target is the last operand, after the one it tests.
        bool tests = name is "bbc" or "bbs" or "cbne" or "dbnz";
        if (tests ? before.Contains(',') : name[0] == 'b' && name != "brk") return Signed(s.Distance(tests && before != "y," ? 3 : 2, 1, 8));
        if (s.Hash) return "$" + ((byte)s.Within(-0x80, 0xFF)).ToString("X2");
        if (name == "tcall") return s.Within(0, 15).ToString();
        long value = s.Within(0, 0xFFFF);
        // Only MOV to and from X indexes a direct page address by Y.
        bool absolute = name is "jmp" or "call" or "tset1" or "tclr1" || after.StartsWith("+y") && !(name == "mov" && (before == "x," || after == "+y,x"));
        return absolute || before.EndsWith('!') ? "$" + value.ToString("X4") : Digits(value);
    }

    protected override string Set(string r, string value) => $"MOV {r},{value}";
    protected override string Compare(string r, string value) => $"CMP {r},{value}";
    protected override string Store(string r, string at) => $"MOV {at},{r}";
    protected override string Copy(string to, string from) => to != "A" && from != "A" ? null : $"MOV {to},{from}";
    protected override string Step(string r, bool up) => $"{(up ? "INC" : "DEC")} {r}";
    protected override string Add(string value) => "ADC A," + value;
    protected override string Subtract(string value) => "SBC A," + value;
    protected override string ClearCarry => "CLRC";
    protected override string SetCarry => "SETC";
    protected override string CallText => "CALL";
    protected override string Return1 => "RET";
    protected override string Near(ICode c, string label) => c.Reaches(label, -126, 129) ? "BRA" : null;

    protected override void Push(ICode c, IReadOnlyList<string> registers, bool pop, Function function)
    {
        foreach (string r in registers) c.Emit($"{(pop ? "POP" : "PUSH")} {r}");
    }
}
