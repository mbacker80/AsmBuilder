namespace AsmBuilder.Packs;

public sealed class W65C816Pack : MosFamily
{
    public override string Name => "w65c816";
    public override string[] Aliases => ["65816", "snes"];
    public override string Description => "Super Nintendo";

    private bool wideA, wideIndex;
    private readonly Dictionary<string, (bool, bool)> entered = new();

    public override void Reset() { wideA = wideIndex = false; entered.Clear(); }
    public override string State
    {
        get => (wideA ? "a" : "") + (wideIndex ? "x" : "");
        set => (wideA, wideIndex) = (value.Contains('a'), value.Contains('x'));
    }
    public override int Bits(string register) => (register == "A" ? wideA : wideIndex) ? 16 : 8;

    protected override void SameWidth(string a, string b)
    {
        if (Bits(a) != Bits(b)) throw new SourceError($"{a} has {Bits(a)} bits here and {b} {Bits(b)}");
    }

    private static bool OfA(string mnemonic) => mnemonic is "lda" or "adc" or "sbc" or "cmp" or "and" or "ora" or "eor" or "bit";
    private static bool OfIndex(string mnemonic) => mnemonic is "ldx" or "ldy" or "cpx" or "cpy";

    public override string Prepare(string text)
    {
        int hash = text.IndexOf('#');
        if (hash < 0) return text;
        string name = text[..hash].Trim().ToLowerInvariant(), number = text[(hash + 1)..].Trim();
        bool hex = number.StartsWith('$');
        if (!int.TryParse(hex ? number.AsSpan(1) : number, hex ? System.Globalization.NumberStyles.HexNumber : System.Globalization.NumberStyles.AllowLeadingSign, null, out int value)) return text;
        if (name is "sep" or "rep")
        {
            if ((value & 0x20) != 0) wideA = name == "rep";
            if ((value & 0x10) != 0) wideIndex = name == "rep";
        }
        if (hex || !OfA(name) && !OfIndex(name)) return text;
        int bits = Bits(OfA(name) ? "A" : "X");
        return $"{text[..hash]}#${Fit(value, bits).ToString(bits == 16 ? "X4" : "X2")}";
    }

    public override byte[] Encode(string text)
    {
        // BRK and COP carry a number.
        string plain = text.Trim().ToLowerInvariant();
        bool zero = plain == "brk" || plain.StartsWith("brk #") && plain[5..].Trim('$', 'x', '0', ' ') == "";
        return Packed(Processors.W65C816.Assemble(plain == "brk" ? "BRK #$00" : text), zero, code => Width(code, text));
    }

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        byte code = data[offset];
        bool ofA = (code & 0x1F) == 0x09, ofIndex = code is 0xA0 or 0xA2 or 0xC0 or 0xE0;
        int width = ofA ? Bits("A") / 8 : ofIndex ? Bits("X") / 8 : 0;
        string text = Processors.W65C816.Disassemble(data, offset, width);
        if (NoText(text)) return null;
        if (code is 0xC2 or 0xE2)
        {
            if ((data[offset + 1] & 0x20) != 0) wideA = code == 0xC2;
            if ((data[offset + 1] & 0x10) != 0) wideIndex = code == 0xC2;
        }
        Decoded Is(Flow flow = Flow.None, bool ends = false, bool relative = false) => Decoded(text, width > 0 ? 1 + width : Processors.W65C816.DecodeTable[code].Width, data, offset, address, flow, ends, relative);
        return code switch
        {
            0x4C or 0x5C => Is(Flow.Jump, true),
            0x20 or 0x22 => Is(Flow.Call),
            0x80 or 0x82 => Is(Flow.Branch, true, true),
            0x62 => Is(Flow.Address, relative: true),
            0x6C or 0x7C or 0xDC or 0x60 or 0x6B or 0x40 or 0xDB => Is(ends: true),
            _ => (code & 0x1F) == 0x10 ? Is(Flow.Branch, relative: true) : Is()
        };
    }

    // An accumulator or index immediate is as wide as it is written: #$12 one byte, #$0012 two.
    private static int Width(uint code, string text)
    {
        byte opcode = (byte)code;
        if ((opcode & 0x1F) != 0x09 && opcode is not (0xA0 or 0xA2 or 0xC0 or 0xE0)) return Processors.W65C816.DecodeTable[opcode].Width;
        string number = text[(text.IndexOf('#') + 1)..].Trim();
        return number.StartsWith('$') && number.Length - 1 > 2 || code >> 8 > 0xFF ? 3 : 2;
    }

    public override string Number(Symbol s)
    {
        string name = s.Mnemonic;
        if (name is "brl" or "per") return Signed(s.Distance(3, 1, 16));
        if (name[0] == 'b' && name is not ("bit" or "brk")) return Signed(s.Distance(2, 1, 8));
        if (s.Hash)
        {
            bool wide = OfA(name) ? wideA : OfIndex(name) && wideIndex;
            return "$" + (wide ? ((ushort)s.Within(-0x8000, 0xFFFF)).ToString("X4") : ((byte)s.Within(-0x80, 0xFF)).ToString("X2"));
        }
        char before = s.Before.TrimEnd() is { Length: > 0 } b ? b[^1] : ' ';
        if (name is "jsl" || name is "jml" && before != '[') return "$" + s.Within(0, 0xFFFFFF).ToString("X6");
        // In the bank the instruction is in.
        if (name is "jmp" or "jsr" && before != '(' && s.Value >> 16 == s.Address >> 16) return "$" + (s.Value & 0xFFFF).ToString("X4");
        if (name is "jmp" or "jsr" or "jml" or "pea" || IndexedByY(s) && s.Value <= 0xFF && name is not ("ldx" or "stx")) return "$" + s.Within(0, 0xFFFF).ToString("X4");
        return Digits(s.Within(0, 0xFFFFFF));
    }

    protected override string Copy(string to, string from) => $"T{from}{to}";
    protected override string Step(string r, bool up) => r == "A" ? up ? "INC A" : "DEC A" : base.Step(r, up);
    protected override string Near(ICode c, string label) => c.Reaches(label, -126, 129) ? "BRA" : null;

    protected override void Push(ICode c, IReadOnlyList<string> registers, bool pop, Function function)
    {
        if (!pop) entered[function.Name] = (wideA, wideIndex);
        else if (registers.Count > 0 && entered[function.Name] != (wideA, wideIndex)) throw new SourceError("The registers have another width here than at the start of the function, which saved them");
        foreach (string r in registers) c.Emit((pop ? "PL" : "PH") + r);
    }
}
