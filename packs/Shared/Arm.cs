namespace AsmBuilder.Packs;

public abstract class ArmFamily : LanguagePack
{
    public override ushort ElfMachine => 40;
    public override uint ElfFlags => 0x05000000;

    public override string Register(string name)
    {
        name = name.ToLowerInvariant();
        int number = name switch { "sp" => 13, "lr" => 14, "pc" => 15, _ => name.StartsWith('r') && name.Length is 2 or 3 && int.TryParse(name.AsSpan(1), out int n) && name == "r" + n ? n : -1 };
        return number is < 0 or > 15 ? null : number switch { 13 => "sp", 14 => "lr", 15 => "pc", _ => "r" + number };
    }

    protected static int Index(string register) => register switch { "sp" => 13, "lr" => 14, "pc" => 15, _ => int.Parse(register.AsSpan(1)) };

    protected static readonly Dictionary<string, string> Conditions = new() { ["=="] = "eq", ["!="] = "ne", ["<"] = "lt", ["<="] = "le", [">"] = "gt", [">="] = "ge" };

    protected override string ReturnRegister(Operand value) => "r0";

    protected static string List(Function function, params string[] more) =>
        string.Join(", ", function.Saved.Concat(more).Distinct().OrderBy(Index));
}

public abstract class ArmPack : ArmFamily
{
    protected abstract uint Assemble(string text);
    protected virtual string Back => "bx lr";
    private const string Scratch = "r12";

    public override int Alignment => 4;

    public override byte[] Encode(string text)
    {
        if (text.Equals("nop", StringComparison.OrdinalIgnoreCase)) text = "mov r0, r0";
        if (text.StartsWith("msr", StringComparison.OrdinalIgnoreCase)) text = Fields(text);
        uint word = Assemble(text);
        return word == uint.MaxValue ? null : Bytes(word, 4);
    }

    private static string Fields(string text) => System.Text.RegularExpressions.Regex.Replace(text, @"\b([cs]psr)(?:_([fsxc]+|all))?(?=\s*,)", m =>
    {
        string letters = m.Groups[2].Value.ToLowerInvariant();
        if (letters is "" or "all") letters = "fc";
        return $"{m.Groups[1].Value}_{letters.Distinct().Sum(l => 1 << "cxsf".IndexOf(l)):X}";
    }, System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    protected abstract string Print(uint word);

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        if (offset + 4 > data.Length) return null;
        uint w = BitConverter.ToUInt32(data, offset);
        string text = Print(w)?.ToLowerInvariant();
        if (NoText(text)) return null;
        // MSR has no shift and names a part, and PLD has no condition: what looks like one is something else.
        if (text.StartsWith("msr") && ((w & 0x02000FF0) is > 0 and < 0x1000 || (w & 0xF0000) == 0) || text.StartsWith("pld") && (w >> 28 != 15 || (w & 0x02000010) == 0x02000010)) return null;
        text = System.Text.RegularExpressions.Regex.Replace(text, "psr_([0-9a-f])(?=,)", m => "psr_" + string.Concat("fsxc".Where(c => (Convert.ToInt32(m.Groups[1].Value, 16) >> "cxsf".IndexOf(c) & 1) != 0)));
        var what = new Decoded { Length = 4, Text = w == 0xE1A00000 ? "nop" : text, Plain = text };
        uint rn = w >> 16 & 15, rd = w >> 12 & 15;
        bool always = w >> 28 == 14, load = (w & 1 << 20) != 0;
        if ((w & 0x0E000000) == 0x0A000000)
        {
            what.Target = address + 8 + (uint)((int)(w << 8) >> 6);
            bool link = (w & 1 << 24) != 0;
            if (w >> 28 == 15) (what.Target, what.Pack, link) = (what.Target + (w >> 23 & 2), Name + "-thumb", true);
            (what.Flow, what.Ends) = (link ? Flow.Call : Flow.Branch, always && !link);
            what.Text = LastIsTarget(text);
            return what;
        }
        // From pc, before the transfer and without writing pc back.
        bool word = (w & 0x0E000000) == 0x04000000, half = (w & 0x0E400090) == 0x00400090 && (w & 0x60) != 0;
        if ((word || half) && rn == 15 && (w & 0x01200000) == 0x01000000 && w >> 28 != 15 && text.Contains("[pc"))
        {
            int distance = (int)(word ? w & 0xFFF : w >> 4 & 0xF0 | w & 15);
            what.Target = address + 8 + (uint)((w & 1 << 23) != 0 ? distance : -distance);
            bool twice = half && !load && (w & 0x40) != 0;
            what.Flow = Flow.Data;
            what.Size = !load && !(twice && (w & 0x20) == 0) ? 0 : word ? (w & 1 << 22) != 0 ? 1 : 4 : twice ? 8 : (w & 0x20) != 0 ? 2 : 1;
            what.Text = text[..text.IndexOf('[')] + Decoded.Label;
        }
        what.Ends = always && ((w & 0x0FFFFFF0) == 0x012FFF10
            || (w & 0x0E100000) == 0x08100000 && (w & 0x8000) != 0
            || word && load && rd == 15
            || (w & 0x0C000000) == 0 && (w >> 23 & 3) != 2 && rd == 15 && !((w & 0x02000000) == 0 && (w & 0x90) == 0x90)
            || (w & 0x0C000000) == 0 && (w >> 23 & 3) == 3 && rd == 15);
        return what;
    }

    public override string Number(Symbol s)
    {
        string m = s.Mnemonic;
        if (m[0] == 'b' && !m.StartsWith("bic") && !m.StartsWith("bkpt")) return "#" + s.Distance(8, m.StartsWith("blx") ? 2 : 4, 26);
        // ldr r0, :label from pc.
        if ((m.StartsWith("ldr") || m.StartsWith("str")) && !s.Bracketed && !s.Hash)
        {
            bool half = m.EndsWith('h') || m.EndsWith("sb") || m.EndsWith('d');
            long distance = s.Distance(8, 1, half ? 9 : 13);
            return $"[pc, {(distance < 0 ? "-" : "")}#${System.Math.Abs(distance):X}]";
        }
        return (s.Hash ? "" : "#") + Hex((int)s.Value);
    }

    private static bool Immediate(uint v)
    {
        for (int turn = 0; turn < 32; turn += 2) if (uint.RotateLeft(v, turn) < 0x100) return true;
        return false;
    }

    private static void Number(ICode c, string register, uint v, bool wide)
    {
        if (!wide && Immediate(v)) { c.Emit($"mov {register}, #${v:X}"); return; }
        if (!wide && Immediate(~v)) { c.Emit($"mvn {register}, #${~v:X}"); return; }
        bool first = true;
        for (int at = 0; at < 32; at += 8)
        {
            uint part = v & 0xFFu << at;
            if (part == 0 && !wide) continue;
            c.Emit(first ? $"mov {register}, #${part:X}" : $"orr {register}, {register}, #${part:X}");
            first = false;
        }
    }

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        if (value.IsRegister) c.Emit($"mov {register}, {value.Text}");
        else if (value.IsLabel) Number(c, register, c.Lookup(value.Text), true);
        else Number(c, register, (uint)value.Value, wide);
    }

    private static string Operand(ICode c, string register, Operand value, LanguagePack pack)
    {
        if (value.IsRegister) return value.Text;
        if (value.IsNumber && Immediate((uint)value.Value)) return $"#${(uint)value.Value:X}";
        NotScratch(register, Scratch);
        pack.Load(c, Scratch, value);
        return Scratch;
    }

    public override void Math(ICode c, string register, string op, Operand value)
    {
        switch (op)
        {
            case "+=": case "-=":
                bool add = op == "+=";
                if (value.IsNumber && !Immediate((uint)value.Value) && Immediate((uint)-value.Value)) (add, value) = (!add, AsmBuilder.Operand.Number(-value.Value));
                c.Emit($"{(add ? "add" : "sub")} {register}, {register}, {Operand(c, register, value, this)}");
                break;
            case "<<": case ">>":
                int by = Shift(value, 32);
                if (by > 0) c.Emit($"mov {register}, {register}, {(op == "<<" ? "lsl" : "lsr")} #{by}");
                break;
            default: throw Operator(op);
        }
    }

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        if (value.IsNumber && !Immediate((uint)value.Value) && Immediate((uint)-value.Value)) c.Emit($"cmn {register}, #${(uint)-value.Value:X}");
        else c.Emit($"cmp {register}, {Operand(c, register, value, this)}");
        c.Emit($"b{Conditions[op]} :{label}");
    }

    public override void Jump(ICode c, string label) => c.Emit("b :" + label);
    public override void CallLabel(ICode c, string label) => c.Emit("bl :" + label);
    public override string Hook(string label, bool call) => (call ? "bl :" : "b :") + label;

    public override IEnumerable<string> SavedRegisters(string word) =>
        Register(word) is "sp" or "pc" ? throw new SourceError($"{word} cannot be saved") : base.SavedRegisters(word);

    public override void Enter(ICode c, Function function)
    {
        if (!function.Bare) c.Emit($"stmdb sp!, {{{List(function, "lr")}}}");
    }

    public override void Leave(ICode c, Function function)
    {
        if (!function.Bare) c.Emit($"ldmia sp!, {{{List(function, "lr")}}}");
        c.Emit(Back);
    }
}

public abstract class ThumbPack : ArmFamily
{
    protected abstract ushort Assemble(string text);
    protected virtual bool PopReturns => false;

    public override int Alignment => 2;

    private static bool Low(string register) => register[0] == 'r' && Index(register) < 8;
    private static string Spare(params string[] used) => Enumerable.Range(0, 8).Select(n => "r" + n).First(r => !used.Contains(r));

    public override byte[] Encode(string text)
    {
        string[] part = text.Split(' ', 2, StringSplitOptions.TrimEntries);
        string mnemonic = part[0].ToUpperInvariant();
        if (part.Length == 1 && mnemonic == "NOP") return [0xC0, 0x46];       // mov r8, r8
        // To an address these are two instructions: the high half of the distance, and the low.
        if (part.Length == 2 && mnemonic is "BL" or "BLX" && part[1].StartsWith('#') && int.TryParse(part[1].AsSpan(1), out int distance))
        {
            if (distance is < -0x400000 or > 0x3FFFFE || (distance & 1) != 0) return null;
            ushort high = Assemble($"BL.HI #{distance >> 12 & 0x7FF}"), low = Assemble($"{mnemonic}.LO #{distance >> 1 & 0x7FF}");
            return low == ushort.MaxValue ? null : Bytes((uint)low << 16 | high, 4);
        }
        // The assembler tells LDRB from LDR by a capital B.
        ushort word = Assemble(mnemonic + (part.Length == 2 ? " " + part[1] : ""));
        if (word == ushort.MaxValue) word = Assemble(text);
        return word == ushort.MaxValue ? null : Bytes(word, 2);
    }

    protected abstract string Print(ushort word);

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        if (offset + 2 > data.Length) return null;
        ushort w = BitConverter.ToUInt16(data, offset);
        if (w >> 11 == 0x1E && offset + 4 <= data.Length)
        {
            // Two halves of a call.
            ushort low = BitConverter.ToUInt16(data, offset + 2);
            uint target = address + 4 + (uint)((w << 21) >> 9) + (uint)((low & 0x7FF) << 1);
            if (low >> 11 == 0x1F) return new Decoded { Length = 4, Text = "bl " + Decoded.Label, Flow = Flow.Call, Target = target };
            if (low >> 11 == 0x1D && (low & 1) == 0 && !NoText(Print(low)))
                return new Decoded { Length = 4, Text = "blx " + Decoded.Label, Flow = Flow.Call, Target = target & ~3u, Pack = Name.Replace("-thumb", "") };
        }
        string text = Print(w)?.ToLowerInvariant();
        if (NoText(text)) return null;
        var what = new Decoded { Length = 2, Text = w == 0x46C0 ? "nop" : text, Plain = text };
        if (w >> 12 == 13 && (w >> 8 & 15) < 14) (what.Flow, what.Target) = (Flow.Branch, address + 4 + (uint)((sbyte)w << 1));
        else if (w >> 11 == 0x1C) (what.Flow, what.Target, what.Ends) = (Flow.Branch, address + 4 + (uint)((w << 21) >> 20), true);
        else if (w >> 11 == 9) (what.Flow, what.Target, what.Size) = (Flow.Data, (address + 4 & ~3u) + (uint)(w & 255) * 4, 4);
        else what.Ends = (w & 0xFF87) == 0x4700 || (w & 0xFF00) == 0xBD00 || (w & 0xFF87) is 0x4687 or 0x4487;
        if (what.Flow == Flow.Branch) what.Text = LastIsTarget(text);
        if (what.Flow == Flow.Data) what.Text = text[..text.IndexOf('[')] + Decoded.Label;
        return what;
    }

    public override string Number(Symbol s)
    {
        string m = s.Mnemonic;
        if (m == "bl") return "#" + s.Distance(4, 2, 23);
        if (m == "blx") return "#" + (s.Final ? (int)((uint)s.Value - (s.Address + 4 & ~3u)) + "" : "0");
        if (m[0] == 'b' && m is not ("bic" or "bkpt")) return "#" + s.Distance(4, 2, m.Length == 1 ? 12 : 9);
        if (m == "ldr" && !s.Bracketed && !s.Hash)
        {
            long distance = (int)((uint)s.Value - (s.Address + 4 & ~3u));
            if (!s.Final) distance = 0;
            if (distance is < 0 or > 1020 || (distance & 3) != 0) throw new SourceError("ldr reaches words up to 1020 bytes ahead");
            return $"[pc, #${distance:X}]";
        }
        return (s.Hash ? "" : "#") + "$" + ((uint)s.Value).ToString("X");
    }

    private static void Number(ICode c, string r, uint v, bool wide)
    {
        if (!Low(r)) throw new SourceError($"Thumb code loads values into r0 to r7 only, not {r}");
        if (!wide)
        {
            if (v < 0x100) { c.Emit($"mov {r}, #{v}"); return; }
            if ((uint)-(int)v < 0x100) { c.Emit($"mov {r}, #{-(int)v}"); c.Emit($"neg {r}, {r}"); return; }
            int zeros = System.Numerics.BitOperations.TrailingZeroCount(v);
            if (v >> zeros < 0x100) { c.Emit($"mov {r}, #{v >> zeros}"); c.Emit($"lsl {r}, {r}, #{zeros}"); return; }
        }
        int at = wide ? 24 : System.Numerics.BitOperations.Log2(v) / 8 * 8;
        c.Emit($"mov {r}, #{v >> at & 0xFF}");
        for (int shift = 8; (at -= 8) >= 0; shift += 8)
        {
            if (!wide && (v >> at & 0xFF) == 0 && at > 0) continue;
            c.Emit($"lsl {r}, {r}, #{shift}");
            shift = 0;
            if (wide || (v >> at & 0xFF) != 0) c.Emit($"add {r}, #{v >> at & 0xFF}");
        }
    }

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        // An address has a value of its own in every pass: always the long way.
        if (value.IsRegister) c.Emit($"mov {register}, {value.Text}");
        else if (value.IsLabel) Number(c, register, c.Lookup(value.Text), true);
        else Number(c, register, (uint)value.Value, wide);
    }

    public override void Math(ICode c, string register, string op, Operand value)
    {
        if (op is "<<" or ">>")
        {
            int by = Shift(value, 32);
            if (!Low(register)) throw new SourceError($"Thumb code shifts r0 to r7 only, not {register}");
            if (by > 0) c.Emit($"{(op == "<<" ? "lsl" : "lsr")} {register}, {register}, #{by}");
            return;
        }
        if (op is not ("+=" or "-=")) throw Operator(op);
        if (value.IsRegister)
        {
            if (Low(register) && Low(value.Text)) c.Emit($"{(op == "+=" ? "add" : "sub")} {register}, {register}, {value.Text}");
            else if (op == "+=") c.Emit($"add {register}, {value.Text}");
            else throw new SourceError("Thumb code subtracts r0 to r7 only");
            return;
        }
        long by32 = value.IsLabel ? c.Lookup(value.Text) : value.Value;
        int n = (int)(op == "+=" ? by32 : -by32);
        if (register == "sp")
        {
            if (value.IsLabel || n is < -508 or > 508 || (n & 3) != 0) throw new SourceError("sp changes by up to 508 bytes, in steps of 4");
            c.Emit($"{(n < 0 ? "sub" : "add")} sp, #{System.Math.Abs(n)}");
        }
        else if (value.IsNumber && Low(register) && n is > -0x100 and < 0x100) c.Emit($"{(n < 0 ? "sub" : "add")} {register}, #{System.Math.Abs(n)}");
        else
        {
            string spare = Spare(register);
            c.Emit($"push {{{spare}}}");
            Number(c, spare, (uint)n, value.IsLabel);
            c.Emit($"add {register}, {spare}");
            c.Emit($"pop {{{spare}}}");
        }
    }

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        if (value.IsRegister) c.Emit($"cmp {register}, {value.Text}");
        else if (value.IsNumber && Low(register) && value.Value is >= 0 and < 0x100) c.Emit($"cmp {register}, #{value.Value}");
        else
        {
            if (register == "sp") throw new SourceError("Thumb code compares sp with registers only");
            string spare = Spare(register);
            c.Emit($"push {{{spare}}}");
            Load(c, spare, value);
            c.Emit($"cmp {register}, {spare}");
            c.Emit($"pop {{{spare}}}");
        }
        if (c.Reaches(label, -252, 258)) { c.Emit($"b{Conditions[op]} :{label}"); return; }
        string skip = c.Unique("skip");
        c.Emit($"b{Conditions[Opposite(op)]} :{skip}");
        Jump(c, label);
        c.Label(skip);
    }

    public override void Jump(ICode c, string label)
    {
        if (c.Reaches(label, -2044, 2050)) { c.Emit("b :" + label); return; }
        c.Emit("push {r0, r1}");
        Number(c, "r0", c.Lookup(label) | 1, true);
        c.Emit("str r0, [sp, #4]");
        c.Emit("pop {r0, pc}");
    }

    public override void CallLabel(ICode c, string label) => c.Emit("bl :" + label);
    public override string Hook(string label, bool call) => (call ? "bl :" : "b :") + label;

    public override IEnumerable<string> SavedRegisters(string word) =>
        Register(word) is { } r && (r == "lr" || Low(r)) ? [r] : throw new SourceError($"Thumb functions save r0 to r7, not {word}");

    public override void Enter(ICode c, Function function)
    {
        if (!function.Bare) c.Emit($"push {{{List(function, "lr")}}}");
    }

    public override void Leave(ICode c, Function function)
    {
        if (function.Bare) { c.Emit("bx lr"); return; }
        string back = new[] { "r3", "r2", "r1" }.FirstOrDefault(r => !function.Saved.Contains(r));
        function.Saved.Remove("lr");
        // Without a free register for bx the caller has to be Thumb code.
        if (PopReturns || back == null) { c.Emit($"pop {{{List(function, "pc")}}}"); return; }
        if (function.Saved.Count > 0) c.Emit($"pop {{{List(function)}}}");
        c.Emit($"pop {{{back}}}");
        c.Emit("bx " + back);
    }
}
