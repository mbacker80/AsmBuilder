namespace AsmBuilder.Packs;

public abstract class MipsPack : LanguagePack
{
    protected static readonly string[] Names =
    [
        "zero","at","v0","v1","a0","a1","a2","a3","t0","t1","t2","t3","t4","t5","t6","t7",
        "s0","s1","s2","s3","s4","s5","s6","s7","t8","t9","k0","k1","gp","sp","fp","ra"
    ];

    protected abstract uint Word(string text);

    protected virtual string MoveOp => "addu";
    protected virtual string Store => "sw";
    protected virtual string LoadOp => "lw";
    protected virtual int Slot => 4;
    protected virtual int Area => 16;
    protected virtual bool HasFloat => true;

    public override int Alignment => 4;
    public override bool BareWords => true;
    public override ushort ElfMachine => 8;

    public override byte[] Encode(string text)
    {
        // CD3 reads a bare syscall/break code as hex.
        string[] sp = text.Split(' ');
        if (sp[0].ToLowerInvariant() is "syscall" or "break")
        {
            if (sp.Length == 1) text = sp[0] + " 0";
            else if (!sp[1].StartsWith('$')) text = sp[0] + " $" + string.Join(' ', sp[1..]);
        }
        uint word = Word(text);
        return word == uint.MaxValue ? null : Bytes(word, 4, BigEndian);
    }

    public override string Number(Symbol s)
    {
        if (s.Mnemonic is "j" or "jal")
        {
            uint target = (uint)s.Value;
            if ((target & 0xF0000000) != (s.Address + 4 & 0xF0000000) && !s.Patch && s.Final) throw new SourceError($"{s.Mnemonic} cannot reach {target:X8} from {s.Address:X8}");
            return "$" + target.ToString("X8");
        }
        // From the delay slot, in words.
        if (s.Mnemonic[0] == 'b' && s.Mnemonic != "break") return (s.Distance(4, 4, 18) >> 2).ToString();
        return s.Value.ToString();
    }

    public override bool IsBranch(byte[] code)
    {
        uint w = BigEndian ? System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(code) : BitConverter.ToUInt32(code);
        uint op = w >> 26, fn = w & 63;
        return op is >= 1 and <= 7 or >= 20 and <= 23 || (op == 0 && (fn is 8 or 9)) || ((op is 16 or 17 or 18) && (w >> 21 & 31) == 8) || w == 0x42000018;
    }

    protected abstract string Print(uint word);

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        if (offset + 4 > data.Length) return null;
        uint w = BigEndian ? System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(offset)) : BitConverter.ToUInt32(data, offset);
        string text = w == 0 ? "nop" : Print(w);
        if (NoText(text)) return null;
        uint op = w >> 26, rs = w >> 21 & 31, rt = w >> 16 & 31;
        // Their number is written in hex, without a $ being needed.
        if (op == 0 && (w & 63) is (12 or 13)) text = ((w & 63) == 12 ? "syscall" : "break") + (w >> 6 == 0 ? "" : $" ${w >> 6:X}");
        var what = new Decoded { Length = 4, Text = text, Plain = text };
        if (op is 2 or 3)
        {
            (what.Flow, what.Target) = (op == 2 ? Flow.Jump : Flow.Call, address + 4 & 0xF0000000 | (w & 0x03FFFFFF) << 2);
            (what.Ends, what.Delay) = (op == 2, 1);
        }
        else if (op == 1 && (rt & 0x0C) == 0 || op is >= 4 and <= 7 or >= 20 and <= 23 || op is >= 16 and <= 18 && rs == 8)
        {
            (what.Flow, what.Target) = (op == 1 && rt >= 16 ? Flow.Call : Flow.Branch, address + 4 + (uint)((short)w << 2));
            (what.Ends, what.Delay) = (op is 4 or 20 && rs == rt, 1);
        }
        else if (op == 0 && (w & 63) == 8) (what.Ends, what.Delay) = (true, 1);
        else if (w == 0x42000018) what.Ends = true;
        if (what.Flow != Flow.None) what.Text = LastIsTarget(text);
        return what;
    }

    public override string Register(string s) => s == "0" ? "zero" : Array.IndexOf(Names, s.ToLowerInvariant()) >= 0 ? s : null;

    public override string FloatRegister(string s)
    {
        string plain = s.ToLowerInvariant().Replace("$", "");
        return HasFloat && plain.StartsWith('f') && int.TryParse(plain.AsSpan(1), out int n) && n is >= 0 and < 32 ? s : null;
    }

    public override char ArgumentType(string word) => word is "ee" or "iop" ? 'r' : word == "cop1" ? 'f' : base.ArgumentType(word);

    public override IEnumerable<string> SavedRegisters(string word) => word switch
    {
        "ee-all" or "all" => Enumerable.Range(1, 31).Where(k => k != 29).Select(k => Names[k]),
        "cop1-all" when HasFloat => Enumerable.Range(0, 32).Select(k => "f" + k),
        _ => base.SavedRegisters(word)
    };

    public override Operand Zero => Operand.Register("zero");

    protected string Move(string to, string from) => $"{MoveOp} {to} {from} zero";

    protected string[] Set(int v, string reg)
    {
        if (v == 0) return [Move(reg, "zero")];
        if (v >= -0x8000 && v <= 0x7FFF) return [$"addiu {reg} zero {v}"];
        if (v > 0 && v < 0x10000) return [$"ori {reg} zero {v}"];
        return [$"lui {reg} ${(uint)v >> 16:X4}", $"ori {reg} {reg} ${v & 0xFFFF:X4}"];
    }

    private static void Wide(ICode c, string reg, uint v)
    {
        c.Emit($"lui {reg} ${v >> 16:X4}");
        c.Emit($"ori {reg} {reg} ${v & 0xFFFF:X4}");
    }

    public override void Load(ICode c, string reg, Operand value, bool wide = false)
    {
        if (value.IsRegister) c.Emit(Move(reg, value.Text));
        else if (value.IsLabel) Wide(c, reg, c.Lookup(value.Text));
        else if (wide) Wide(c, reg, (uint)value.Value);
        else foreach (string s in Set((int)value.Value, reg)) c.Emit(s);
    }

    public override void LoadFloat(ICode c, string register, Operand value, bool convert)
    {
        Load(c, "at", value, true);
        c.Emit("mtc1 at " + register);
        if (convert) c.Emit($"cvt.s.w {register} {register}");
    }

    public override void MoveFloat(ICode c, string to, string from) => c.Emit($"mov.s {to} {from}");

    private string Statement(string r, string op, Operand v)
    {
        int Imm()
        {
            if (!v.IsNumber || v.Value is < -0x8000 or > 0x7FFF) throw new SourceError("Value does not fit in 16 bits; use setreg");
            return (int)v.Value;
        }
        string Amount() => v.IsRegister && v.Text != "zero" || v.IsLabel || v.Value is < 0 or > 31 ? throw new SourceError("Shift amount must be 0 to 31") : v.Value.ToString();
        return op switch
        {
            "=" => v.IsRegister ? Move(r, v.Text) : $"addiu {r} zero {Imm()}",
            "+=" => v.IsRegister ? $"addu {r} {r} {v.Text}" : $"addiu {r} {r} {Imm()}",
            "-=" => v.IsRegister ? $"subu {r} {r} {v.Text}" : $"addiu {r} {r} {-Imm()}",
            ">>" => $"srl {r} {r} {Amount()}",
            "<<" => $"sll {r} {r} {Amount()}",
            ">>>" => $"dsrl {r} {r} {Amount()}",
            "<<<" => $"dsll {r} {r} {Amount()}",
            ">>32" => $"dsrl32 {r} {r} {Amount()}",
            "<<32" => $"dsll32 {r} {r} {Amount()}",
            _ => throw new SourceError("Unknown operator '" + op + "'")
        };
    }

    public override void Assign(ICode c, string register, Operand value) => c.Emit(Statement(register, "=", value));
    public override void Math(ICode c, string register, string op, Operand value) => c.Emit(Statement(register, op, value));

    // Chained conditions would otherwise put one branch in another's delay slot.
    private static void GuardDelaySlot(ICode c)
    {
        if (c.Previous is { } last && last[0] == 'b') c.Emit("nop");
    }

    public override void Branch(ICode c, string a, string op, Operand value, string label)
    {
        string b = value.Text;
        if (!value.IsRegister)
        {
            if (value.IsNumber && value.Value == 0) c.Emit("addiu at zero 0");
            else Load(c, "at", value);
            b = "at";
        }
        else if (op is "==" or "!=") GuardDelaySlot(c);
        if (op is "==" or "!=")
        {
            c.Emit($"{(op == "==" ? "beq" : "bne")} {a} {b} :{label}");
            return;
        }
        c.Emit($"subu at {a} {b}");
        c.Emit($"{op switch { ">" => "bgtz", "<=" => "blez", ">=" => "bgez", _ => "bltz" }} at :{label}");
    }

    public override void Case(ICode c, string register, Operand value, string label)
    {
        string with = "at";
        if (value.IsRegister) { GuardDelaySlot(c); with = value.Text; }
        else if (value.IsNumber && value.Value is >= 0 and < 0x10000) c.Emit("ori at zero " + value.Value);
        else Load(c, "at", value);
        c.Emit($"beq {register} {with} :{label}");
    }

    public override void Settle(ICode c) => c.Emit("nop");

    public override void Jump(ICode c, string label)
    {
        c.Emit((c.Reaches(label, -0x1FFFC, 0x20003) ? "beq zero zero :" : "j :") + label);
        c.Emit("nop");
    }

    public override void JumpTo(ICode c, uint address, string label)
    {
        c.Emit($"j ${address:X8}");
        c.Emit("nop");
    }

    public override void Loop(ICode c, string top, string register, string op, Operand value)
    {
        c.Emit("beq zero zero :" + top);
        c.Emit(register == null ? "nop" : Statement(register, op, value));
    }

    public override string Hook(string label, bool call) => (call ? "jal :" : "j :") + label;

    public override void Call(ICode c, Function function, IReadOnlyList<Operand> arguments)
    {
        for (int i = 0; i < arguments.Count; i++)
        {
            Operand value = arguments[i];
            string reg = function.Arguments[i];
            if (function.IsFloat[i]) MoveFloat(c, reg, value.Text);
            else if (value.IsRegister) { if (!value.Text.Equals(reg, StringComparison.OrdinalIgnoreCase)) c.Emit(Move(reg, value.Text)); }
            else if (value.IsLabel) Load(c, reg, value);
            else
            {
                string[] set = Set((int)value.Value, reg);
                if (set.Length == 2) c.Emit(set[0]);
                bool last = i == arguments.Count - 1;
                if (last) c.Emit("jal :" + function.Name);
                c.Emit(set[^1]);
                if (last) return;
            }
        }
        c.Emit("jal :" + function.Name);
        c.Emit("nop");
    }

    private List<(string Register, int At)> Frame(Function function, out int size)
    {
        var saves = new List<(string, int)>();
        size = Area;
        // "all" has ra among them.
        IEnumerable<string> registers = function.Saved.Count >= 30 && function.Saved[0] == "at" ? function.Saved : function.Saved.Prepend("ra");
        foreach (string r in registers) { saves.Add((r, size)); size += Slot; }
        size = size + 7 & ~7;
        return saves;
    }

    public override void Enter(ICode c, Function function)
    {
        if (function.Bare) return;
        var saves = Frame(function, out int size);
        c.Emit($"addiu sp sp {-size}");
        foreach (var (r, at) in saves) c.Emit($"{(Register(r) != null ? Store : "swc1")} {r} ${at:X4} sp");
    }

    public override void Leave(ICode c, Function function)
    {
        if (function.Bare) { c.Emit("jr ra"); c.Emit("nop"); return; }
        var saves = Frame(function, out int size);
        foreach (var (r, at) in saves) c.Emit($"{(Register(r) != null ? LoadOp : "lwc1")} {r} ${at:X4} sp");
        c.Emit("jr ra");
        c.Emit($"addiu sp sp {size}");
    }

    public override void Return(ICode c, Operand? value, string exit)
    {
        string branch = "beq zero zero :" + exit;
        if (value is not { } v) { c.Emit(branch); c.Emit("nop"); return; }
        if (v.IsLabel) { Load(c, "v0", v); c.Emit(branch); c.Emit("nop"); return; }
        string[] set = v.IsRegister ? [Move("v0", v.Text)] : v.Value is >= 0 and < 0x10000 ? ["ori v0 zero " + v.Value] : Set((int)v.Value, "v0");
        if (set.Length == 2) c.Emit(set[0]);
        c.Emit(branch);
        c.Emit(set[^1]);
    }
}
