namespace AsmBuilder.Packs;

public class X86Pack : LanguagePack
{
    protected virtual bool Wide => true;

    public override string Name => "x86";
    public override string[] Aliases => ["x86-32", "ia32", "xbox"];
    public override string Description => "Intel IA-32 with x87, MMX and SSE: Xbox, 32 bit PCs";
    public override ushort ElfMachine => 3;

    public override bool Knows(string mnemonic) => X86Text.Knows(mnemonic);

    // Number() writes the target of a branch as @ and the distance from its first byte.
    public override byte[] Encode(string text)
    {
        int at = text.IndexOf('@');
        if (at < 0)
        {
            var line = X86Text.Written(text, Wide);
            if (IsJump(line.Mnemonic.ToLowerInvariant()) && line.Items is [{ Kind: X86Text.Kind.Number }]) throw new SourceError("Jumps and calls go to labels; \"define\" gives an address a name");
            return X86Text.Assemble(line, null, Wide);
        }
        return X86Text.Assemble(X86Text.Read(text[..at] + "0"), long.Parse(text.AsSpan(at + 1)), Wide);
    }

    // lgdt cs:[$ffc0], GdtPointer: the name of what is at the address.
    public override string Named(string text) =>
        System.Text.RegularExpressions.Regex.Replace(text, @"^([ls][gi]dt\s.*\],\s*)([a-z_][^\s,]*)$", "$1:$2", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    public override unsafe Decoded Decode(byte[] data, int offset, uint address)
    {
        // The disassembler may look at more bytes than the instruction has.
        byte* bytes = stackalloc byte[24];
        int available = System.Math.Min(15, data.Length - offset);
        data.AsSpan(offset, available).CopyTo(new Span<byte>(bytes, 24));
        Processors.x86ia32.ICacheEntry op = default;
        int length = Processors.x86ia32.Decode(bytes, available, Wide, Wide, ref op);
        if (length <= 0) return null;
        string text = Processors.x86ia32.Disassemble(op, address).ToLowerInvariant();
        if (NoText(text) || text.Contains("invalid")) return null;
        // Its size is only printed when that is 16 bits.
        if (!Wide && text.StartsWith("push ") && text[5] is '$' or '-') text = "push dword " + text[5..];
        // A segment first would be a label.
        var parts = System.Text.RegularExpressions.Regex.Match(text, "^([c-gs]s: )(rep[a-z]* )(.*)$");
        if (parts.Success) text = parts.Groups[2].Value + parts.Groups[1].Value + parts.Groups[3].Value;
        var what = new Decoded { Length = length, Text = text, Plain = text };
        string name = System.Text.RegularExpressions.Regex.Match(text, @"^(?:(?:lock|rep\w*|[c-gs]s:) )*(\w+)").Groups[1].Value;
        what.Ends = name is "ret" or "retf" or "iret" or "iretd" or "jmp" or "ud2";
        // An address size that the text does not show, and a jump that is cut to, or not cut to, 16 bits.
        bool shown = op.AddressSize == (Wide ? 32 : 16) || name is "jcxz" or "jecxz"
            || op.Memory != 0 && (System.Text.RegularExpressions.Regex.IsMatch(text, @"\[[a-z]") || op.AddressSize == 32 && (uint)op.Displacement > 0xFFFF);
        bool relative = IsJump(name) && op.HasModRM == 0 && !text.Contains(" far ");
        if (!shown || !Wide && relative && op.OperandSize == 32 || IsJump(name) && op.HasModRM == 0 && (op.Lock != 0 || op.Repeat != 0 || op.Segment != 0)) (what.Text, what.Plain, what.Note) = (null, null, text);
        if (relative)
        {
            what.Flow = name == "call" ? Flow.Call : name == "jmp" ? Flow.Jump : Flow.Branch;
            what.Target = Processors.x86ia32.BranchTarget(address, op);
            if (!Wide) what.Target = address & 0xFFFF0000 | what.Target & 0xFFFF;
            bool near = op.ImmediateSize == (Wide ? 4 : 2) && name != "call" && (int)(what.Target - address) is >= -126 and <= 129;
            if (what.Text != null) what.Text = LastIsTarget(text);
            if (near) what.Text = what.Text?.Replace(Decoded.Label, "near " + Decoded.Label);
        }
        else if (text.StartsWith("es: ") || text.Length > 4 && text[2..4] == ": ") (what.Text, what.Plain, what.Note) = (null, null, text);
        else if (what.Text != null && X86Text.Choice(text, data.AsSpan(offset, length), Wide) is > 1 and var choice)
            what.Text = System.Text.RegularExpressions.Regex.Replace(text, @"^((?:(?:lock|rep\w*|[c-gs]s:) )*)(\w+)", $"$1$2.{choice}");
        return what;
    }

    private static bool IsJump(string mnemonic) => mnemonic[0] == 'j' || mnemonic is "call" || mnemonic.StartsWith("loop");

    public override string Number(Symbol s)
    {
        string before = s.Before.ToLowerInvariant();
        if (s.Mnemonic is "lgdt" or "lidt" or "sgdt" or "sidt" && !s.Bracketed) return Table(s);
        if (!IsJump(s.Mnemonic) || s.Bracketed) return Wide || !Offset(s, before) ? Hex(s.Value) : "$" + Within64K(s).ToString("X");
        long distance = (int)((uint)s.Value - s.Address);
        if (before.Contains("far")) return "$" + (before.Contains("word") && !before.Contains("dword") ? Within64K(s) : (uint)s.Value).ToString("X");
        if (!Wide && distance is < -0x8000 or > 0x7FFF)
        {
            // The instruction pointer goes around at the end of the 64 KB.
            if (((s.Value ^ s.Address) & 0xFFFF0000) == 0) distance = (short)distance;
            else if (s.Final) throw new SourceError("The target is out of range: use jmp far or call far");
            else distance = 0;
        }
        if (s.Mnemonic is "jecxz" or "jcxz" || s.Mnemonic.StartsWith("loop") || before.Contains("short"))
        {
            int prefix = s.Mnemonic == (Wide ? "jcxz" : "jecxz") ? 1 : 0;
            long least = prefix - 126, most = prefix + 129;
            return "@" + (s.Final ? distance >= least && distance <= most ? distance : throw new SourceError("The target is out of range") : System.Math.Clamp(distance, least, most));
        }
        if (s.Mnemonic == "call" || before.Contains("near")) return "@" + distance;
        return s.Reaches(-126, 129) ? "@" + distance : "NEAR @" + distance;
    }

    // Whether a label in 16 bit code is an offset: in brackets without a 32 bit register, for a 16 bit register or memory, and pushed.
    private static bool Offset(Symbol s, string before)
    {
        if (s.Bracketed) return !R32.Any(r => (before[before.LastIndexOf('[')..] + s.After.Split(']')[0]).Contains(r, StringComparison.OrdinalIgnoreCase));
        string first = before.Split(',')[0].Trim();
        return s.Mnemonic == "push" ? !first.Contains("dword") : R16.Contains(first.ToUpperInvariant()) || first.StartsWith("word");
    }

    // The low half of an address in the 64 KB where the code is, or in the first.
    private static uint Within64K(Symbol s)
    {
        uint value = (uint)s.Value;
        if (s.Final && value > 0xFFFF && s.Value is < -0x8000 or > 0xFFFF && ((value ^ s.Address) & 0xFFFF0000) != 0) throw new SourceError($"{value:X8} is not in the same 64 KB as this code, and does not fit in 16 bits");
        return value & 0xFFFF;
    }

    // The name behind the operand has to be what is there. Encode takes it out.
    private string Table(Symbol s)
    {
        string written = s.Before.Trim().TrimEnd(',');
        if (s.Final && X86Text.ReadItem(written.ToUpperInvariant()) is { Kind: X86Text.Kind.Memory, Base: "", Index: "" } memory && ((memory.Value ^ s.Value) & (Wide ? 0xFFFFFFFF : 0xFFFF)) != 0)
            throw new SourceError($"{written} is not where that is: it is at {(uint)s.Value:X8}");
        return Hex(s.Value);
    }

    private static readonly string[] R32 = ["EAX", "ECX", "EDX", "EBX", "ESP", "EBP", "ESI", "EDI"], R16 = ["AX", "CX", "DX", "BX", "SP", "BP", "SI", "DI"], R8 = ["AL", "CL", "DL", "BL", "AH", "CH", "DH", "BH"];

    public override string Register(string name) => name.ToUpperInvariant() is var n && (R32.Contains(n) || R16.Contains(n) || R8.Contains(n)) ? n : null;
    public override int Bits(string register) => R32.Contains(register.ToUpperInvariant()) ? 32 : R16.Contains(register.ToUpperInvariant()) ? 16 : 8;

    private static string Whole(string r) => R32[Array.IndexOf(R32, r) is >= 0 and var n ? n : Array.IndexOf(R16, r) is >= 0 and var m ? m : Array.IndexOf(R8, r) & 3];

    public override bool Overlaps(string a, string b)
    {
        (a, b) = (a.ToUpperInvariant(), b.ToUpperInvariant());
        return a == b || Whole(a) == Whole(b) && !(Bits(a) == 8 && Bits(b) == 8);
    }

    private string Text(string register, Operand value)
    {
        if (value.IsLabel) return value.Text;
        if (value.IsNumber) return "$" + Fit(value.Value, Bits(register)).ToString("X");
        return Bits(value.Text) == Bits(register) ? value.Text : throw new SourceError($"{register} has {Bits(register)} bits and {value.Text} {Bits(value.Text)}");
    }

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        bool grows = value.IsRegister && Bits(value.Text) < Bits(register);
        c.Emit($"{(grows ? "MOVZX" : "MOV")} {register}, {(grows ? value.Text : Text(register, value))}");
    }

    public override void Math(ICode c, string register, string op, Operand value)
    {
        if (op is "<<" or ">>")
        {
            int by = Shift(value, Bits(register));
            if (by > 0) c.Emit($"{(op == "<<" ? "SHL" : "SHR")} {register}, {by}");
        }
        else if (op is "+=" or "-=") c.Emit($"{(op == "+=" ? "ADD" : "SUB")} {register}, {Text(register, value)}");
        else throw Operator(op);
    }

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        c.Emit($"CMP {register}, {Text(register, value)}");
        c.Emit($"{op switch { "==" => "JE", "!=" => "JNE", "<" => "JL", "<=" => "JLE", ">" => "JG", _ => "JGE" }} :{label}");
    }

    public override void Jump(ICode c, string label) => c.Emit("JMP :" + label);
    public override void CallLabel(ICode c, string label) => c.Emit("CALL :" + label);
    public override string Hook(string label, bool call) => (call ? "CALL :" : "JMP NEAR :") + label;

    protected override string ReturnRegister(Operand value) => value.IsRegister ? Bits(value.Text) switch { 8 => "AL", 16 => "AX", _ => "EAX" } : Wide ? "EAX" : "AX";

    public override IEnumerable<string> SavedRegisters(string word) =>
        Register(word) is { } r && Whole(r) != "ESP" ? [Whole(r)] : throw new SourceError($"'{word}' is not a register that can be saved");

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

public sealed class X86Pack16 : X86Pack
{
    protected override bool Wide => false;
    public override string Name => "x86-16";
    public override string[] Aliases => ["ia16"];
    public override string Description => "Intel x86 in 16 bit code: real mode, boot code, DOS";
    public override ushort ElfMachine => 0;
}
