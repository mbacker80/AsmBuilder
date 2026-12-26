namespace AsmBuilder.Packs;

public abstract class Z80Family : LanguagePack
{
    protected abstract uint Assemble(string text);
    protected abstract int Width(uint code);
    protected virtual string[] Pairs => ["BC", "DE", "HL"];

    public override int WordBytes => 2;

    // The bytes come in a number, the first lowest; 0 is what the assembler does not take, and NOP.
    public override byte[] Encode(string text)
    {
        uint code = Assemble(text);
        if (code == 0 && !text.Trim().Equals("nop", StringComparison.OrdinalIgnoreCase)) return null;
        return Width(code) is > 0 and var size ? Bytes(code, size) : null;
    }

    public override string Number(Symbol s) =>
        s.Mnemonic is "jr" or "djnz" ? Signed(s.Distance(2, 1, 8)) : s.Within(0, 0xFFFF).ToString();

    protected abstract string Print(byte[] data, int offset);

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        string text = Print(data, offset);
        if (NoText(text)) return null;
        uint code = 0;
        for (int i = 0; i < 4 && offset + i < data.Length; i++) code |= (uint)data[offset + i] << i * 8;
        var what = new Decoded { Length = Width(code), Text = text, Plain = text };
        if (what.Length == 0) return null;
        string name = text.Split(' ')[0];
        bool plain = !text.Contains(' '), conditional = text.Contains(','), number = text.Contains('$') && !text.Contains('(');
        uint Absolute() => address & 0xFFFF0000 | code >> 8 & 0xFFFF;
        switch (name)
        {
            case "jr" or "djnz":
                what.Flow = conditional || name == "djnz" ? Flow.Branch : Flow.Jump;
                what.Target = address + 2 + (uint)(sbyte)data[offset + 1];
                what.Ends = what.Flow == Flow.Jump;
                break;
            case "jp" when number: (what.Flow, what.Target, what.Ends) = (conditional ? Flow.Branch : Flow.Jump, Absolute(), !conditional); break;
            case "call": (what.Flow, what.Target) = (Flow.Call, Absolute()); break;
            case "rst": (what.Flow, what.Target) = (Flow.Call, code & 0x38); break;
            case "jp": what.Ends = true; break;
            case "ret" or "reti" or "retn": what.Ends = plain; break;
        }
        if (what.Flow != Flow.None) what.Text = LastIsTarget(text);
        return what;
    }

    public override string Register(string name)
    {
        name = name.ToUpperInvariant();
        return name is "A" or "B" or "C" or "D" or "E" or "H" or "L" or "SP" || Pairs.Contains(name) ? name : null;
    }

    public override int Bits(string register) => register == "SP" || Pairs.Contains(register) ? 16 : 8;

    public override bool Overlaps(string a, string b)
    {
        (a, b) = (a.ToUpperInvariant(), b.ToUpperInvariant());
        return a == b || Pairs.Contains(a) && (High(a) == b || Low(a) == b) || Pairs.Contains(b) && (High(b) == a || Low(b) == a);
    }

    protected static string High(string pair) => pair[0] == 'I' ? pair + "H" : pair[..1];
    protected static string Low(string pair) => pair[0] == 'I' ? pair + "L" : pair[1..];

    private static string Part(Operand v, bool high) => v.IsRegister ? high ? High(v.Text) : Low(v.Text)
        : v.IsLabel ? (high ? ">" : "<") + v.Text : (Fit(v.Value, 16) >> (high ? 8 : 0) & 0xFF).ToString();

    private string Byte(Operand v) => !v.IsRegister ? v.IsLabel ? v.Text : Fit(v.Value, 8).ToString()
        : Bits(v.Text) == 8 ? v.Text : throw new SourceError($"{v.Text} has 16 bits, not 8");

    private void Check16(string register, Operand v)
    {
        if (register == "SP" || v.IsRegister && (Bits(v.Text) != 16 || v.Text == "SP")) throw new SourceError($"This cannot be done with {(register == "SP" ? register : v.Text)}");
    }

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        if (Bits(register) == 8) { c.Emit($"LD {register},{Byte(value)}"); return; }
        if (!value.IsRegister) { c.Emit($"LD {register},{(value.IsLabel ? value.Text : Fit(value.Value, 16).ToString())}"); return; }
        string from = value.Text;
        if (register == "SP") c.Emit($"LD SP,{from}");
        else if (Bits(from) == 8)
        {
            c.Emit($"LD {Low(register)},{from}");
            c.Emit($"LD {High(register)},0");
        }
        else if (from == "SP") throw new SourceError("SP cannot be copied with one instruction; load HL with 0 and add SP");
        else if (register[0] == 'I' || from[0] == 'I') { c.Emit("PUSH " + from); c.Emit("POP " + register); }
        else
        {
            c.Emit($"LD {High(register)},{High(from)}");
            c.Emit($"LD {Low(register)},{Low(from)}");
        }
    }

    public override void Math(ICode c, string register, string op, Operand value)
    {
        bool add = op == "+=";
        if (op is "<<" or ">>") ShiftBits(c, register, op == "<<", Shift(value, Bits(register)));
        else if (op is not ("+=" or "-=")) throw Operator(op);
        else if (Bits(register) == 8) Math8(c, register, add, value);
        else Math16(c, register, add, value);
    }

    private void Math8(ICode c, string r, bool add, Operand value)
    {
        string v = Byte(value);
        if (value.IsNumber && v is "1" or "255") { c.Emit($"{(add == (v == "1") ? "INC" : "DEC")} {r}"); return; }
        if (r == "A") { c.Emit($"{(add ? "ADD A," : "SUB ")}{v}"); return; }
        c.Emit("PUSH AF");
        if (v == "A" && !add)
        {
            // r - A is -(A - r)
            c.Emit("SUB " + r);
            c.Emit("CPL");
            c.Emit("INC A");
        }
        else if (v == "A") c.Emit("ADD A," + r);
        else
        {
            c.Emit("LD A," + r);
            c.Emit($"{(add ? "ADD A," : "SUB ")}{v}");
        }
        c.Emit($"LD {r},A");
        c.Emit("POP AF");
    }

    private void Math16(ICode c, string r, bool add, Operand value)
    {
        if (value.IsNumber)
        {
            int n = (short)Fit(value.Value, 16);
            if (!add) n = -n;
            if (n is >= -4 and <= 4)
            {
                for (int k = System.Math.Abs(n); k > 0; k--) c.Emit($"{(n < 0 ? "DEC" : "INC")} {r}");
                return;
            }
        }
        if (add && value.IsRegister && r == "HL" && value.Text is "BC" or "DE" or "HL" or "SP") { c.Emit($"ADD HL,{value.Text}"); return; }
        bool small = value.IsRegister && Bits(value.Text) == 8;
        if (small && value.Text == "A") throw new SourceError($"A is needed to change {r}; use another register");
        if (!small) Check16(r, value);
        else if (r == "SP") Check16(r, value);
        c.Emit("PUSH AF");
        c.Emit("LD A," + Low(r));
        c.Emit($"{(add ? "ADD A," : "SUB ")}{(small ? value.Text : Part(value, false))}");
        c.Emit($"LD {Low(r)},A");
        c.Emit("LD A," + High(r));
        c.Emit($"{(add ? "ADC A," : "SBC A,")}{(small ? value.Text == High(r) || value.Text == Low(r) ? throw new SourceError($"{value.Text} is a part of {r}") : "0" : Part(value, true))}");
        c.Emit($"LD {High(r)},A");
        c.Emit("POP AF");
    }

    private void ShiftBits(ICode c, string r, bool left, int by)
    {
        if (Bits(r) == 8)
        {
            if (r.Length > 1) throw new SourceError($"{r} cannot be shifted");
            for (; by > 0; by--) c.Emit($"{(left ? "SLA" : "SRL")} {r}");
            return;
        }
        if (r == "SP" || r[0] == 'I') throw new SourceError($"{r} cannot be shifted");
        if (by >= 8)
        {
            c.Emit(left ? $"LD {High(r)},{Low(r)}" : $"LD {Low(r)},{High(r)}");
            c.Emit($"LD {(left ? Low(r) : High(r))},0");
            for (by -= 8; by > 0; by--) c.Emit(left ? $"SLA {High(r)}" : $"SRL {Low(r)}");
            return;
        }
        for (; by > 0; by--)
        {
            if (left && r == "HL") { c.Emit("ADD HL,HL"); continue; }
            c.Emit(left ? $"SLA {Low(r)}" : $"SRL {High(r)}");
            c.Emit(left ? $"RL {High(r)}" : $"RR {Low(r)}");
        }
    }

    private static void When(ICode c, string flag, string label) => c.Emit($"{(c.Reaches(label, -126, 129) ? "JR" : "JP")} {flag},:{label}");

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        int bits = Bits(register);
        if (value.IsNumber && op is ">" or "<=")
        {
            // Above n is at least n + 1.
            uint n = Fit(value.Value, bits);
            if (n == (1u << bits) - 1)
            {
                if (op == "<=") Jump(c, label);
                return;
            }
            (op, value) = (op == ">" ? ">=" : "<", Operand.Number(n + 1));
        }
        if (bits == 8) Branch8(c, register, op, value, label);
        else Branch16(c, register, op, value, label);
    }

    private void Branch8(ICode c, string a, string op, Operand value, string label)
    {
        string b = Byte(value);
        if (a != "A" && b == "0" && op is "==" or "!=")
        {
            c.Emit("INC " + a);
            c.Emit("DEC " + a);
        }
        else
        {
            // With the sides exchanged > and <= need one jump only, and nothing has to go to A when it is there.
            if (value.IsRegister && (b == "A" || a != "A" && op is ">" or "<=")) (a, b, op) = (b, a, Swapped(op));
            if (value.IsLabel && op is ">" or "<=") b = a == "A" ? throw new SourceError("Compare A with < or >= of a label") : b;
            if (a != "A") c.Emit("LD A," + a);
            c.Emit("CP " + b);
        }
        switch (op)
        {
            case "==": When(c, "Z", label); break;
            case "!=": When(c, "NZ", label); break;
            case "<": When(c, "C", label); break;
            case ">=": When(c, "NC", label); break;
            case "<=": When(c, "Z", label); When(c, "C", label); break;
            default:
                string skip = c.Unique("skip");
                When(c, "Z", skip);
                When(c, "NC", label);
                c.Label(skip);
                break;
        }
    }

    private void Branch16(ICode c, string a, string op, Operand value, string label)
    {
        Check16(a, value);
        var left = Operand.Register(a);
        if (op is "==" or "!=")
        {
            if (value.IsNumber && value.Value == 0)
            {
                c.Emit("LD A," + Low(a));
                c.Emit("OR " + High(a));
                When(c, op == "==" ? "Z" : "NZ", label);
                return;
            }
            string skip = c.Unique("skip");
            c.Emit("LD A," + Low(a));
            c.Emit("CP " + Part(value, false));
            When(c, "NZ", op == "!=" ? label : skip);
            c.Emit("LD A," + High(a));
            c.Emit("CP " + Part(value, true));
            When(c, op == "!=" ? "NZ" : "Z", label);
            c.Label(skip);
            return;
        }
        if (op is ">" or "<=") (left, value, op) = (value, left, Swapped(op));
        c.Emit("LD A," + Part(left, false));
        c.Emit("SUB " + Part(value, false));
        c.Emit("LD A," + Part(left, true));
        c.Emit("SBC A," + Part(value, true));
        When(c, op == "<" ? "C" : "NC", label);
    }

    public override void Jump(ICode c, string label) => c.Emit((c.Reaches(label, -126, 129) ? "JR :" : "JP :") + label);
    public override void CallLabel(ICode c, string label) => c.Emit("CALL :" + label);
    public override string Hook(string label, bool call) => (call ? "CALL :" : "JP :") + label;

    protected override string ReturnRegister(Operand value) => value.IsRegister && Bits(value.Text) == 8 ? "A" : "HL";

    // A number does not say how many bits the caller expects: a small one is in A and in HL.
    public override void Return(ICode c, Operand? value, string exit)
    {
        if (value is { IsNumber: true } v && v.Value is >= -128 and < 256) c.Emit($"LD A,{Fit(v.Value, 8)}");
        base.Return(c, value, exit);
    }

    public override IEnumerable<string> SavedRegisters(string word)
    {
        if (word is "a" or "af") return ["AF"];
        string r = Register(word);
        if (r is null or "SP") throw new SourceError($"'{word}' is not a register that can be saved");
        return [Bits(r) == 16 ? r : Pairs.First(p => High(p) == r || Low(p) == r)];
    }

    public override void Enter(ICode c, Function function)
    {
        if (!function.Bare) foreach (string r in function.Saved.Distinct()) c.Emit("PUSH " + r);
    }

    public override void Leave(ICode c, Function function)
    {
        if (!function.Bare) foreach (string r in function.Saved.Distinct().Reverse()) c.Emit("POP " + r);
        c.Emit("RET");
    }
}
