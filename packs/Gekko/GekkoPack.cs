namespace AsmBuilder.Packs;

public sealed class GekkoPack : LanguagePack
{
    public override string Name => "gekko";
    public override string[] Aliases => ["ppc", "gamecube", "wii"];
    public override string Description => "Nintendo GameCube and Wii, PowerPC 750 with paired singles";
    public override bool BigEndian => true;
    public override int Alignment => 4;
    public override ushort ElfMachine => 20;

    // BO and BI of the branches people write.
    private static readonly Dictionary<string, string> Conditions = new() { ["beq"] = "12,2", ["bne"] = "4,2", ["blt"] = "12,0", ["bge"] = "4,0", ["bgt"] = "12,1", ["ble"] = "4,1", ["bdnz"] = "16,0", ["bdz"] = "18,0" };
    private static readonly string[] Short = ["nop", "blr", "bctr", "bctrl", "li", "lis", "mr", "cmpwi", "cmpw", "cmplwi", "cmplw", "mflr", "mtlr", "mfctr", "mtctr", "slwi", "srwi", "sub"];

    public override bool Knows(string mnemonic) => Short.Contains(mnemonic.ToLowerInvariant()) || Conditions.ContainsKey(mnemonic.ToLowerInvariant())
        || Processors.Gekko.Instructions.Any(i => i.Instruction.Split(' ')[0].TrimEnd('.').Equals(mnemonic.TrimEnd('.'), StringComparison.OrdinalIgnoreCase));

    private static string Long(string text)
    {
        string[] part = text.Split(' ', 2, StringSplitOptions.TrimEntries);
        string name = part[0].ToLowerInvariant(), rest = part.Length == 2 ? part[1] : "";
        if (Conditions.TryGetValue(name, out string condition)) return $"BC {condition},{rest}";
        string[] a = rest.Split(',', StringSplitOptions.TrimEntries);
        int By() => int.Parse(a[2]) is >= 0 and < 32 and var n ? n : throw new FormatException();
        return name switch
        {
            "nop" => "ORI r0,r0,0",
            "blr" => "BCLR 20,0",
            "bctr" => "BCCTR 20,0",
            "bctrl" => "BCCTRL 20,0",
            "li" => $"ADDI {a[0]},r0,{a[1]}",
            "lis" => $"ADDIS {a[0]},r0,{a[1]}",
            "mr" => $"OR {a[0]},{a[1]},{a[1]}",
            "cmpwi" or "cmplwi" or "cmpw" or "cmplw" when a.Length == 2 => $"{(name.StartsWith("cmpl") ? "CMPL" : "CMP")}{(name.EndsWith('i') ? "I" : "")} 0,{rest}",
            "mflr" => $"MFSPR {rest},8",
            "mtlr" => $"MTSPR 8,{rest}",
            "mfctr" => $"MFSPR {rest},9",
            "mtctr" => $"MTSPR 9,{rest}",
            "slwi" => $"RLWINM {a[0]},{a[1]},{By()},0,{31 - By()}",
            "srwi" => $"RLWINM {a[0]},{a[1]},{32 - By() & 31},{By()},31",
            "sub" => $"SUBF {a[0]},{a[2]},{a[1]}",
            _ => text
        };
    }

    public override byte[] Encode(string text) => Processors.Gekko.Assemble(Long(text)) is var word && word != uint.MaxValue ? Bytes(word, 4, true) : null;

    public override Decoded Decode(byte[] data, int offset, uint address)
    {
        if (offset + 4 > data.Length) return null;
        uint w = System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(data.AsSpan(offset));
        string text = Processors.Gekko.Disassemble(w).ToLowerInvariant();
        if (NoText(text)) return null;
        var what = new Decoded { Length = 4, Plain = text };
        uint op = w >> 26, bo = w >> 21 & 31, bi = w >> 16 & 31;
        string ends = ((w & 1) != 0 ? "l" : "") + ((w & 2) != 0 ? "a" : "");
        if (op is 16 or 18)
        {
            int distance = op == 18 ? (int)(w << 6) >> 6 & ~3 : (short)w & ~3;
            what.Target = (uint)distance + ((w & 2) != 0 ? 0 : address);
            what.Flow = (w & 1) != 0 ? Flow.Call : Flow.Branch;
            what.Ends = (w & 1) == 0 && (op == 18 || (bo & 0x14) == 0x14);
            string condition = Conditions.FirstOrDefault(c => c.Value == $"{bo},{bi}").Key;
            what.Text = (op == 18 ? $"b{ends} " : ends == "" && condition != null ? condition + " " : $"bc{ends} {bo}, {bi}, ") + Decoded.Label;
            return what;
        }
        what.Ends = op == 19 && (w & 0x7FF) is 0x20 or 0x420 && (bo & 0x14) == 0x14 || w == 0x4C000064;
        // The common name, where these are the fields that it stands for.
        what.Text = text;
        foreach (string name in Common(w))
            if (Encode(name) is { } bytes && bytes.AsSpan().SequenceEqual(data.AsSpan(offset, 4))) { what.Text = name; break; }
        return what;
    }

    private static IEnumerable<string> Common(uint w)
    {
        uint d = w >> 21 & 31, a = w >> 16 & 31, b = w >> 11 & 31, sh = b, from = w >> 6 & 31, to = w >> 1 & 31;
        string number = "#$" + (w & 0xFFFF).ToString("X4");
        return (w >> 26) switch
        {
            24 => ["nop"],
            19 => ["blr", "bctr", "bctrl"],
            14 when a == 0 => [$"li r{d}, {number}"],
            15 when a == 0 => [$"lis r{d}, {number}"],
            10 => [$"cmplwi r{a}, {number}"],
            11 => [$"cmpwi r{a}, {number}"],
            21 => from == 0 ? [$"slwi r{a}, r{d}, {sh}"] : to == 31 ? [$"srwi r{a}, r{d}, {from}"] : [],
            31 => [$"mr r{a}, r{d}", $"mflr r{d}", $"mtlr r{d}", $"mfctr r{d}", $"mtctr r{d}", $"cmpw r{a}, r{b}", $"cmplw r{a}, r{b}"],
            _ => []
        };
    }

    public override string Number(Symbol s)
    {
        string m = s.Mnemonic;
        if (m[0] == 'b')
        {
            if (m.EndsWith('a')) return "$" + ((uint)s.Value).ToString("X8");
            return "#" + Hex(s.Distance(0, 4, m is "b" or "bl" ? 26 : 16));
        }
        return "$" + ((ushort)s.Within(-0x8000, 0xFFFF)).ToString("X4");
    }

    private static string Numbered(string name, char kind) =>
        name.StartsWith(kind) && int.TryParse(name.AsSpan(1), out int n) && n is >= 0 and < 32 && name == kind.ToString() + n ? name : null;

    public override string Register(string name) => name.ToLowerInvariant() is var n && n == "sp" ? "r1" : Numbered(n, 'r');
    public override string FloatRegister(string name) => Numbered(name.ToLowerInvariant(), 'f');

    private static void Number(ICode c, string r, uint v, bool wide)
    {
        if (!wide && (int)v is >= -0x8000 and < 0x8000) { c.Emit($"ADDI {r},r0,{(int)v}"); return; }
        c.Emit($"ADDIS {r},r0,${v >> 16:X4}");
        if (wide || (v & 0xFFFF) != 0) c.Emit($"ORI {r},{r},${v & 0xFFFF:X4}");
    }

    public override void Load(ICode c, string register, Operand value, bool wide = false)
    {
        if (value.IsRegister) c.Emit($"OR {register},{value.Text},{value.Text}");
        else if (value.IsLabel) Number(c, register, c.Lookup(value.Text), true);
        else Number(c, register, (uint)value.Value, wide);
    }

    private string InRegister(ICode c, string register, Operand value)
    {
        if (value.IsRegister) return value.Text;
        NotScratch(register, "r0");
        Load(c, "r0", value);
        return "r0";
    }

    public override void LoadFloat(ICode c, string register, Operand value, bool convert)
    {
        Number(c, "r0", FloatBits(c, value, convert), true);
        c.Emit("STWU r0,-$8(r1)");
        c.Emit($"LFS {register},$0(r1)");
        c.Emit("ADDI r1,r1,8");
    }

    public override void MoveFloat(ICode c, string to, string from) => c.Emit($"FMR {to},{from}");

    public override void Math(ICode c, string register, string op, Operand value)
    {
        if (op is "<<" or ">>")
        {
            int by = Shift(value, 32);
            if (by > 0) c.Emit(op == "<<" ? $"RLWINM {register},{register},{by},0,{31 - by}" : $"RLWINM {register},{register},{32 - by},{by},31");
            return;
        }
        if (op is not ("+=" or "-=")) throw Operator(op);
        long n = op == "+=" ? value.Value : -value.Value;
        // ADDI takes r0 for the number 0.
        if (value.IsNumber && n is >= -0x8000 and < 0x8000) c.Emit($"{(register == "r0" ? "ADDIC" : "ADDI")} {register},{register},{n}");
        else if (op == "+=") c.Emit($"ADD {register},{register},{InRegister(c, register, value)}");
        else c.Emit($"SUBF {register},{InRegister(c, register, value)},{register}");
    }

    private static string Condition(string op) => Conditions[op switch { "==" => "beq", "!=" => "bne", "<" => "blt", ">=" => "bge", ">" => "bgt", _ => "ble" }];

    public override void Branch(ICode c, string register, string op, Operand value, string label)
    {
        if (value.IsNumber && value.Value is >= -0x8000 and < 0x8000) c.Emit($"CMPI 0,{register},{value.Value}");
        else c.Emit($"CMP 0,{register},{InRegister(c, register, value)}");
        if (c.Reaches(label, -0x8000, 0x7FFC)) { c.Emit($"BC {Condition(op)},:{label}"); return; }
        string skip = c.Unique("skip");
        c.Emit($"BC {Condition(Opposite(op))},:{skip}");
        c.Emit("B :" + label);
        c.Label(skip);
    }

    public override void Jump(ICode c, string label) => c.Emit("B :" + label);
    public override void CallLabel(ICode c, string label) => c.Emit("BL :" + label);
    public override string Hook(string label, bool call) => (call ? "BL :" : "B :") + label;

    protected override string ReturnRegister(Operand value) => "r3";

    public override IEnumerable<string> SavedRegisters(string word) =>
        Register(word) is "r0" or "r1" ? throw new SourceError($"{word} cannot be saved: it is used for the saving") : base.SavedRegisters(word);

    // The caller's stack pointer, the link register of the functions called, and the registers.
    private static List<(string Register, int At)> Frame(Function function, out int size)
    {
        var saves = new List<(string, int)>();
        size = 8;
        foreach (string r in function.Saved)
        {
            if (r[0] == 'f') size = size + 7 & ~7;
            saves.Add((r, size));
            size += r[0] == 'f' ? 8 : 4;
        }
        size = size + 15 & ~15;
        return saves;
    }

    public override void Enter(ICode c, Function function)
    {
        if (function.Bare) return;
        var saves = Frame(function, out int size);
        c.Emit($"STWU r1,-${size:X}(r1)");
        c.Emit("MFSPR r0,8");
        c.Emit($"STW r0,${size + 4:X}(r1)");
        foreach (var (r, at) in saves) c.Emit($"{(r[0] == 'f' ? "STFD" : "STW")} {r},${at:X}(r1)");
    }

    public override void Leave(ICode c, Function function)
    {
        if (!function.Bare)
        {
            var saves = Frame(function, out int size);
            foreach (var (r, at) in saves) c.Emit($"{(r[0] == 'f' ? "LFD" : "LWZ")} {r},${at:X}(r1)");
            c.Emit($"LWZ r0,${size + 4:X}(r1)");
            c.Emit("MTSPR 8,r0");
            c.Emit($"ADDI r1,r1,{size}");
        }
        c.Emit("BCLR 20,0");
    }
}
