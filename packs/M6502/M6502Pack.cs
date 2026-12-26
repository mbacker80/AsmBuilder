namespace AsmBuilder.Packs;

public sealed class M6502Pack : MosFamily
{
    public override string Name => "m6502";
    public override string[] Aliases => ["6502", "nes"];
    public override string Description => "MOS 6502: Nintendo Entertainment System";

    public override byte[] Encode(string text) => Packed(Processors.M6502.Assemble(text), text.Trim().Equals("brk", StringComparison.OrdinalIgnoreCase), Width);

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        string text = Processors.M6502.Disassemble(data, offset);
        if (NoText(text)) return null;
        byte code = data[offset];
        Decoded Is(Flow flow = Flow.None, bool ends = false, bool relative = false) => Decoded(text, Width(code), data, offset, address, flow, ends, relative);
        return code switch
        {
            0x4C => Is(Flow.Jump, true),
            0x20 => Is(Flow.Call),
            0x6C or 0x60 or 0x40 => Is(ends: true),
            _ => (code & 0x1F) == 0x10 ? Is(Flow.Branch, relative: true) : Is()
        };
    }

    private static unsafe int Width(uint code)
    {
        Processors.M6502.ICacheEntry entry = default;
        int index = Processors.M6502.Fetch((byte)code);
        return index < 0 || Processors.M6502.FetchRegs(Bytes(code, 4), 0, index, &entry) < 0 ? 0 : entry.Width;
    }

    public override string Number(Symbol s)
    {
        string name = s.Mnemonic;
        if (name[0] == 'b' && name is not ("bit" or "brk")) return Signed(s.Distance(2, 1, 8));
        if (s.Hash) return "$" + ((byte)s.Within(-0x80, 0xFF)).ToString("X2");
        long value = s.Within(0, 0xFFFF);
        // JMP and JSR have no short address, and only these index a zero page address by Y.
        bool absolute = name is "jmp" or "jsr" || IndexedByY(s) && name is not ("ldx" or "stx" or "lax" or "sax");
        return absolute ? "$" + value.ToString("X4") : Digits(value);
    }

    // Only A can be pushed: X and Y go through it, and what it holds meanwhile through memory.
    protected override void Push(ICode c, IReadOnlyList<string> registers, bool pop, Function function)
    {
        bool index = registers.Any(r => r != "A"), saved = registers.Contains("A");
        // Pushed first and popped last, a saved A needs no memory at the end.
        bool keep = index && !(pop && saved);
        if (!pop && saved) c.Emit("PHA");
        if (keep) c.Emit(Store("A", Scratch(c)));
        foreach (string r in registers.Where(r => r != "A"))
        {
            c.Emit(pop ? "PLA" : Copy("A", r));
            c.Emit(pop ? Copy(r, "A") : "PHA");
        }
        if (keep) c.Emit(Set("A", Scratch(c)));
        if (pop && saved) c.Emit("PLA");
    }
}
