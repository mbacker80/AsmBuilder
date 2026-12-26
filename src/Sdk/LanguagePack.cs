using System.Text;

namespace AsmBuilder;

public abstract class LanguagePack
{
    public abstract string Name { get; }
    public virtual string[] Aliases => [];
    public abstract string Description { get; }

    public virtual bool BigEndian => false;
    public virtual int Alignment => 1;
    public virtual int WordBytes => 4;
    public virtual int Unit => 1;
    public virtual ushort ElfMachine => 0;
    public virtual uint ElfFlags => 0;

    public virtual void Reset() { }

    public virtual string State { get => ""; set { } }

    public abstract byte[] Encode(string instruction);

    public virtual string Prepare(string instruction) => instruction;

    public virtual string Named(string instruction) => instruction;

    public virtual bool Knows(string mnemonic) => true;

    public virtual bool BareWords => false;

    public virtual string Number(Symbol symbol) => "$" + ((uint)symbol.Value).ToString("X");

    public virtual bool IsBranch(byte[] code) => false;

    public virtual Decoded Decode(byte[] data, int offset, uint address) => null;

    protected static bool NoText(string text) => text == null || new[] { "illegal", "unknown", "uknown", "truncated", "unsupported", "invalid", "unimplemented" }
        .Any(word => text.StartsWith(word, StringComparison.OrdinalIgnoreCase)) || text.Contains('?');

    protected static string LastIsTarget(string text) => text[..(text.LastIndexOfAny([' ', ',']) + 1)] + Decoded.Label;

    public virtual string Register(string name) => null;
    public virtual string FloatRegister(string name) => null;
    public virtual int Bits(string register) => 32;
    public virtual bool Overlaps(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);

    public virtual char ArgumentType(string word) =>
        word == "reg" || word == Name || Aliases.Contains(word) ? 'r' : word == "fpr" ? 'f' : '\0';

    public virtual IEnumerable<string> SavedRegisters(string word) =>
        [Register(word) ?? FloatRegister(word) ?? throw new SourceError($"'{word}' is not a register that can be saved")];

    protected SourceError Missing(string what) => new($"The {Name} pack has no {what}");

    public virtual void Load(ICode c, string register, Operand value, bool wide = false) => throw Missing("code for register values");

    public virtual void Assign(ICode c, string register, Operand value) => Load(c, register, value);

    public virtual void LoadFloat(ICode c, string register, Operand value, bool convert) => throw Missing("floating point registers");

    public virtual void Math(ICode c, string register, string op, Operand value) => throw Missing("code for operators");

    public virtual void Branch(ICode c, string register, string op, Operand value, string label) => throw Missing("code for conditions");

    public virtual void Settle(ICode c) { }

    public virtual Operand Zero => Operand.Number(0);

    public virtual void Jump(ICode c, string label) => throw Missing("code for jumps");

    public virtual void JumpTo(ICode c, uint address, string label) => Jump(c, label);

    public virtual void Loop(ICode c, string top, string register, string op, Operand value)
    {
        if (register != null) Step(c, register, op, value);
        Jump(c, top);
    }

    protected void Step(ICode c, string register, string op, Operand value)
    {
        if (op == "=") Assign(c, register, value);
        else Math(c, register, op, value);
    }

    public virtual void Case(ICode c, string register, Operand value, string label) => Branch(c, register, "==", value, label);

    public virtual void Call(ICode c, Function function, IReadOnlyList<Operand> arguments)
    {
        for (int i = 0; i < arguments.Count; i++)
        {
            string register = function.Arguments[i];
            if (function.IsFloat[i]) MoveFloat(c, register, arguments[i].Text);
            else if (!arguments[i].IsRegister || !arguments[i].Text.Equals(register, StringComparison.OrdinalIgnoreCase)) Load(c, register, arguments[i]);
        }
        CallLabel(c, function.Name);
    }

    public virtual void MoveFloat(ICode c, string to, string from) => throw Missing("floating point registers");
    public virtual void CallLabel(ICode c, string label) => throw Missing("code for calls");

    public virtual void Enter(ICode c, Function function) => throw Missing("code for functions");
    public virtual void Leave(ICode c, Function function) => throw Missing("code for functions");

    protected virtual string ReturnRegister(Operand value) => throw Missing("code for functions");

    public virtual void Return(ICode c, Operand? value, string exit)
    {
        if (value is { } v)
        {
            string register = ReturnRegister(v);
            if (!v.IsRegister || !v.Text.Equals(register, StringComparison.OrdinalIgnoreCase)) Load(c, register, v);
        }
        Jump(c, exit);
    }

    public virtual string Hook(string label, bool call) => throw Missing("code for hooks");

    public static byte[] Bytes(ulong value, int size, bool bigEndian = false)
    {
        var bytes = new byte[size];
        for (int i = 0; i < size; i++) bytes[i] = (byte)(value >> (bigEndian ? size - 1 - i : i) * 8);
        return bytes;
    }

    public static string Opposite(string op) => op switch { "==" => "!=", "!=" => "==", "<" => ">=", ">=" => "<", ">" => "<=", _ => ">" };
    public static string Swapped(string op) => op switch { "<" => ">", ">" => "<", "<=" => ">=", ">=" => "<=", _ => op };

    public static uint Fit(long value, int bits) => value >= -(1L << bits - 1) && value < 1L << bits
        ? (uint)(value & (1L << bits) - 1) : throw new SourceError($"{value} does not fit in {bits} bits");

    protected static int Shift(Operand value, int bits) => value.IsNumber && value.Value >= 0 && value.Value < bits
        ? (int)value.Value : throw new SourceError($"Shift amount must be 0 to {bits - 1}");

    protected static SourceError Operator(string op) => new($"Unknown operator '{op}'");

    protected static void NotScratch(string register, string scratch)
    {
        if (register.Equals(scratch, StringComparison.OrdinalIgnoreCase)) throw new SourceError($"{scratch} is needed for the other value here; use another register");
    }

    protected static uint FloatBits(ICode c, Operand value, bool convert)
    {
        int number = value.IsLabel ? (int)c.Lookup(value.Text) : (int)value.Value;
        return convert ? BitConverter.SingleToUInt32Bits(number) : (uint)number;
    }

    public static string Signed(long value) => (value < 0 ? "-$" : "+$") + System.Math.Abs(value).ToString("X2");
    public static string Hex(long value) => (value < 0 ? "-$" : "$") + System.Math.Abs(value).ToString("X");
}
