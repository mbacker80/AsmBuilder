namespace AsmBuilder.Packs;

public sealed class M68000Pack : LanguagePack
{
    public override string Name => "m68000";
    public override string[] Aliases => ["68k", "genesis", "megadrive"];
    public override string Description => "Sega Genesis / Mega Drive";
    public override bool BigEndian => true;
    public override int Alignment => 2;
    public override ushort ElfMachine => 4;

    public override byte[] Encode(string text)
    {
        if (text.StartsWith("dbra ", StringComparison.OrdinalIgnoreCase)) text = "DBF " + text[5..];
        var code = new byte[10];
        int size = Processors.M68000.Assemble(text, code);
        return size > 0 ? code[..size] : null;
    }

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        string text = Processors.M68000.Disassemble(data, offset);
        if (NoText(text)) return null;
        int Word(int at) => (short)(data[at] << 8 | data[at + 1]);
        int code = Word(offset) & 0xFFFF;
        Processors.M68000.Fetch((ushort)code, out var layout);
        var what = new Decoded { Length = layout.Width, Text = text, Plain = text };
        if (code >> 12 == 6)
        {
            what.Flow = (code & 0xF00) == 0x100 ? Flow.Call : Flow.Branch;
            what.Target = address + 2 + (uint)((code & 0xFF) != 0 ? (sbyte)code : Word(offset + 2));
            what.Ends = (code & 0xF00) == 0;
            what.Text = LastIsTarget(text);
        }
        else if ((code & 0xF0F8) == 0x50C8) (what.Flow, what.Target, what.Text) = (Flow.Branch, address + 2 + (uint)Word(offset + 2), LastIsTarget(text));
        else if (code >> 7 == 0x4E80 >> 7)
        {
            var by = (code & 0x40) != 0 ? Flow.Jump : Flow.Call;
            what.Ends = by == Flow.Jump;
            if ((code & 0x3E) == 0x38)
            {
                (what.Flow, what.Target) = (by, (code & 1) != 0 ? (uint)(Word(offset + 2) << 16 | Word(offset + 4) & 0xFFFF) : (uint)Word(offset + 2) & 0xFFFFFF);
                int open = text.IndexOf('(');
                what.Text = text[..(open + 1)] + AsmBuilder.Decoded.Label + text[text.IndexOf(')')..];
            }
        }
        else what.Ends = code is 0x4E75 or 0x4E73 or 0x4E77;
        // From the program counter, without an index.
        if (what.Flow == Flow.None && System.Text.RegularExpressions.Regex.Match(text, @"[+-]\$[0-9a-f]+(?=\(pc\))") is { Success: true } far)
        {
            int at = text.StartsWith("movem") || text[..far.Index].Contains('#') ? 4 : 2;
            what.Flow = code >> 7 == 0x4E80 >> 7 ? (code & 0x40) != 0 ? Flow.Jump : Flow.Call : text.StartsWith("lea") || text.StartsWith("pea") ? Flow.Address : Flow.Data;
            what.Target = address + (uint)at + (uint)Word(offset + at);
            what.Text = text[..far.Index] + AsmBuilder.Decoded.Label + text[(far.Index + far.Length)..];
        }
        return what;
    }

    public override string Number(Symbol s)
    {
        string name = s.Mnemonic, plain = name.Split('.')[0], after = s.After.Replace(" ", "").ToLowerInvariant();
        bool bytes = name.EndsWith(".b") || name.EndsWith(".s");
        if (plain.StartsWith("db") || plain.Length == 3 && plain[0] == 'b') return Signed(s.Distance(2, 1, bytes ? 8 : 16));
        // From its own word, which follows MOVEM's register list and an immediate.
        if (after.StartsWith("(pc")) return Signed(s.Distance(plain == "movem" || s.Before.Contains('#') ? 4 : 2, 1, 16));
        if (after.StartsWith('(') || plain is "moveq" or "link") return Signed(s.Within(-0x8000, 0x7FFF));
        // A short address is sign-extended to the 24 bits there are.
        if (after.StartsWith(").w")) return s.Value is >= 0xFF8000 and <= 0xFFFFFF ? "$" + (s.Value & 0xFFFF).ToString("X4") : "$" + s.Within(0, 0x7FFF).ToString("X4");
        long mask = !s.Hash || name.EndsWith(".l") ? 0xFFFFFFFF : bytes ? 0xFF : 0xFFFF;
        return "$" + (s.Within(-(mask >> 1) - 1, mask) & mask).ToString("X");
    }

    public override string Register(string name)
    {
        name = name.ToUpperInvariant();
        return name == "SP" ? "A7" : name.Length == 2 && name[0] is 'D' or 'A' && name[1] is >= '0' and <= '7' ? name : null;
    }

    private static bool IsAddress(string register) => register[0] == 'A';

    private static string Long(ICode c, Operand v) =>
        v.IsRegister ? v.Text : "#$" + (v.IsLabel ? c.Lookup(v.Text) : (uint)v.Value).ToString("X8");

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        if (!wide && value.IsNumber && !IsAddress(register) && value.Value is >= -128 and < 128) c.Emit($"MOVEQ #{value.Value},{register}");
        else c.Emit($"{(IsAddress(register) ? "MOVEA.L" : "MOVE.L")} {Long(c, value)},{register}");
    }

    public override void Math(ICode c, string register, string op, Operand value)
    {
        if (op is "<<" or ">>")
        {
            if (IsAddress(register)) throw new SourceError("Address registers cannot be shifted");
            for (int by = Shift(value, 32); by > 0; by -= 8) c.Emit($"{(op == "<<" ? "LSL.L" : "LSR.L")} #{System.Math.Min(by, 8)},{register}");
            return;
        }
        if (op is not ("+=" or "-=")) throw Operator(op);
        long n = value.Value;
        if (value.IsNumber && n is >= -8 and <= 8)
        {
            if (n != 0) c.Emit($"{(op == "+=" == n > 0 ? "ADDQ.L" : "SUBQ.L")} #{System.Math.Abs(n)},{register}");
            return;
        }
        string what = (op == "+=" ? "ADD" : "SUB") + (IsAddress(register) ? "A" : value.IsRegister ? "" : "I");
        c.Emit($"{what}.L {Long(c, value)},{register}");
    }

    private static string Condition(string op) => op switch { "==" => "BEQ.W", "!=" => "BNE.W", "<" => "BLT.W", ">=" => "BGE.W", ">" => "BGT.W", _ => "BLE.W" };

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        if (IsAddress(register)) c.Emit($"CMPA.L {Long(c, value)},{register}");
        else if (value.IsNumber && value.Value == 0) c.Emit("TST.L " + register);
        else c.Emit($"{(value.IsRegister ? "CMP.L" : "CMPI.L")} {Long(c, value)},{register}");
        if (c.Reaches(label, -0x7FFE, 0x8000)) { c.Emit($"{Condition(op)} :{label}"); return; }
        string skip = c.Unique("skip");
        c.Emit($"{Condition(Opposite(op))} :{skip}");
        c.Emit($"JMP (:{label}).L");
        c.Label(skip);
    }

    public override void Jump(ICode c, string label) => c.Emit(c.Reaches(label, -0x7FFE, 0x8000) ? $"BRA.W :{label}" : $"JMP (:{label}).L");
    public override void CallLabel(ICode c, string label) => c.Emit(c.Reaches(label, -0x7FFE, 0x8000) ? $"BSR.W :{label}" : $"JSR (:{label}).L");
    public override string Hook(string label, bool call) => $"{(call ? "JSR" : "JMP")} (:{label}).L";

    protected override string ReturnRegister(Operand value) => "D0";

    public override IEnumerable<string> SavedRegisters(string word) =>
        Register(word) == "A7" ? throw new SourceError($"{word} cannot be saved") : base.SavedRegisters(word);

    public override void Enter(ICode c, Function function)
    {
        if (!function.Bare) foreach (string r in function.Saved) c.Emit($"MOVE.L {r},-(A7)");
    }

    public override void Leave(ICode c, Function function)
    {
        if (!function.Bare) foreach (string r in Enumerable.Reverse(function.Saved)) c.Emit($"{(IsAddress(r) ? "MOVEA.L" : "MOVE.L")} (A7)+,{r}");
        c.Emit("RTS");
    }
}
