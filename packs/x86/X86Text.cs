using System.Globalization;
using Processors;

namespace AsmBuilder.Packs;

internal static unsafe class X86Text
{
    internal enum Kind { Register, Number, Memory, Far }

    internal sealed record Item(Kind Kind, string Name = "", long Value = 0, int Size = 0, string Segment = "", string Base = "", string Index = "", int Scale = 1, uint Selector = 0);

    internal sealed record Line(string Prefix, string Segment, string Mnemonic, Item[] Items, bool Short, bool Near, int Choice = 1, int Only = 0);     // Only: the operand size that was written, where it is not printed

    private readonly record struct Form(int Index, int Encoding);

    private static readonly string[] R32 = ["EAX", "ECX", "EDX", "EBX", "ESP", "EBP", "ESI", "EDI"], R16 = ["AX", "CX", "DX", "BX", "SP", "BP", "SI", "DI"], R8 = ["AL", "CL", "DL", "BL", "AH", "CH", "DH", "BH"];
    private static readonly string[] Segments = ["ES", "CS", "SS", "DS", "FS", "GS"];
    private static readonly byte[] SegmentPrefixes = [0x26, 0x2E, 0x36, 0x3E, 0x64, 0x65];
    private static readonly Dictionary<string, int> Sizes = new() { ["BYTE"] = 1, ["WORD"] = 2, ["DWORD"] = 4, ["QWORD"] = 8, ["TBYTE"] = 10, ["XMMWORD"] = 16 };

    // Other names of the same instruction, the disassembler's behind them.
    private static readonly Dictionary<string, string> Conditions = new()
    {
        ["Z"] = "E", ["NZ"] = "NE", ["C"] = "B", ["NC"] = "AE", ["NB"] = "AE", ["NAE"] = "B", ["NA"] = "BE", ["NBE"] = "A",
        ["PE"] = "P", ["PO"] = "NP", ["NGE"] = "L", ["NL"] = "GE", ["NG"] = "LE", ["NLE"] = "G"
    };

    private static readonly Dictionary<string, List<Form>> Forms = Collect();

    internal static bool Knows(string mnemonic) => Forms.ContainsKey(Usual(mnemonic.ToUpperInvariant())) || mnemonic.ToUpperInvariant() is "LOCK" or "REP" or "REPE" or "REPZ" or "REPNE" or "REPNZ";

    private static string Usual(string name)
    {
        foreach (string family in (string[])["J", "SET", "CMOV"])
            if (name.StartsWith(family) && Conditions.TryGetValue(name[family.Length..], out string condition)) return family + condition;
        return name switch { "SAL" => "SHL", "RETN" => "RET", "LOOPZ" => "LOOPE", "LOOPNZ" => "LOOPNE", "XLAT" => "XLATB", "FWAIT" => "WAIT", _ => name };
    }

    private static long Number(string text)
    {
        bool negative = text.StartsWith('-');
        text = text.TrimStart('-', '+').Trim();
        long value = text.StartsWith('$') ? long.Parse(text.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture) : long.Parse(text, NumberStyles.None, CultureInfo.InvariantCulture);
        return value > uint.MaxValue ? throw new FormatException() : negative ? -value : value;
    }

    internal static Line Read(string text)
    {
        text = text.Trim().ToUpperInvariant();
        string prefix = "", segment = "";
        while (true)
        {
            int space = text.IndexOf(' ');
            string word = space < 0 ? text : text[..space];
            if (word is "LOCK" or "REP" or "REPE" or "REPZ" or "REPNE" or "REPNZ") prefix += word switch { "REPZ" => "REPE", "REPNZ" => "REPNE", _ => word } + " ";
            else if (word.EndsWith(':') && Segments.Contains(word[..^1])) segment = word[..^1];
            else break;
            text = space < 0 ? "" : text[(space + 1)..].TrimStart();
        }
        int end = text.IndexOf(' ');
        // MOV.2: the second of the encodings that mean the same.
        string first = end < 0 ? text : text[..end];
        int choice = 1;
        if (first.IndexOf('.') is > 0 and var dot) (first, choice) = (first[..dot], int.Parse(first.AsSpan(dot + 1), NumberStyles.None, CultureInfo.InvariantCulture));
        string mnemonic = Usual(first), rest = end < 0 ? "" : text[(end + 1)..].Trim();
        bool isShort = false, near = false;
        if (rest.StartsWith("SHORT ")) (isShort, rest) = (true, rest[6..].Trim());
        else if (rest.StartsWith("NEAR ")) (near, rest) = (true, rest[5..].Trim());
        return new Line(prefix, segment, mnemonic, rest == "" ? [] : rest.Split(',').Select(ReadItem).ToArray(), isShort, near, choice);
    }

    internal static Line Written(string text, bool wide)
    {
        Line line = Read(text);
        // A pushed number is printed with its size when that is 16 bits.
        if (line.Mnemonic == "PUSH" && line.Items is [{ Kind: Kind.Number } number])
            return line with { Items = [number with { Size = number.Size == 0 ? wide ? 0 : 2 : number.Size == 4 ? 0 : number.Size }] };
        bool far = line.Items is [{ Kind: Kind.Far } or { Kind: Kind.Memory, Name: "FAR" }], table = line.Mnemonic is "LGDT" or "LIDT" or "SGDT" or "SIDT";
        // lgdt [address], name: the pack has compared them.
        if (table && line.Items is [{ Kind: Kind.Memory }, { Kind: Kind.Number }]) line = line with { Items = [line.Items[0]] };
        if ((far || table) && line.Items is [{ Size: 2 or 4 } sized]) line = line with { Items = [sized with { Size = 0 }], Only = sized.Size * 8 };
        return line;
    }

    internal static Item ReadItem(string text)
    {
        text = text.Trim();
        int size = 0;
        bool far = false;
        while (text.IndexOf(' ') is > 0 and var space)
        {
            string word = text[..space];
            if (Sizes.TryGetValue(word, out int bytes)) size = bytes;
            else if (word == "FAR") far = true;
            else if (word != "PTR") break;
            text = text[(space + 1)..].Trim();
        }
        text = text.Replace(" ", "");
        int open = text.IndexOf('[');
        if (open < 0)
        {
            if (text == "ST") text = "ST(0)";
            if (far && text.Split(':') is [var selector, var offset]) return new Item(Kind.Far, Value: Number(offset), Size: size, Selector: (uint)Number(selector));
            return char.IsAsciiDigit(text[0]) || text[0] is '$' or '-' or '+' ? new Item(Kind.Number, Value: Number(text), Size: size) : new Item(Kind.Register, text);
        }
        if (!text.EndsWith(']')) throw new FormatException();
        string segment = open > 0 ? text[..open].TrimEnd(':') : "", inside = text[(open + 1)..^1];
        if (inside.IndexOf(':') is > 0 and var colon) (segment, inside) = (inside[..colon], inside[(colon + 1)..]);
        if (segment != "" && !Segments.Contains(segment)) throw new FormatException();

        string first = "", index = "";
        int scale = 1;
        long value = 0;
        foreach (string part in inside.Replace("-", "+-").Split('+', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] factor = part.Split('*');
            if (factor.Length == 2)
            {
                if (index != "") (first, index) = first == "" && scale == 1 ? (index, "") : throw new FormatException();
                bool behind = char.IsAsciiDigit(factor[1][0]);
                (index, scale) = (factor[behind ? 0 : 1], (int)Number(factor[behind ? 1 : 0]));
            }
            else if (!Array.Exists(R32, r => r == part) && !Array.Exists(R16, r => r == part)) value += Number(part);
            else if (first == "") first = part;
            else if (index == "") index = part;
            else throw new FormatException();
        }
        if (index == "ESP" && scale == 1 || first is "SI" or "DI" && index is "BX" or "BP") (first, index) = (index, first);
        return new Item(Kind.Memory, Value: value, Size: size, Segment: segment, Base: first, Index: index, Scale: scale, Name: far ? "FAR" : "");
    }

    // What was written, and what the disassembler prints.
    private static bool Same(Line a, Line b, int width, int addressSize)
    {
        if (a.Mnemonic != b.Mnemonic || a.Segment != b.Segment || a.Items.Length != b.Items.Length || a.Prefix != b.Prefix) return false;
        for (int i = 0; i < a.Items.Length; i++)
        {
            Item x = a.Items[i], y = b.Items[i];
            if (x.Kind != y.Kind || x.Name != y.Name || x.Segment != y.Segment || x.Base != y.Base || x.Index != y.Index || x.Scale != y.Scale || x.Selector != y.Selector) return false;
            if (x.Size != y.Size && (x.Kind != Kind.Memory || x.Size != 0 && y.Size != 0)) return false;
            int bits = x.Kind == Kind.Number && width is 8 or 16 ? width : x.Kind == Kind.Memory ? addressSize : 32;
            if ((x.Value - y.Value & (1L << bits) - 1) != 0) return false;
            if (bits < 32 && (x.Value >= 1L << bits || x.Value < -(1L << bits - 1))) return false;
        }
        return true;
    }

    private static string Print(ReadOnlySpan<byte> code, bool wide)
    {
        // The disassembler may look at more bytes than the instruction has.
        byte* bytes = stackalloc byte[24];
        code.CopyTo(new Span<byte>(bytes, 24));
        return x86ia32.Disassemble(bytes, code.Length, 0, wide, wide, out _);
    }

    private static x86ia32.ICacheEntry Entry(Form form, int operandSize, int addressSize, out byte opcodeMask, out byte modMask)
    {
        ref readonly x86ia32.AssemblyForm f = ref x86ia32.Instructions[form.Index].Syntaxes[form.Encoding];
        int extended = (byte)f.u32Value == 0x0F && f.FixedLength > 1 ? 1 : 0;
        var e = new x86ia32.ICacheEntry
        {
            Index = (ushort)form.Index, Encoding = (byte)form.Encoding, OperandSize = (byte)operandSize, AddressSize = (byte)addressSize,
            Extended = (byte)extended, Opcode = (byte)(f.u32Value >> extended * 8), MandatoryPrefix = f.MandatoryPrefix,
            HasModRM = (byte)(f.FixedLength - extended - 1), ImmediateSize = f.ImmediateSize == 255 ? (byte)(operandSize / 8) : f.ImmediateSize
        };
        opcodeMask = (byte)(f.u32Mask >> extended * 8);
        modMask = e.HasModRM != 0 ? (byte)(f.u32Mask >> (extended + 1) * 8) : (byte)0xFF;
        if (e.HasModRM != 0) e.ModRM = (byte)(f.u32Value >> (extended + 1) * 8);
        return e;
    }

    private static byte[] Bytes(in x86ia32.ICacheEntry entry, bool wide)
    {
        Span<byte> output = stackalloc byte[x86ia32.MaximumLength];
        int size = x86ia32.Assemble(entry, wide, wide, output);
        return size > 0 ? output[..size].ToArray() : null;
    }

    // Which mnemonics the disassembler has for each form.
    private static Dictionary<string, List<Form>> Collect()
    {
        var all = new Dictionary<string, List<Form>>();
        for (int i = 0; i < x86ia32.Instructions.Length; i++)
            for (int k = 0; k < x86ia32.Instructions[i].Syntaxes.Length; k++)
                foreach (int size in (int[])[32, 16])
                    foreach (var (mod, address) in ((int, int)[])[(0, 32), (0xC0, 32), (0, 16)])
                    {
                        var e = Entry(new Form(i, k), size, address, out _, out byte modMask);
                        if (x86ia32.Instructions[i].Syntaxes[k].AbsoluteAddress != 0) e.DisplacementSize = (byte)(address / 8);
                        if (e.HasModRM != 0) e.ModRM |= (byte)(mod & ~modMask);
                        if (Bytes(e, true) is not { } code) continue;
                        string name = Print(code, true);
                        try { name = Read(name).Mnemonic; } catch (Exception) { name = name.Split(' ')[0]; }
                        if (!all.TryGetValue(name, out var forms)) all[name] = forms = new();
                        if (!forms.Contains(new Form(i, k))) forms.Add(new Form(i, k));
                    }
        return all;
    }

    private static int RegisterNumber(string name)
    {
        foreach (string[] names in (string[][])[R32, R16, R8, Segments]) if (Array.IndexOf(names, name) is >= 0 and var n) return n;
        string digits = new(name.Where(char.IsAsciiDigit).ToArray());
        return digits.Length == 1 && name is ['C' or 'D', 'R', _] or ['M', 'M', _] or ['X', 'M', 'M', _] or ['S', 'T', '(', _, ')'] ? digits[0] - '0' : -1;
    }

    internal static byte[] Assemble(Line line, long? distance, bool wide)
    {
        if (!Forms.TryGetValue(line.Mnemonic, out var forms)) return null;
        // Two operands of which the first is meant twice, or where the order means nothing.
        if (line.Mnemonic == "IMUL" && line.Items is [{ Kind: Kind.Register }, { Kind: Kind.Number }]) line = line with { Items = [line.Items[0], line.Items[0], line.Items[1]] };
        if (line.Choice != 1) return All(line, forms, wide).ElementAtOrDefault(line.Choice - 1);
        // Without $66 the base of the table is cut to 24 bits in 16 bit code, for the 80286: only "word" asks for that.
        if (!wide && line.Only == 0 && line.Mnemonic is "LGDT" or "LIDT") line = line with { Only = 32 };
        byte[] found = Search(line, forms, distance, wide);
        if (found == null && line.Mnemonic is "TEST" or "XCHG" && line.Items.Length == 2) found = Search(line with { Items = [line.Items[1], line.Items[0]] }, forms, distance, wide);
        return found;
    }

    // Every encoding, the one without a number first.
    private static List<byte[]> All(Line line, List<Form> forms, bool wide)
    {
        var all = new List<byte[]>();
        void Take(IEnumerable<byte[]> more) { foreach (byte[] code in more) if (!all.Exists(c => c.AsSpan().SequenceEqual(code))) all.Add(code); }
        if (Assemble(line with { Choice = 1 }, null, wide) is { } usual) all.Add(usual);
        var found = new List<byte[]>();
        Search(line, forms, null, wide, found);
        if (line.Mnemonic is "TEST" or "XCHG" && line.Items.Length == 2) Search(line with { Items = [line.Items[1], line.Items[0]] }, forms, null, wide, found);
        Take(found.OrderBy(c => c.Length).ThenBy(Convert.ToHexString, StringComparer.Ordinal));
        return all;
    }

    private static readonly Dictionary<(string, bool), byte[]> known = new();

    internal static int Choice(string text, ReadOnlySpan<byte> code, bool wide)
    {
        try
        {
            if (!known.TryGetValue((text, wide), out byte[] usual)) known[(text, wide)] = usual = Assemble(Written(text, wide), null, wide);
            if (usual != null && code.SequenceEqual(usual)) return 1;
            Line line = Written(text, wide);
            if (!Forms.TryGetValue(line.Mnemonic, out var forms)) return 0;
            var all = All(line, forms, wide);
            for (int i = 0; i < all.Count; i++) if (code.SequenceEqual(all[i])) return i + 1;
        }
        catch (Exception e) when (e is FormatException or SourceError or OverflowException) { }
        return 0;
    }

    private static byte[] Search(Line line, List<Form> forms, long? distance, bool wide, List<byte[]> every = null)
    {
        int usual = wide ? 32 : 16, near = usual / 8;
        Item memory = line.Items.FirstOrDefault(i => i.Kind == Kind.Memory);
        Item far = line.Items.FirstOrDefault(i => i.Kind == Kind.Far);
        int[] registers = line.Items.Where(i => i.Kind == Kind.Register).Select(i => RegisterNumber(i.Name)).Where(n => n >= 0).Append(0).Distinct().ToArray();
        long[] numbers = line.Items.Where(i => i.Kind == Kind.Number).Select(i => i.Value).ToArray();
        string segment = line.Segment != "" ? line.Segment : memory?.Segment ?? "";
        if (memory != null && memory.Size == 0 && line.Mnemonic is "CALL" or "JMP" or "PUSH" or "POP") line = line with { Items = line.Items.Select(i => i == memory ? i with { Size = near } : i).ToArray() };

        int addressSize = AddressSize(line.Mnemonic, memory, wide);

        byte[] best = null;
        int bestSize = 0;
        foreach (Form form in forms)
        {
            ref readonly x86ia32.AssemblyForm f = ref x86ia32.Instructions[form.Index].Syntaxes[form.Encoding];
            foreach (int size in (int[])[usual, 48 - usual])
            {
                if (line.Only != 0 && size != line.Only) continue;
                var start = Entry(form, size, addressSize, out byte opcodeMask, out byte modMask);
                if (distance != null && (start.ImmediateSize != 1 && start.ImmediateSize != near || size != usual)) continue;
                if (distance != null && (line.Short && start.ImmediateSize != 1 || line.Near && start.ImmediateSize != near)) continue;
                start.Lock = line.Prefix.Contains("LOCK") ? (byte)1 : (byte)0;
                start.Repeat = line.Prefix.Contains("REPNE") ? (byte)0xF2 : line.Prefix.Contains("REP") ? (byte)0xF3 : (byte)0;
                if (segment != "") start.Segment = SegmentPrefixes[Array.IndexOf(Segments, segment)];
                if (far != null) { start.Selector = (ushort)far.Selector; start.Immediate = (uint)far.Value; }
                else if (line.Mnemonic == "ENTER" && numbers.Length == 2) start.Immediate = (uint)(numbers[0] & 0xFFFF | numbers[1] << 16);
                else if (numbers.Length > 0) start.Immediate = (uint)numbers[^1];
                else if (line.Mnemonic is "AAM" or "AAD") start.Immediate = 10;

                foreach (var placed in Places(start, f, memory, modMask, every != null))
                    foreach (int inOpcode in (byte)~opcodeMask == 0 ? [0] : registers)
                        foreach (int reg in start.HasModRM == 0 || (modMask & 0x38) != 0 ? [0] : registers)
                            foreach (int rm in start.HasModRM == 0 || (modMask & 7) != 0 || memory != null ? [0] : registers)
                            {
                                var e = placed;
                                e.Opcode |= (byte)(inOpcode & ~opcodeMask);
                                e.ModRM |= (byte)(reg << 3 & ~modMask | rm);
                                if (Bytes(e, wide) is not { } code) continue;
                                if (distance != null)
                                {
                                    long value = distance.Value - code.Length;
                                    if (e.ImmediateSize == 1 && value is < -128 or > 127) continue;
                                    e.Immediate = (uint)value;
                                    code = Bytes(e, wide);
                                }
                                if (code == null || every == null && best != null && code.Length >= best.Length && memory is not { Size: 0 }) continue;
                                Line printed;
                                try { printed = Read(Print(code, wide)); }
                                catch (Exception) { continue; }
                                Line wanted = distance == null ? line : line with { Items = [new Item(Kind.Number, Value: distance.Value)] };
                                if (!Same(wanted, printed, distance != null ? usual : line.Mnemonic is "ENTER" or "IN" or "OUT" or "RET" or "RETF" ? 32 : Width(printed, line), addressSize)) continue;
                                if (every != null) { every.Add(code); continue; }
                                int memorySize = printed.Items.FirstOrDefault(i => i.Kind == Kind.Memory)?.Size ?? 0;
                                if (best != null && memorySize != bestSize && memory is { Size: 0 })
                                    throw new SourceError("The size of the memory operand is not clear: write BYTE, WORD, DWORD... PTR before it");
                                if (best == null || code.Length < best.Length) (best, bestSize) = (code, memorySize);
                            }
            }
        }
        return best;
    }

    // The registers of a memory operand say it, or how large its address is.
    private static int AddressSize(string mnemonic, Item memory, bool wide)
    {
        if (mnemonic is "JCXZ" or "JECXZ") return mnemonic == "JCXZ" ? 16 : 32;
        if (memory == null) return wide ? 32 : 16;
        if (memory.Base == "" && memory.Index == "") return wide || memory.Value is < -0x8000 or > 0xFFFF ? 32 : 16;
        return Array.IndexOf(R16, memory.Base) >= 0 || Array.IndexOf(R16, memory.Index) >= 0 ? 16 : 32;
    }

    private static readonly string[] Pairs = ["BX+SI", "BX+DI", "BP+SI", "BP+DI", "SI+", "DI+", "BP+", "BX+"];

    // How many bits a number counts in: those of the first operand.
    private static int Width(Line printed, Line written)
    {
        Item first = printed.Items.FirstOrDefault(i => i.Kind != Kind.Number);
        if (written.Mnemonic is "SHL" or "SHR" or "SAR" or "ROL" or "ROR" or "RCL" or "RCR" or "SHLD" or "SHRD" or "BT" or "BTS" or "BTR" or "BTC") return 8;
        if (first == null) return printed.Items is [{ Size: 2 }] ? 16 : 32;
        if (first.Kind == Kind.Memory) return first.Size * 8;
        return Array.IndexOf(R8, first.Name) >= 0 ? 8 : Array.IndexOf(R16, first.Name) >= 0 ? 16 : 32;
    }

    // The ways to write the memory operand, or the one way without it.
    private static List<x86ia32.ICacheEntry> Places(x86ia32.ICacheEntry e, in x86ia32.AssemblyForm f, Item memory, byte modMask, bool every)
    {
        var all = new List<x86ia32.ICacheEntry>();
        if (f.AbsoluteAddress != 0)
        {
            if (memory is not { Base: "", Index: "" }) return all;
            e.DisplacementSize = (byte)(e.AddressSize / 8);
            e.Displacement = (int)memory.Value;
            all.Add(e);
            return all;
        }
        if (memory == null)
        {
            if (e.HasModRM != 0) e.ModRM |= (byte)(0xC0 & ~modMask);
            all.Add(e);
            return all;
        }
        if (e.HasModRM == 0 || (modMask & 0xC0) != 0) return all;
        if (e.AddressSize == 16)
        {
            bool none = memory.Base == "" && memory.Index == "";
            int pair = none ? 6 : Array.IndexOf(Pairs, memory.Base + "+" + memory.Index);
            if (pair < 0 || memory.Scale != 1 || memory.Value is < -0x8000 or > 0xFFFF) return all;
            e.Displacement = (short)memory.Value;
            e.ModRM |= (byte)pair;
            foreach (int mod in none ? (int[])[0] : [0, 1, 2])
            {
                if (mod == 0 && !none && (e.Displacement != 0 || pair == 6) || mod == 1 && e.Displacement is < -128 or > 127) continue;
                var one = e;
                one.ModRM |= (byte)(mod << 6);
                one.DisplacementSize = (byte)(none ? 2 : mod);
                all.Add(one);
                if (!every) break;
            }
            return all;
        }
        int first = memory.Base == "" ? 5 : Array.IndexOf(R32, memory.Base), index = memory.Index == "" ? 4 : Array.IndexOf(R32, memory.Index);
        if (first < 0 || index < 0 || memory.Index == "ESP" || memory.Scale is not (1 or 2 or 4 or 8)) return all;
        e.Displacement = (int)memory.Value;
        if (index != 4 || first == 4)
        {
            e.HasSIB = 1;
            e.SIB = (byte)(System.Numerics.BitOperations.Log2((uint)memory.Scale) << 6 | index << 3 | first);
        }
        e.ModRM |= (byte)(e.HasSIB != 0 ? 4 : first);
        foreach (int mod in memory.Base == "" ? (int[])[0] : [0, 1, 2])
        {
            if (mod == 0 && memory.Base != "" && (e.Displacement != 0 || first == 5) || mod == 1 && e.Displacement is < -128 or > 127) continue;
            var one = e;
            one.ModRM |= (byte)(mod << 6);
            one.DisplacementSize = (byte)(mod == 0 ? memory.Base == "" ? 4 : 0 : mod == 1 ? 1 : 4);
            all.Add(one);
            if (!every) break;
        }
        return all;
    }
}
