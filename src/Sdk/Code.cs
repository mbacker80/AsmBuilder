namespace AsmBuilder;

public sealed class SourceError(string message) : Exception(message);

public enum OperandKind { Register, Number, Label }

public readonly record struct Operand(OperandKind Kind, string Text, long Value)
{
    public bool IsRegister => Kind == OperandKind.Register;
    public bool IsNumber => Kind == OperandKind.Number;
    public bool IsLabel => Kind == OperandKind.Label;

    public static Operand Register(string name) => new(OperandKind.Register, name, 0);
    public static Operand Number(long value) => new(OperandKind.Number, value.ToString(), value);
}

public sealed class Function
{
    public string Name;
    public readonly List<string> Arguments = new();     // registers
    public readonly List<bool> IsFloat = new();         // of each argument
    public readonly List<string> Saved = new();         // registers behind the \
    public bool Bare;                                   // \-none: no frame at all
}

public interface ICode
{
    uint Address { get; }

    void Emit(string instruction);

    string Previous { get; }

    string Unique(string kind);
    void Label(string name);

    uint Lookup(string label);

    bool Reaches(string label, long least, long most);

    void Warn(string message);
}

public sealed class Symbol
{
    public string Mnemonic;         // lower case
    public long Value;              // the label's address, or what "define" gave it, as a signed 32 bit number
    public uint Address;            // of the instruction, in the same unit
    public bool Final;              // false while addresses may still move: anything of the right length will do
    public bool Patch;              // written by "hook" over other code
    public string Before, After;    // the operands left and right of it
    public Func<long, long, bool> Reaches;  // as ICode.Reaches

    public bool Hash => Before.TrimEnd().EndsWith('#');
    public bool Bracketed => Before.LastIndexOf('[') > Before.LastIndexOf(']') || Before.LastIndexOf('(') > Before.LastIndexOf(')');

    public long Distance(int origin, int step, int bits)
    {
        long distance = (int)((uint)Value - Address - (uint)origin), reach = 1L << bits - 1;
        if (!Final) return Math.Clamp(distance, -reach, reach - step) / step * step;
        if (distance % step != 0) throw new SourceError("The target is not aligned");
        return distance >= -reach && distance < reach ? distance : throw new SourceError("The target is out of range");
    }

    public long Within(long least, long most) =>
        !Final ? Math.Clamp(Value, least, most) : Value >= least && Value <= most ? Value : throw new SourceError($"{Value} is out of range ({least} to {most})");
}

public enum Flow
{
    None,
    Branch,     // conditional, or called a branch by the processor
    Jump,
    Call,
    Data,       // reads or writes there
    Address     // only makes the address
}

public sealed class Decoded
{
    public const string Label = "\u0001";

    public int Length;          // in bytes
    public string Text;         // null: there is an instruction, but no way to write it
    public string Plain;        // the same without a label, for when that does not assemble to these bytes
    public string Note;         // for the comment behind it
    public Flow Flow;
    public uint Target;         // in bytes, unless Flow is None
    public int Size;            // of what Flow.Data reads there
    public string Pack;         // of the code at Target, when it is another one
    public bool Ends;           // the next instruction is not reached from here...
    public int Delay;           // ...but for so many of them, which run before the jump does
}
