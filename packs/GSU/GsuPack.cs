namespace AsmBuilder.Packs;

public sealed class GsuPack : LanguagePack
{
    public override string Name => "gsu";
    public override string[] Aliases => ["superfx"];
    public override string Description => "Super FX, the graphics chip in Super Nintendo cartridges";
    public override int WordBytes => 2;

    public override bool Knows(string mnemonic) => Processors.GSU.InstrToIndex(mnemonic) >= 0;

    public override byte[] Encode(string text)
    {
        for (byte alt = 0; alt < 4; alt++)
        {
            uint code = Processors.GSU.Assemble(text, alt);
            if (code == uint.MaxValue) continue;
            byte[] bytes = Bytes(code, Processors.GSU.DecodeTable[alt << 8 | (byte)code].Width);
            return alt == 0 ? bytes : [(byte)(0x3C + alt), .. bytes];
        }
        return null;
    }

    // ALT1 to ALT3 last until the first instruction that is no prefix.
    private int alt;
    public override void Reset() => alt = 0;
    public override string State { get => alt == 0 ? "" : alt.ToString(); set => alt = value == "" ? 0 : value[0] - '0'; }

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        byte code = data[offset];
        string text = Processors.GSU.Disassemble(data, offset);
        if (NoText(text)) return null;
        int length = Processors.GSU.DecodeTable[code].Width;
        if (code is >= 0x3D and <= 0x3F)
        {
            // Together with the instruction that it belongs to, if its name says so.
            byte mode = (byte)(code - 0x3C);
            string both = offset + 1 < data.Length ? Processors.GSU.Disassemble(data, offset + 1, mode).ToLowerInvariant() : null;
            if (!NoText(both) && Encode(both) is { Length: > 1 } bytes && offset + bytes.Length <= data.Length && bytes.AsSpan().SequenceEqual(data.AsSpan(offset, bytes.Length)))
            {
                alt = 0;
                return new Decoded { Length = bytes.Length, Text = both, Ends = data[offset + 1] is >= 0x98 and <= 0x9D || both.StartsWith("iwt r15,"), Delay = 1 };
            }
            alt |= mode;
            return new Decoded { Length = 1, Text = text.ToLowerInvariant() };
        }
        var what = new Decoded { Length = length, Text = text.ToLowerInvariant(), Plain = text.ToLowerInvariant() };
        if (alt != 0)
        {
            string means = Processors.GSU.Disassemble(data, offset, (byte)alt).ToLowerInvariant();
            if (means != what.Text) what.Note = $"alt{alt}: {means}";
        }
        // TO, WITH and FROM; branches leave the mode as it is too.
        if (code is not (>= 0x10 and <= 0x2F or >= 0xB0 and <= 0xBF or >= 0x05 and <= 0x0F)) alt = 0;
        if (code is >= 0x05 and <= 0x0F)
        {
            (what.Flow, what.Ends) = (Flow.Branch, code == 0x05);
            what.Target = address & 0xFFFF0000 | address + 2 + (uint)(sbyte)data[offset + 1] & 0xFFFF;
            what.Text = LastIsTarget(what.Text);
        }
        else if (code == 0xFF)
        {
            (what.Flow, what.Ends, what.Target) = (Flow.Jump, true, address & 0xFFFF0000 | BitConverter.ToUInt16(data, offset + 1));
            what.Text = "iwt r15, #" + AsmBuilder.Decoded.Label;
        }
        else what.Ends = code is 0 or >= 0x98 and <= 0x9D;
        what.Delay = 1;
        return what;
    }

    public override string Number(Symbol s) =>
        s.Mnemonic is "bra" or "bge" or "blt" or "bne" or "beq" or "bpl" or "bmi" or "bcc" or "bcs" or "bvc" or "bvs" ? s.Distance(2, 1, 8).ToString()
        : "$" + s.Within(0, 0xFFFF).ToString("X");

    public override bool IsBranch(byte[] code) => code[0] is >= 0x05 and <= 0x0F && code.Length == 2 || code[0] is >= 0x98 and <= 0x9D && code.Length == 1 || code[0] == 0xFF && code.Length == 3;

    private const string Scratch = "R9", Stack = "R10", Link = "R11";

    // R15 is the program counter.
    public override string Register(string name) =>
        name.Length is 2 or 3 && name[0] is 'r' or 'R' && int.TryParse(name.AsSpan(1), System.Globalization.NumberStyles.None, null, out int n) && n < 15 ? "R" + n : null;
    public override int Bits(string register) => 16;
    protected override string ReturnRegister(Operand value) => "R0";

    private static void With(ICode c, string register, string instruction)
    {
        c.Emit("WITH " + register);
        c.Emit(instruction);
    }

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        if (value.IsRegister) { if (register != value.Text) With(c, value.Text, "TO " + register); }
        else if (value.IsLabel) c.Emit($"IWT {register},#{value.Text}");
        else
        {
            uint n = Fit(value.Value, 16);
            c.Emit(!wide && (short)n is >= -128 and <= 127 ? $"IBT {register},#${n & 0xFF:X2}" : $"IWT {register},#${n:X4}");
        }
    }

    public override void Math(ICode c, string register, string op, Operand value)
    {
        if (op is "<<" or ">>")
        {
            int by = Shift(value, 16);
            if (by >= 8)
            {
                With(c, register, op == "<<" ? "LOB" : "HIB");
                if (op == "<<") With(c, register, "SWAP");
                by -= 8;
            }
            for (; by > 0; by--) With(c, register, op == "<<" ? "ADD " + register : "LSR");
            return;
        }
        if (op is not ("+=" or "-=")) throw Operator(op);
        bool add = op == "+=";
        string with = value.Text;
        if (value.IsNumber)
        {
            int n = (short)Fit(value.Value, 16);
            if (n < 0 && n > -16) (n, add) = (-n, !add);
            if (n is >= 0 and <= 2) { for (; n > 0; n--) c.Emit((add ? "INC " : "DEC ") + register); return; }
            if (n is > 0 and < 16) { With(c, register, (add ? "ADD #" : "SUB #") + n); return; }
        }
        if (!value.IsRegister)
        {
            NotScratch(register, Scratch);
            Load(c, with = Scratch, value);
        }
        With(c, register, (add ? "ADD " : "SUB ") + with);
    }

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        string other = value.Text;
        if (value.IsNumber && value.Value == 0 && op is not (">" or "<=")) With(c, register, "SUB #0");
        else
        {
            if (!value.IsRegister)
            {
                NotScratch(register, Scratch);
                Load(c, other = Scratch, value);
            }
            if (op is ">" or "<=") (register, other, op) = (other, register, Swapped(op));
            c.Emit("FROM " + register);
            c.Emit("CMP " + other);
        }
        string When(string o) => o switch { "==" => "BEQ", "!=" => "BNE", "<" => "BLT", _ => "BGE" };
        if (c.Reaches(label, -126, 129)) { c.Emit($"{When(op)} :{label}"); c.Emit("NOP"); return; }
        string skip = c.Unique("skip");
        c.Emit($"{When(Opposite(op))} :{skip}");
        c.Emit("NOP");
        Far(c, label);
        c.Label(skip);
    }

    private static void Far(ICode c, string label)
    {
        c.Emit("IWT R15,#:" + label);
        c.Emit("NOP");
    }

    public override void Jump(ICode c, string label)
    {
        if (!c.Reaches(label, -126, 129)) { Far(c, label); return; }
        c.Emit("BRA :" + label);
        c.Emit("NOP");
    }

    public override void CallLabel(ICode c, string label)
    {
        c.Emit("LINK #4");
        Far(c, label);
    }

    public override string Hook(string label, bool call) => call ? throw Missing("call in one instruction; use -j") : "IWT R15,#:" + label;

    private static IEnumerable<string> Frame(Function function) => function.Saved.Where(r => r != Link).Prepend(Link);

    public override void Enter(ICode c, Function function)
    {
        if (function.Bare) return;
        foreach (string r in Frame(function))
        {
            c.Emit("DEC " + Stack);
            c.Emit("DEC " + Stack);
            c.Emit("FROM " + r);
            c.Emit($"STW {Stack}");
        }
    }

    public override void Leave(ICode c, Function function)
    {
        if (!function.Bare)
            foreach (string r in Frame(function).Reverse())
            {
                c.Emit("TO " + r);
                c.Emit($"LDW {Stack}");
                c.Emit("INC " + Stack);
                c.Emit("INC " + Stack);
            }
        c.Emit("JMP " + Link);
        c.Emit("NOP");
    }
}
