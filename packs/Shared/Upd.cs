using System.Globalization;

namespace AsmBuilder.Packs;

public abstract class UpdPack : RamFramePack
{
    protected abstract uint Assemble(string text);
    protected abstract int Words { get; }
    protected abstract string[] Sources { get; }
    protected abstract string[] Destinations { get; }
    protected abstract int BranchCode(string mnemonic);
    protected abstract int DpBits { get; }
    protected abstract int RpBits { get; }

    public override int Alignment => 3;
    public override int WordBytes => 3;
    public override int Unit => 3;

    private static readonly string[] Fields = ["P", "A", "DPL", "DPH", "RP", "SRC", "DST", "RT"];

    public override byte[] Encode(string text)
    {
        uint word = Assemble(text);
        if (word == uint.MaxValue) word = Complete(text) is { } full ? Assemble(full) : word;
        return word != uint.MaxValue ? Bytes(word, 3) : null;
    }

    // The assembler wants every field, as a number. Here those that are 0 may be left out, registers have names, and a jump
    // needs no BRC.
    private string Complete(string text)
    {
        int space = text.IndexOf(' ');
        string name = space < 0 ? text : text[..space];
        string[] parts = space < 0 ? [] : text[space..].Split(',', StringSplitOptions.TrimEntries);
        if (BranchCode(name) is >= 0 and var code) return parts.Length == 1 ? $"{name} {parts[0]}, BRC={code}" : null;
        bool ld = name.Equals("ld", StringComparison.OrdinalIgnoreCase);
        if (ld && parts.Length != 2) return null;
        var values = new string[Fields.Length];
        Array.Fill(values, "0");
        foreach (string part in ld ? parts[1..] : parts)
        {
            int equals = part.IndexOf('=');
            string field = equals < 0 ? ld ? "DST" : "" : part[..equals].Trim().ToUpperInvariant(), value = part[(equals + 1)..].Trim();
            int at = Array.IndexOf(Fields, field);
            if (at < 0) return null;
            int register = field switch
            {
                "SRC" => Array.IndexOf(Sources, value.ToUpperInvariant()),
                "DST" => Array.IndexOf(Destinations, value.ToUpperInvariant()),
                "A" => Array.IndexOf(["A", "B"], value.ToUpperInvariant()),
                "P" => Array.IndexOf(["MEM", "SRC", "M", "N"], value.ToUpperInvariant()),
                _ => -1
            };
            values[at] = register >= 0 ? register.ToString(CultureInfo.InvariantCulture) : value;
        }
        return ld ? $"{name} {parts[0]}, DST={values[6]}" : $"{name} {string.Join(",", Fields.Select((f, i) => $"{f}={values[i]}"))}";
    }

    public override string Number(Symbol s) => "$" + s.Within(0, s.Mnemonic == "ld" ? 0xFFFF : Words - 1).ToString("X");

    protected abstract string Print(uint word);
    protected abstract uint Target(uint word);

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        if (offset + 3 > data.Length) return null;
        uint w = (uint)(data[offset] | data[offset + 1] << 8 | data[offset + 2] << 16);
        string text = Print(w)?.ToLowerInvariant();
        if (NoText(text)) return null;
        var what = new Decoded { Length = 3, Text = text, Plain = text };
        string name = text.Split(' ')[0];
        int destination = (int)(w & 15);
        if (w >> 22 == 3) what.Text = $"ld #${w >> 6 & 0xFFFF:X4}, {Destinations[destination].ToLowerInvariant()}";
        else if (w >> 22 == 2)
        {
            (what.Flow, what.Target) = (name == "call" ? Flow.Call : name.StartsWith("jmp") ? Flow.Jump : Flow.Branch, Target(w) * 3);
            what.Ends = what.Flow == Flow.Jump;
            what.Text = $"{name} {Decoded.Label}";
            if (BranchCode(name) != (w >> 13 & 511)) what.Text += $", brc=${w >> 13 & 511:X3}";
        }
        else
        {
            var fields = new List<string>();
            void Field(string field, uint value, string[] names = null)
            {
                if (value != 0) fields.Add($"{field}={(names == null ? value.ToString(CultureInfo.InvariantCulture) : names[value].ToLowerInvariant())}");
            }
            Field("p", w >> 20 & 3, ["MEM", "SRC", "M", "N"]);
            Field("a", w >> 15 & 1, ["A", "B"]);
            Field("src", w >> 4 & 15, Sources);
            Field("dst", w & 15, Destinations);
            Field("dpl", w >> 13 & 3);
            Field("dph", w >> 9 & 15);
            Field("rp", w >> 8 & 1);
            Field("rt", w >> 22);
            what.Text = fields.Count == 0 ? name : $"{name} {string.Join(", ", fields)}";
            what.Ends = w >> 22 == 1;
        }
        return what;
    }

    public override string Register(string name) => name.ToUpperInvariant() is "A" or "B" or "TR" or "K" or "L" or "DP" or "RP" ? name.ToUpperInvariant() : null;
    public override int Bits(string register) => register == "DP" ? DpBits : register == "RP" ? RpBits : 16;
    protected override string ReturnRegister(Operand value) => "A";

    private const string Scratch = "TRB";
    private static bool Calculates(string register) => register is "A" or "B";

    private static void Move(ICode c, string to, string from) => c.Emit($"NOP SRC={from},DST={to}");
    private static void With(ICode c, string op, string accumulator, string source) => c.Emit($"{op} P=SRC,A={accumulator},SRC={source}");
    private static void Set(ICode c, string register, Operand value, int bits) =>
        c.Emit($"LD {(value.IsLabel ? value.Text : "$" + Fit(value.Value, bits).ToString("X"))}, DST={register}");

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        if (!value.IsRegister) Set(c, register, value, Bits(register));
        else if (register != value.Text) Move(c, register, value.Text);
    }

    public override void Math(ICode c, string register, string op, Operand value)
    {
        if (op is not ("+=" or "-=" or "<<" or ">>")) throw Operator(op);
        int by = op is "<<" or ">>" ? Shift(value, 16) : 0;
        if (value.IsNumber && value.Value == 0) return;
        string a = Calculates(register) ? register : "A", spare = a == register ? Scratch : register;
        if (a != register)
        {
            Move(c, Scratch, "A");
            Move(c, "A", register);
        }
        if (by > 0) ShiftBy(c, a, spare, op, by);
        else if (value.IsRegister) With(c, op == "+=" ? "ADD" : "SUB", a, a != register && value.Text == "A" ? Scratch : value.Text);
        else if (value.IsNumber && value.Value is 1 or -1) c.Emit($"{(op == "+=" == value.Value > 0 ? "INC" : "DEC")} A={a}");
        else
        {
            if (value.IsNumber) Fit(value.Value, Bits(register));
            Set(c, spare, value.IsNumber ? Operand.Number((ushort)value.Value & (1 << Bits(spare == Scratch ? "A" : spare)) - 1) : value, 16);
            With(c, op == "+=" ? "ADD" : "SUB", a, spare);
        }
        if (a != register)
        {
            Move(c, register, "A");
            Move(c, "A", Scratch);
        }
    }

    // The long shifts to the left fill with ones, and the one to the right with the sign.
    private void ShiftBy(ICode c, string a, string spare, string op, int by)
    {
        int mask = op == "<<" ? 0xFFFF << by & 0xFFFF : 0xFFFF >> by;
        if (op == ">>") for (int n = by; n > 0; n--) c.Emit($"SAR1 A={a}");
        else if (by <= 4) { for (int n = by; n > 0; n--) With(c, "ADD", a, a); return; }
        else
        {
            for (; by >= 4; by -= 4) c.Emit($"SLL4 A={a}");
            for (; by >= 2; by -= 2) c.Emit($"SLL2 A={a}");
            if (by > 0) With(c, "ADD", a, a);
        }
        int bits = spare == Scratch ? 16 : Bits(spare);
        Set(c, spare, Operand.Number(mask & (1 << bits) - 1), 16);
        With(c, "AND", a, spare);
    }

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        string flags = "A";
        bool zero = value.IsNumber && value.Value == 0 && Calculates(register);
        if (zero) With(c, "OR", flags = register, register);
        else
        {
            // Moves leave the flags alone, so A has its value back before the jump.
            Move(c, Scratch, "A");
            string left = register, right = value.Text;
            if (!value.IsRegister)
            {
                Set(c, "A", value, 16);
                (left, right, op) = ("A", register == "A" ? Scratch : register, Swapped(op));
            }
            else if (right == "A") right = Scratch;
            if (left != "A") Move(c, "A", left);
            With(c, "SUB", "A", right);
            Move(c, "A", Scratch);
        }
        string sign = $"S{flags}0 :", over = $"OV{flags}0 :";
        if (op == "==") { c.Emit($"JZ{flags} :{label}"); return; }
        if (op == "!=") { c.Emit($"JNZ{flags} :{label}"); return; }
        string skip = c.Unique("skip");
        bool less = op is "<" or "<=";
        if (op == "<=") c.Emit($"JZ{flags} :{label}");
        if (op == ">") c.Emit($"JZ{flags} :{skip}");
        if (!zero)
        {
            // After an overflow the sign says the opposite.
            string plain = c.Unique("skip");
            c.Emit($"JN{over}{plain}");
            c.Emit($"{(less ? "JN" : "J")}{sign}{label}");
            c.Emit("JMP :" + skip);
            c.Label(plain);
        }
        c.Emit($"{(less ? "J" : "JN")}{sign}{label}");
        c.Label(skip);
    }

    public override void Jump(ICode c, string label) => c.Emit("JMP :" + label);
    public override void CallLabel(ICode c, string label) => c.Emit("CALL :" + label);
    public override string Hook(string label, bool call) => (call ? "CALL :" : "JMP :") + label;

    public override void Enter(ICode c, Function function)
    {
        if (function.Bare || function.Saved.Count == 0) return;
        int at = Frame(c, function);
        Move(c, Scratch, "DP");
        foreach (string r in function.Saved)
        {
            Set(c, "DP", Operand.Number(at++), 16);
            Move(c, "MEM", r == "DP" ? Scratch : r);
        }
        Move(c, "DP", Scratch);
    }

    public override void Leave(ICode c, Function function)
    {
        if (function.Bare || function.Saved.Count == 0) { c.Emit("NOP RT=1"); return; }
        int at = Frame(c, function), pointer = -1;
        Move(c, Scratch, "DP");
        foreach (string r in function.Saved)
        {
            if (r == "DP") { pointer = at++; continue; }
            Set(c, "DP", Operand.Number(at++), 16);
            Move(c, r, "MEM");
        }
        if (pointer >= 0)
        {
            Set(c, "DP", Operand.Number(pointer), 16);
            Move(c, Scratch, "MEM");
        }
        c.Emit($"NOP SRC={Scratch},DST=DP,RT=1");
    }
}
