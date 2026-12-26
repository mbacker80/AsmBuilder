using System.Text;

namespace AsmBuilder;

internal sealed class Disassembler(PackSet packs, LanguagePack start)
{
    private sealed class Region
    {
        public uint Base;
        public byte[] Data;
        public Item[] At;           // the instruction that starts at this byte
        public byte[] Kind;         // Unknown, Code or Plain
        public bool Holds(uint address) => address >= Base && address - Base < (uint)Data.Length;
    }

    private sealed class Item
    {
        public Decoded What;
        public LanguagePack Pack;
        public string After;        // the pack's state behind it
        public bool? Writable;      // whether that was tried without its label's name
        public bool Raw;            // the assembler does not write it like this
        public int Delayed;         // how many of the instructions behind it still run
    }

    private const byte Unknown = 0, Code = 1, Plain = 2;
    private const int Zeros = 32, Letters = 6;      // so many in a row are no code

    public bool FollowOnly;         // what no jump leads to is data
    public bool Comments;           // address and bytes behind each line
    public string Title = "";
    public uint? ElfEntry;

    private readonly List<Region> regions = new();
    private readonly List<(uint Address, LanguagePack Pack)> entries = new();
    private readonly SortedDictionary<uint, string> names = new();
    private readonly SortedDictionary<uint, string> outside = new();     // of these no line has the address
    private readonly Dictionary<string, int> labels = new();
    private readonly Compiler compiler = new(packs) { Start = start };

    public int Instructions, NotWritable;

    public void Add(uint address, byte[] data)
    {
        if (data.Length == 0) return;
        if (address + (ulong)data.Length > 1UL << 32) throw new CompileError("-base", "The file does not fit behind this address");
        if (address % start.Alignment != 0) throw new CompileError("-base", $"The address has to be a multiple of {start.Alignment}");
        if (regions.Exists(r => address < r.Base + (ulong)r.Data.Length && r.Base < address + (ulong)data.Length)) throw new CompileError("input", $"Two parts of the file lie at {address:X8}");
        regions.Add(new Region { Base = address, Data = data, At = new Item[data.Length], Kind = new byte[data.Length] });
    }

    public void Enter(uint address, LanguagePack pack)
    {
        if (Find(address) == null) throw new CompileError("-entry", $"{address:X8} is not in the file");
        if (address % pack.Alignment != 0) throw new CompileError("-entry", $"{address:X8} is not a multiple of {pack.Alignment}");
        entries.Add((address, pack));
    }

    private Region Find(uint address) => regions.Find(r => r.Holds(address));

    public string Write()
    {
        if (regions.Count == 0) throw new CompileError("input", "There is nothing in the file");
        regions.Sort((a, b) => a.Base.CompareTo(b.Base));
        packs.Reset();
        if (entries.Count > 0) Follow(entries);
        else if (ZeroRun(regions[0], 0, regions[0].Data.Length) < Zeros) Follow([(regions[0].Base, start)]);
        foreach (var r in regions) Rest(r);
        NameTargets();
        foreach (var r in regions) TryAll(r);
        return Proven();
    }

    private static Item Read(Region r, int at, int end, LanguagePack pack)
    {
        if ((r.Base + (uint)at) % pack.Alignment != 0) return null;
        var what = pack.Decode(r.Data, at, r.Base + (uint)at);
        return what == null || what.Length <= 0 || at + what.Length > end ? null : new Item { What = what, Pack = pack, After = pack.State, Delayed = what.Ends ? what.Delay : 0 };
    }

    private static bool Free(Region r, int at, int length)
    {
        for (int i = at; i < at + length; i++) if (r.Kind[i] != Unknown) return false;
        return true;
    }

    private static void Keep(Region r, int at, Item item)
    {
        r.At[at] = item;
        Array.Fill(r.Kind, Code, at, item.What.Length);
    }

    // What an instruction reads is no code.
    private void KeepData(Decoded what)
    {
        if (what.Flow != Flow.Data || what.Size == 0 || Find(what.Target) is not { } r) return;
        int at = (int)(what.Target - r.Base);
        if (at + what.Size <= r.Data.Length && Free(r, at, what.Size)) Array.Fill(r.Kind, Plain, at, what.Size);
    }

    private void Follow(IEnumerable<(uint, LanguagePack)> from)
    {
        var open = new Stack<(uint Address, LanguagePack Pack, string State)>(from.Reverse().Select(e => (e.Item1, e.Item2, "")));
        while (open.TryPop(out var way))
        {
            if (Find(way.Address) is not { } r) continue;
            way.Pack.State = way.State;
            int left = -1;
            for (int at = (int)(way.Address - r.Base); at < r.Data.Length && left != 0; left--)
            {
                var item = Read(r, at, r.Data.Length, way.Pack);
                if (item == null || !Free(r, at, item.What.Length)) break;
                Keep(r, at, item);
                KeepData(item.What);
                if (item.What.Flow is Flow.Branch or Flow.Jump or Flow.Call)
                    open.Push((item.What.Target, item.What.Pack == null ? way.Pack : packs.Find(item.What.Pack) ?? way.Pack, item.After));
                if (item.What.Ends && left < 0) left = item.What.Delay + 1;
                at += item.What.Length;
            }
        }
    }

    // A piece of what no jump led to: to the end of a function, or data for certain.
    private sealed record Piece(int At, int End, List<(int At, Item Item)> Found, int Bad)
    {
        // One in twelve that makes no sense is too much for code, and pixels never jump.
        public bool IsData => Found.Count == 0 || Bad * 12 > Found.Count
            || Found.Count >= Straight && Found.Count(f => f.Item.What.Flow is Flow.Branch or Flow.Jump or Flow.Call || f.Item.What.Ends) * (Straight / 2) < Found.Count;
    }

    private const int Straight = 128;
    private const int Few = 16;     // instructions that say nothing when there is data around them

    // Between the code that was followed: read as code too, function by function, unless it does not look like it.
    private void Rest(Region r)
    {
        LanguagePack pack = start;
        string state = "";
        for (int at = 0; at < r.Data.Length;)
        {
            if (r.Kind[at] != Unknown)
            {
                if (r.At[at] is { } known) (pack, state) = (known.Pack, known.After);
                at++;
                continue;
            }
            int end = at;
            while (end < r.Data.Length && r.Kind[end] == Unknown) end++;
            var pieces = new List<Piece>();
            if (!FollowOnly)
                for (int next = at; next < end; next = pieces[^1].End)
                {
                    pieces.Add(NextPiece(r, next, end, pack, state));
                    if (!pieces[^1].IsData) state = pieces[^1].Found[^1].Item.After;
                }
            for (int first = 0; first < pieces.Count;)
            {
                int last = first, instructions = 0;
                while (last < pieces.Count && !pieces[last].IsData) instructions += pieces[last++].Found.Count;
                bool alone = instructions < Few && first > 0 && last < pieces.Count && pieces[first - 1].Found.Count > 0 && pieces[last].Found.Count > 0;
                if (!alone)
                    foreach (var (where, item) in pieces.Skip(first).Take(last - first).SelectMany(p => p.Found))
                    {
                        // One before it may have shown that this is data.
                        if (!Free(r, where, item.What.Length)) continue;
                        Keep(r, where, item);
                        KeepData(item.What);
                    }
                first = last + 1;
            }
            for (; at < end; at++) if (r.Kind[at] == Unknown) r.Kind[at] = Plain;
        }
    }

    private Piece NextPiece(Region r, int at, int end, LanguagePack pack, string state)
    {
        int unit = pack.Alignment, length = Text(r, at, end, unit);
        if (length == 0 && ZeroRun(r, at, end) is >= Zeros and var zeros) length = Math.Max(1, zeros / unit * unit);
        // Zeros up to the next code or data only fill the space, unless they are NOP.
        if (length == 0 && ZeroRun(r, at, end) == end - at && pack.Decode(new byte[16], 0, 0)?.Text != "nop") length = end - at;
        if (length == 0 && (r.Base + (uint)at) % unit != 0) length = 1;
        if (length > 0) return new Piece(at, at + length, [], 0);

        var found = new List<(int At, Item Item)>();
        int bad = 0, next = at, left = -1;
        bool jumped = false;
        pack.State = state;
        while (next < end && left != 0)
        {
            if (next > at && left < 0 && (Text(r, next, end, unit) > 0 || ZeroRun(r, next, end) >= Zeros)) break;
            var item = Read(r, next, end, pack);
            if (item == null) { bad++; next = Math.Min(end, next + unit); jumped = false; }
            else
            {
                item.Writable = Writes(item, r, next, "", null);
                bool jumps = pack.IsBranch(r.Data[next..(next + item.What.Length)]);
                if (item.Writable == false || jumps && jumped || item.What.Flow == Flow.Branch && Find(item.What.Target) == null) bad++;
                jumped = jumps;
                found.Add((next, item));
                next += item.What.Length;
                if (item.What.Ends && left < 0) left = item.What.Delay + 1;
            }
            left = Math.Max(left - 1, -1);
        }
        return new Piece(at, next, found, bad);
    }

    private static int ZeroRun(Region r, int at, int end)
    {
        int i = at;
        while (i < end && r.Data[i] == 0) i++;
        return i - at;
    }

    // The length of a string that "print" writes: its zero, and zeros to the next instruction address.
    private static int Text(Region r, int at, int end, int unit)
    {
        if ((r.Base + (uint)at) % unit != 0) return 0;
        int i = at;
        while (i < end && r.Data[i] is >= 0x20 and < 0x7F or 9 or 10 or 13) i++;
        if (i - at < Letters || i == end || r.Data[i] != 0) return 0;
        int length = (i - at + unit) / unit * unit;
        if (at + length > end) return 0;
        for (; i < at + length; i++) if (r.Data[i] != 0) return 0;
        return length;
    }

    private static string Kinds(Flow flow) => flow switch { Flow.Branch => "B", Flow.Jump => "J", Flow.Call => "FNC", Flow.None => "L", _ => "D" };

    private void NameTargets()
    {
        void Name(uint address, Flow by, LanguagePack pack)
        {
            string name = $"_{Kinds(by)}_{address / (uint)pack.Unit:X5}";
            if (Find(address) is not { } r) outside.TryAdd(address, name);
            else if (r.Kind[address - r.Base] == Code && r.At[address - r.Base] == null)
            {
                // Inside an instruction: named from its start.
                int first = (int)(address - r.Base);
                while (r.At[first] == null) first--;
                uint owner = r.Base + (uint)first;
                names.TryAdd(owner, $"_{Kinds(Flow.None)}_{owner / (uint)pack.Unit:X5}");
            }
            else names.TryAdd(address, name);
        }
        foreach (var e in entries) Name(e.Address, Flow.Call, e.Pack);
        foreach (var r in regions)
            foreach (var item in r.At)
                if (item != null && item.What.Flow != Flow.None) Name(item.What.Target, item.What.Flow, item.Pack);
        foreach (var n in names.Concat(outside)) labels[n.Value] = (int)n.Key;
    }

    private string Label(uint address)
    {
        if (names.TryGetValue(address, out string name) || outside.TryGetValue(address, out name)) return ":" + name;
        var r = Find(address);
        int first = (int)(address - r.Base);
        while (r.At[first] == null) first--;
        return $":{names[r.Base + (uint)first]}+{address - r.Base - first}";
    }

    // Whether the text assembles to the bytes. Without a label it is always the same; one that fails for now is only
    // asked about with any name for its label.
    private bool Writes(Item item, Region r, int at, string label, Dictionary<string, int> known)
    {
        var what = item.What;
        uint address = r.Base + (uint)at;
        if (known == null) (label, known) = (":_X", new() { ["_X"] = (int)what.Target });
        bool Same(string text) => text != null && compiler.Try(item.Pack, text, address, known) is { } bytes && bytes.AsSpan().SequenceEqual(r.Data.AsSpan(at, what.Length));
        return Same(what.Text?.Replace(Decoded.Label, label)) || Same(what.Plain);
    }

    private void TryAll(Region r)
    {
        for (int at = 0; at < r.Data.Length; at++)
        {
            if (r.At[at] is not { } item) continue;
            Instructions++;
            var what = item.What;
            string label = what.Flow == Flow.None ? "" : Label(what.Target), full = what.Text?.Replace(Decoded.Label, label);
            string plain = what.Plain;
            if (what.Flow != Flow.None || item.Writable == null)
            {
                what.Plain = null;
                bool good = Writes(item, r, at, label, labels);
                if (!good && plain != null) { what.Text = what.Plain = plain; if (Writes(item, r, at, label, labels)) (good, full) = (true, plain); }
                item.Raw = !good;
            }
            else item.Raw = item.Writable == false;
            what.Text = full ?? plain;
            what.Plain = plain;
        }
    }

    // The whole source, compiled and compared. A line that is wrong after all becomes data.
    private string Proven()
    {
        while (true)
        {
            string text = Source(out var lines);
            int failed = compiler.Again(new SourceFile("(disassembly)", text));
            (Region Region, int At)? wrong = null;
            if (failed >= 0) wrong = lines.TryGetValue(failed, out var there) ? there : throw new CompileError("disassembly", "line " + (failed + 1) + " does not compile: " + text.Split('\n')[failed]);
            else
                foreach (var r in regions)
                {
                    var made = new byte[r.Data.Length];
                    var written = new bool[r.Data.Length];
                    foreach (var e in compiler.Output)
                        for (int i = 0; i < e.Data.Length; i++)
                            if (r.Holds(e.Address + (uint)i)) (made[e.Address + i - r.Base], written[e.Address + i - r.Base]) = (e.Data[i], true);
                    int at = 0;
                    while (at < made.Length && written[at] && made[at] == r.Data[at]) at++;
                    if (at == made.Length) continue;
                    while (at > 0 && r.At[at] == null) at--;
                    wrong = (r, at);
                    break;
                }
            if (wrong is not { } w)
            {
                NotWritable = regions.Sum(r => r.At.Count(i => i is { Raw: true }));
                return text;
            }
            if (w.Region.At[w.At] is not { Raw: false } item) throw new CompileError("disassembly", $"{w.Region.Base + w.At:X8} does not compile to what it was");
            item.Raw = true;
        }
    }

    private string Source(out Dictionary<int, (Region, int)> lines)
    {
        var text = new StringBuilder();
        var from = new Dictionary<int, (Region, int)>();
        int count = 0;
        bool blank = true;
        void Line(string line)
        {
            if (line == "" && blank) return;
            blank = line == "";
            text.Append(line).Append('\n');
            count++;
        }
        void Statement(string line, Region r, int at, int length, string note)
        {
            int space = line.IndexOf(' ');
            line = "    " + (space < 0 ? line : line[..space].PadRight(7) + " " + line[(space + 1)..].TrimStart());
            if (Comments)
            {
                string bytes = length <= 16 ? Convert.ToHexString(r.Data, at, length) : "";
                note = $"{(r.Base + (uint)at) / (uint)start.Unit:X8} {bytes}{(note == null ? "" : "  " + note)}".TrimEnd();
            }
            Line(note == null ? line : line.PadRight(44) + " // " + note);
        }

        foreach (string line in Title.Split('\n', StringSplitOptions.RemoveEmptyEntries)) Line("// " + line);
        Line("");
        LanguagePack pack = start;
        Line("processor " + pack.Name);
        if (ElfEntry is { } entry) Line("elf.entry " + (names.TryGetValue(entry, out string main) ? ":" + main : $"${entry:X8}"));
        if (outside.Count > 0) { Line(""); Line("// Not in this file"); }
        foreach (var o in outside) Line($"define {o.Value} ${o.Key:X8}");

        foreach (var r in regions)
        {
            Line("");
            Line($"address ${r.Base:X8}");
            Line("");
            int left = -1;
            for (int at = 0; at < r.Data.Length;)
            {
                uint address = r.Base + (uint)at;
                bool named = names.TryGetValue(address, out string name);
                var item = r.At[at];
                if (item != null && item.Pack != pack)
                {
                    pack = item.Pack;
                    Line("");
                    Line("processor " + pack.Name);
                }
                if (named) { Line(""); Line(name + ":"); }
                from[count] = (r, at);
                if (item != null)
                {
                    var what = item.What;
                    if (item.Raw) foreach (var d in Data(r, at, at + what.Length, pack, false)) Statement(d.Text, r, at, what.Length, what.Text ?? what.Plain ?? what.Note ?? "?");
                    else Statement(what.Text, r, at, what.Length, what.Note);
                    at += what.Length;
                    if (what.Ends && left < 0) left = what.Delay + 1;
                    if (left >= 0 && --left == 0) { Line(""); left = -1; }
                    continue;
                }
                left = -1;
                int end = at + 1;
                while (end < r.Data.Length && r.At[end] == null && !names.ContainsKey(r.Base + (uint)end)) end++;
                foreach (var d in Data(r, at, end, pack, true)) { from[count] = (r, d.At); Statement(d.Text, r, d.At, d.Length, null); }
                at = end;
                if (at < r.Data.Length && r.At[at] != null) Line("");
            }
        }
        lines = from;
        return text.ToString();
    }

    private static List<(int At, int Length, string Text)> Data(Region r, int at, int end, LanguagePack pack, bool search)
    {
        var all = new List<(int, int, string)>();
        int word = pack.WordBytes, unit = pack.Alignment;
        void Add(int length, string text) { all.Add((at, length, text)); at += length; }
        while (at < end)
        {
            uint address = r.Base + (uint)at;
            if (search && Text(r, at, end, unit) is > 0 and var letters) { Add(letters, Print(r, at)); continue; }
            if (search && address % unit == 0 && ZeroRun(r, at, end) / unit * unit is >= 16 and var zeros) { Add(zeros, "padding " + zeros); continue; }
            if (word == 3 && end - at >= 3) { Add(3, $"hexcode ${Number(r, at, 3, pack.BigEndian):X6}"); continue; }

            // A row, to where something else begins.
            int size = word == 4 && address % 4 == 0 && end - at >= 4 ? 4 : unit == 2 && address % 2 == 0 && end - at >= 2 ? 2 : 1, row = 0;
            while (row < 16 && at + row + size <= end && (row == 0 || !search || Text(r, at + row, end, unit) == 0 && ZeroRun(r, at + row, end) < 16 + unit)) row += size;
            var numbers = Enumerable.Range(0, row / size).Select(i => "$" + Number(r, at + i * size, size, pack.BigEndian).ToString("X" + size * 2));
            Add(row, (size == 4 ? ".word " : size == 2 ? ".half " : ".byte ") + string.Join(", ", numbers));
        }
        return all;
    }

    private static uint Number(Region r, int at, int size, bool big)
    {
        uint value = 0;
        for (int i = 0; i < size; i++) value |= (uint)r.Data[at + i] << (big ? size - 1 - i : i) * 8;
        return value;
    }

    private static string Print(Region r, int at)
    {
        var text = new StringBuilder("print \"");
        for (; r.Data[at] != 0; at++)
            text.Append(r.Data[at] switch { 9 => "\\t", 10 => "\\n", 13 => "\\r", (byte)'"' => "\\\"", (byte)'\\' => "\\\\", var c => ((char)c).ToString() });
        return text.Append('"').ToString();
    }

    public static bool IsElf(byte[] file) => file.Length > 0x34 && file[0] == 0x7F && file[1] == 'E' && file[2] == 'L' && file[3] == 'F';

    public static (ushort Machine, bool Big, uint Entry, List<(uint Address, byte[] Data)> Parts) ReadElf(byte[] file)
    {
        if (file[4] != 1) throw new CompileError("input", "Only 32 bit ELF files can be read");
        bool big = file[5] == 2;
        uint Get(uint at, int size)
        {
            if (at + (ulong)size > (ulong)file.Length) throw new CompileError("input", "The ELF file is damaged");
            uint value = 0;
            for (int i = 0; i < size; i++) value |= (uint)file[at + i] << (big ? size - 1 - i : i) * 8;
            return value;
        }
        var parts = new List<(uint, byte[])>();
        uint table = Get(0x1C, 4), entrySize = Get(0x2A, 2), count = Get(0x2C, 2);
        for (uint i = 0; i < count; i++)
        {
            uint at = table + i * entrySize, offset = Get(at + 4, 4), size = Get(at + 16, 4);
            if (Get(at, 4) != 1 || size == 0) continue;
            if (offset + (ulong)size > (ulong)file.Length) throw new CompileError("input", "The ELF file is damaged");
            parts.Add((Get(at + 8, 4), file[(int)offset..(int)(offset + size)]));
        }
        if (parts.Count == 0) throw new CompileError("input", "The ELF file has no program in it");
        return ((ushort)Get(0x12, 2), big, Get(0x18, 4), parts);
    }
}
