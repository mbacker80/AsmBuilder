namespace AsmBuilder.Packs;

public abstract class SuperHPack : LanguagePack
{
    protected abstract uint Assemble(string text);
    private const string Scratch = "R1";

    public override int Alignment => 2;
    public override ushort ElfMachine => 42;

    public override byte[] Encode(string text) => Assemble(text) is var word && word != 0 ? Bytes(word, 2, BigEndian) : null;

    public override string Number(Symbol s)
    {
        string m = s.Mnemonic;
        if (m[0] == 'b') return Hex(s.Distance(4, 2, m is "bra" or "bsr" ? 13 : 9));
        // mov.l :label, r0 and mova :label, r0: from pc.
        if (m is "mov.w" or "mov.l" or "mova" && !s.Bracketed && !s.Hash)
        {
            long distance = (int)((uint)s.Value - (m == "mov.w" ? s.Address + 4 : s.Address + 4 & ~3u));
            if (!s.Final) distance = 0;
            if (distance < 0 || distance > (m == "mov.w" ? 510 : 1020)) throw new SourceError("The address is not close enough behind the instruction");
            return $"@(${distance:X},PC)";
        }
        return Hex((int)s.Value);
    }

    protected abstract string Print(ushort word);

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        if (offset + 2 > data.Length) return null;
        ushort w = (ushort)(BigEndian ? data[offset] << 8 | data[offset + 1] : data[offset + 1] << 8 | data[offset]);
        string text = Print(w);
        if (NoText(text)) return null;
        var what = new Decoded { Length = 2, Text = text, Plain = text };
        if (w >> 8 is 0x89 or 0x8B or 0x8D or 0x8F) (what.Flow, what.Target) = (Flow.Branch, address + 4 + (uint)((sbyte)w * 2));
        else if (w >> 12 is 10 or 11) (what.Flow, what.Target, what.Ends) = (w >> 12 == 10 ? Flow.Branch : Flow.Call, address + 4 + (uint)((w << 20) >> 19), w >> 12 == 10);
        else if (w >> 12 == 9) (what.Flow, what.Target, what.Size) = (Flow.Data, address + 4 + (uint)(w & 255) * 2, 2);
        else if (w >> 12 == 13) (what.Flow, what.Target, what.Size) = (Flow.Data, (address + 4 & ~3u) + (uint)(w & 255) * 4, 4);
        else if (w >> 8 == 0xC7) (what.Flow, what.Target) = (Flow.Address, (address + 4 & ~3u) + (uint)(w & 255) * 4);
        else what.Ends = w is 0x000B or 0x002B || (w & 0xF0FF) is 0x402B or 0x0023;
        if (what.Ends) what.Delay = 1;
        if (what.Flow is Flow.Branch or Flow.Call) what.Text = LastIsTarget(text);
        else if (what.Flow != Flow.None) what.Text = System.Text.RegularExpressions.Regex.Replace(text, @"@\([^)]*\)", Decoded.Label);
        return what;
    }

    public override bool IsBranch(byte[] code)
    {
        int w = BigEndian ? code[0] << 8 | code[1] : code[1] << 8 | code[0];
        return w >> 12 is 0xA or 0xB || w >> 8 is 0x8D or 0x8F || w is 0x000B or 0x002B || (w & 0xF0FF) is 0x402B or 0x400B or 0x0023 or 0x0003;
    }

    public override string Register(string name)
    {
        name = name.ToUpperInvariant();
        if (name == "SP") return "R15";
        return name.StartsWith('R') && int.TryParse(name.AsSpan(1), out int n) && n is >= 0 and < 16 && name == "R" + n ? name : null;
    }

    // Bytes are added with their sign, so each is one too many or few for the one before it.
    private static void Number(ICode c, string r, int v, bool wide)
    {
        if (!wide && v is >= 128 and < 256) { c.Emit($"MOV #{v - 256},{r}"); c.Emit($"EXTU.B {r},{r}"); return; }
        var parts = new List<int>();
        for (int k = 0; k < 4; k++) { parts.Add((sbyte)v); v = v - (sbyte)v >> 8; }
        int at = 3;
        if (!wide) while (at > 0 && parts[at] == 0 && !(at == 3 && parts[3] != 0)) at--;
        c.Emit($"MOV #{parts[at]},{r}");
        while (--at >= 0)
        {
            if (!wide && parts[at] == 0 && at > 0 && parts[at - 1] is var next)
            {
                c.Emit("SHLL16 " + r);
                at--;
                if (next != 0) c.Emit($"ADD #{next},{r}");
                continue;
            }
            c.Emit("SHLL8 " + r);
            if (wide || parts[at] != 0) c.Emit($"ADD #{parts[at]},{r}");
        }
    }

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        if (value.IsRegister) c.Emit($"MOV {value.Text},{register}");
        else if (value.IsLabel) Number(c, register, (int)c.Lookup(value.Text), true);
        else Number(c, register, (int)value.Value, wide);
    }

    private string InRegister(ICode c, string register, Operand value)
    {
        if (value.IsRegister) return value.Text;
        NotScratch(register, Scratch);
        Load(c, Scratch, value);
        return Scratch;
    }

    public override void Math(ICode c, string register, string op, Operand value)
    {
        if (op is "<<" or ">>")
        {
            int by = Shift(value, 32);
            foreach (int step in (ReadOnlySpan<int>)[16, 8, 2, 1])
                for (; by >= step; by -= step) c.Emit($"{(op == "<<" ? "SHLL" : "SHLR")}{(step == 1 ? "" : step)} {register}");
            return;
        }
        if (op is not ("+=" or "-=")) throw Operator(op);
        long n = op == "+=" ? value.Value : -value.Value;
        if (value.IsNumber && n is >= -128 and < 128) c.Emit($"ADD #{n},{register}");
        else c.Emit($"{(op == "+=" ? "ADD" : "SUB")} {InRegister(c, register, value)},{register}");
    }

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        bool when;
        if (value.IsNumber && value.Value == 0)
        {
            c.Emit(op is "==" or "!=" ? $"TST {register},{register}" : $"{(op is ">=" or "<" ? "CMP/PZ" : "CMP/PL")} {register}");
            when = op is "==" or ">=" or ">";
        }
        else
        {
            string with = InRegister(c, register, value);
            c.Emit($"CMP/{(op is "==" or "!=" ? "EQ" : op is ">=" or "<" ? "GE" : "GT")} {with},{register}");
            when = op is "==" or ">=" or ">";
        }
        if (c.Reaches(label, -252, 258)) { c.Emit($"{(when ? "BT" : "BF")} :{label}"); return; }
        string skip = c.Unique("skip");
        c.Emit($"{(when ? "BF" : "BT")} :{skip}");
        Jump(c, label);
        c.Label(skip);
    }

    private void Go(ICode c, string label, string near, string far)
    {
        if (c.Reaches(label, -4092, 4098)) c.Emit($"{near} :{label}");
        else
        {
            Number(c, Scratch, (int)c.Lookup(label), true);
            c.Emit($"{far} @{Scratch}");
        }
        c.Emit("NOP");
    }

    public override void Jump(ICode c, string label) => Go(c, label, "BRA", "JMP");
    public override void CallLabel(ICode c, string label) => Go(c, label, "BSR", "JSR");
    public override string Hook(string label, bool call) => (call ? "BSR :" : "BRA :") + label;

    protected override string ReturnRegister(Operand value) => "R0";

    public override IEnumerable<string> SavedRegisters(string word) =>
        Register(word) == "R15" ? throw new SourceError($"{word} cannot be saved") : base.SavedRegisters(word);

    private string Move(string register) => Register(register) != null ? "MOV.L" : "FMOV.S";

    public override void Enter(ICode c, Function function)
    {
        if (function.Bare) return;
        c.Emit("STS.L PR,@-R15");
        foreach (string r in function.Saved) c.Emit($"{Move(r)} {r},@-R15");
    }

    public override void Leave(ICode c, Function function)
    {
        if (!function.Bare)
        {
            foreach (string r in Enumerable.Reverse(function.Saved)) c.Emit($"{Move(r)} @R15+,{r}");
            c.Emit("LDS.L @R15+,PR");
        }
        c.Emit("RTS");
        c.Emit("NOP");
    }
}
