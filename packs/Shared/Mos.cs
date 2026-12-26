namespace AsmBuilder.Packs;

public abstract class MosFamily : LanguagePack
{
    public override int WordBytes => 2;

    public override string Register(string name) => name.ToUpperInvariant() is "A" or "X" or "Y" ? name.ToUpperInvariant() : null;
    public override int Bits(string register) => 8;
    protected override string ReturnRegister(Operand value) => "A";

    protected static Decoded Decoded(string text, int length, byte[] data, int offset, uint address, Flow flow = Flow.None, bool ends = false, bool relative = false)
    {
        var what = new Decoded { Length = length, Text = text, Plain = text, Flow = flow, Ends = ends };
        if (flow == Flow.None) return what;
        what.Text = LastIsTarget(text);
        // In the bank that the instruction is in, unless it says another one.
        uint bank = address & 0xFFFF0000;
        if (relative) what.Target = bank | address + (uint)length + (uint)(length == 3 && data[offset] is 0x82 or 0x62 ? BitConverter.ToInt16(data, offset + 1) : (sbyte)data[offset + length - 1]) & 0xFFFF;
        else what.Target = BitConverter.ToUInt16(data, offset + 1) | (length == 4 ? (uint)data[offset + 3] << 16 : bank);
        return what;
    }

    protected virtual string Set(string r, string value) => $"LD{r} {value}";
    protected virtual string Compare(string r, string value) => $"{(r == "A" ? "CMP" : "CP" + r)} {value}";
    protected virtual string Store(string r, string at) => $"ST{r} {at}";
    protected virtual string Copy(string to, string from) => to != "A" && from != "A" ? null : $"T{from}{to}";
    protected virtual string Step(string r, bool up) => r == "A" ? null : (up ? "IN" : "DE") + r;
    protected virtual string Add(string value) => "ADC " + value;
    protected virtual string Subtract(string value) => "SBC " + value;
    protected virtual string ClearCarry => "CLC";
    protected virtual string SetCarry => "SEC";
    protected virtual string Goto => "JMP";
    protected virtual string CallText => "JSR";
    protected virtual string Return1 => "RTS";
    protected virtual string Near(ICode c, string label) => null;

    protected string Imm(string r, Operand value) => "#" + (value.IsLabel ? value.Text : Fit(value.Value, Bits(r)) is var n && Bits(r) == 8 ? $"${n:X2}" : $"${n:X4}");

    protected string Scratch(ICode c, int which = 0)
    {
        try { c.Lookup("zp.scratch"); }
        catch (Exception) { throw new SourceError($"The {Name} needs memory for this: name {Bits("A") / 4} unused bytes of the zero page, like \"define zp.scratch $FE\""); }
        return ":zp.scratch" + (which == 0 ? "" : "+" + Bits("A") / 8);
    }

    protected virtual void SameWidth(string a, string b) { }

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        if (!value.IsRegister) { c.Emit(Set(register, Imm(register, value))); return; }
        if (register == value.Text) return;
        SameWidth(register, value.Text);
        if (Copy(register, value.Text) is { } copy) c.Emit(copy);
        else
        {
            c.Emit(Store(value.Text, Scratch(c)));
            c.Emit(Set(register, Scratch(c)));
        }
    }

    public override void Math(ICode c, string register, string op, Operand value)
    {
        if (op is not ("+=" or "-=" or "<<" or ">>")) throw Operator(op);
        int by = op is "<<" or ">>" ? Shift(value, Bits(register)) : 0;
        if (by == 0 && op is "<<" or ">>") return;
        if (value.IsNumber && op is "+=" or "-=")
        {
            long n = op == "+=" ? value.Value : -value.Value;
            if (n == 0) return;
            if (Step(register, true) != null && System.Math.Abs(n) <= (register == "A" ? 1 : 4))
            {
                for (long k = System.Math.Abs(n); k > 0; k--) c.Emit(Step(register, n > 0));
                return;
            }
        }
        // Only A can calculate.
        string with = null;
        if (value.IsRegister)
        {
            SameWidth(register, value.Text);
            with = Scratch(c, value.Text == "A" || register == "A" ? 0 : 1);
            c.Emit(Store(value.Text, with));
        }
        if (register != "A")
        {
            SameWidth(register, "A");
            if (with != Scratch(c)) c.Emit(Store("A", Scratch(c)));
            c.Emit(Copy("A", register));
        }
        if (by > 0) for (; by > 0; by--) c.Emit(op == "<<" ? "ASL A" : "LSR A");
        else
        {
            c.Emit(op == "+=" ? ClearCarry : SetCarry);
            c.Emit(op == "+=" ? Add(with ?? Imm("A", value)) : Subtract(with ?? Imm("A", value)));
        }
        if (register != "A")
        {
            c.Emit(Copy(register, "A"));
            c.Emit(Set("A", Scratch(c)));
        }
    }

    private static string Condition(string op) => op switch { "==" => "BEQ", "!=" => "BNE", "<" => "BCC", _ => "BCS" };

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        if (value.IsNumber && op is ">" or "<=")
        {
            // Above n is at least n + 1.
            uint n = Fit(value.Value, Bits(register));
            if (n == (1u << Bits(register)) - 1)
            {
                if (op == "<=") Jump(c, label);
                return;
            }
            (op, value) = (op == ">" ? ">=" : "<", Operand.Number(n + 1));
        }
        if (value.IsRegister)
        {
            SameWidth(register, value.Text);
            string other = value.Text;
            if (op is ">" or "<=") (register, other, op) = (other, register, Swapped(op));
            c.Emit(Store(other, Scratch(c)));
            c.Emit(Compare(register, Scratch(c)));
        }
        else if (op is ">" or "<=") throw new SourceError("Compare with < or >= of a label");
        else c.Emit(Compare(register, Imm(register, value)));

        if (c.Reaches(label, -126, 129)) { c.Emit($"{Condition(op)} :{label}"); return; }
        string skip = c.Unique("skip");
        c.Emit($"{Condition(Opposite(op))} :{skip}");
        Jump(c, label);
        c.Label(skip);
    }

    public override void Jump(ICode c, string label) => c.Emit((Near(c, label) ?? Goto) + " :" + label);
    public override void CallLabel(ICode c, string label) => c.Emit($"{CallText} :{label}");
    public override string Hook(string label, bool call) => $"{(call ? CallText : Goto)} :{label}";

    protected abstract void Push(ICode c, IReadOnlyList<string> registers, bool pop, Function function);

    public override void Enter(ICode c, Function function)
    {
        if (!function.Bare) Push(c, function.Saved, false, function);
    }

    public override void Leave(ICode c, Function function)
    {
        if (!function.Bare) Push(c, Enumerable.Reverse(function.Saved).ToList(), true, function);
        c.Emit(Return1);
    }

    protected static byte[] Packed(uint code, bool zero, Func<uint, int> width) =>
        code == 0 && !zero ? null : width(code) is > 0 and var size ? Bytes(code, size) : null;

    protected static string Digits(long value) => "$" + value.ToString(value > 0xFFFF ? "X6" : value > 0xFF ? "X4" : "X2");
    protected static bool IndexedByY(Symbol s) => s.After.Replace(" ", "").StartsWith(",y", StringComparison.OrdinalIgnoreCase);
}
