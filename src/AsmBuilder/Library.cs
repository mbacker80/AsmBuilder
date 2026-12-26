using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace AsmBuilder;

public enum ItemKind : byte
{
    Bytes,          // code and data that are the same at every address
    Label,
    Define,         // a name for a number
    Instruction,    // one that names a label, or changes the state of the pack
    Statement,      // data that names a label, and gaps
    Generate        // code that depends on where labels are: Text is the kind, Arguments what it is made of
}

public sealed record Item(ItemKind Kind, string Text, byte[] Data = null, string[] Arguments = null);

public sealed class Unit
{
    public SourceFile File;         // for messages
    public string Library = "";
    public string Pack;
    public string State = "";
    public int Place;               // the address modulo 4 that it was compiled at
    public bool Code;
    public bool AnyPack;            // CD3's libraries do not say what they are for
    public readonly List<Function> Functions = new();
    public List<Item> Items = new();

    public IEnumerable<string> Names => Items.Where(i => i.Kind is ItemKind.Label or ItemKind.Define).Select(i => i.Text);
}

public sealed partial class Compiler
{
    public readonly List<string> LibraryPaths = new();
    public bool MakeLibrary;

    private const string UnitStart = "%unit";

    private readonly List<(string Name, List<Unit> Units)> libraries = new();
    private readonly List<Unit> imported = new();
    private readonly HashSet<(string Text, LanguagePack Pack)> missing = new();     // names without a label in this pass

    private static string Text(Operand value) => value.IsNumber ? value.Value.ToString() : value.Text;

    private static Operand Read(string text) =>
        text[0] == ':' ? new Operand(OperandKind.Label, text, 0)
        : text[0] == '-' || char.IsAsciiDigit(text[0]) ? Operand.Number(long.Parse(text))
        : Operand.Register(text);

    // All code that a pack generates is asked for here, in words that a library can keep.
    private void Generate(string kind, params string[] a)
    {
        int first = unit?.Items.Count ?? 0;
        var into = unit;
        placed = false;
        switch (kind)
        {
            case "load": pack.Load(this, a[0], Read(a[1]), a[2] != ""); break;
            case "float": pack.LoadFloat(this, a[0], Read(a[1]), a[2] != ""); break;
            case "assign": pack.Assign(this, a[0], Read(a[1])); break;
            case "math": pack.Math(this, a[0], a[1], Read(a[2])); break;
            case "branch": pack.Branch(this, a[0], a[1], Read(a[2]), a[3]); break;
            case "case": pack.Case(this, a[0], Read(a[1]), a[2]); break;
            case "settle": pack.Settle(this); break;
            case "jump": pack.Jump(this, a[0]); break;
            case "jumpto": pack.JumpTo(this, uint.Parse(a[0].TrimStart('-')) is var at && a[0][0] == '-' ? 0 - at : at, a[1]); break;
            case "loop": pack.Loop(this, a[0], a[1] == "" ? null : a[1], a[2], Read(a[3])); break;
            case "return": pack.Return(this, a[0] == "" ? null : Read(a[0]), a[1]); break;
            case "enter": pack.Enter(this, functions[a[0]]); break;
            case "leave": pack.Leave(this, functions[a[0]]); break;
            case "call":
            {
                if (!functions.TryGetValue(a[0], out var function)) throw Error($"Function '{a[0]}' has not been declared");
                if (function.Arguments.Count != a.Length - 1) throw Error($"The library calls '{a[0]}' with {a.Length - 1} arguments; it has {function.Arguments.Count}");
                pack.Call(this, function, a.Skip(1).Select(Read).ToList());
                break;
            }
            default: throw Error($"This library needs a newer AsmBuilder ({kind})");
        }
        // The frame of a function is a matter of its start and its end together.
        if (Recording && (placed || kind is "enter" or "leave"))
        {
            if (into != unit) first = 0;
            unit?.Items.RemoveRange(first, unit.Items.Count - first);
            Record(ItemKind.Generate, kind, null, a);
        }
    }

    private readonly List<Unit> units = new();
    private Unit unit;              // that is being made; null: the next item starts one
    private bool placed;            // what was generated depends on an address

    private bool Recording => MakeLibrary && final;

    private void Record(ItemKind kind, string text, byte[] data = null, string[] arguments = null)
    {
        if (!Recording || kind == ItemKind.Bytes && data.Length == 0) return;
        if (unit == null)
        {
            units.Add(unit = new Unit { Pack = pack.Name, State = pack.State, Place = addr & 3, Code = current != null && kind != ItemKind.Define, File = file });
            if (unit.Code) unit.Functions.Add(current);
        }
        if (kind is ItemKind.Instruction or ItemKind.Generate) unit.Code = true;
        if (kind is ItemKind.Label or ItemKind.Define && text != current?.Name && functions.TryGetValue(text, out var function)) unit.Functions.Add(function);
        unit.Items.Add(new Item(kind, text, data, arguments));
    }

    // Data whose value is an address.
    private void WithAddress(string statement, Action write)
    {
        int first = unit?.Items.Count ?? 0;
        placed = false;
        write();
        if (!Recording || !placed) return;
        unit.Items.RemoveRange(first, unit.Items.Count - first);
        Record(ItemKind.Statement, statement);
    }

    private void NotInLibrary()
    {
        if (MakeLibrary) throw Error("This writes to a fixed address, which a library cannot do");
    }

    // Names that the compiler made up are only unique in one program.
    private static readonly Regex MadeUp = new(@"%(?!exit%)[a-z.]+%\d+", RegexOptions.CultureInvariant);

    public byte[] Library()
    {
        var keep = units.Where(u => u.Items.Any(i => i.Kind != ItemKind.Statement)).ToList();
        foreach (var u in keep.Where(u => !u.Names.Any()).ToList())
        {
            if (u.Items.Exists(i => i.Kind is ItemKind.Bytes or ItemKind.Generate)) Warnings.Add($"{u.File.Name}: code or data without a name is left out of the library: nothing could import it");
            keep.Remove(u);
        }
        if (keep.Count == 0) throw new CompileError("-cdl", "There is nothing with a name to put into a library");
        byte[] plain = Write(keep, "");
        return Write(keep, "%" + Convert.ToHexString(SHA256.HashData(plain), 0, 5));
    }

    private static byte[] Write(List<Unit> units, string mark)
    {
        var bytes = new MemoryStream();
        var w = new BinaryWriter(bytes, Encoding.UTF8);
        string Named(string s) => MadeUp.Replace(s, m => m.Value + mark);
        void Texts(IReadOnlyCollection<string> all) { w.Write7BitEncodedInt(all.Count); foreach (string s in all) w.Write(s); }
        w.Write(".CDL"u8);
        w.Write(1);
        w.Write7BitEncodedInt(units.Count);
        foreach (var u in units)
        {
            w.Write(u.Pack);
            w.Write(u.State);
            w.Write((byte)u.Place);
            w.Write(u.Code);
            w.Write7BitEncodedInt(u.Functions.Count);
            foreach (var f in u.Functions)
            {
                w.Write(f.Name);
                w.Write(f.Bare);
                Texts(f.Arguments);
                foreach (bool real in f.IsFloat) w.Write(real);
                Texts(f.Saved);
            }
            var items = new List<Item>();
            foreach (var i in u.Items)
                if (i.Kind == ItemKind.Bytes && items.Count > 0 && items[^1].Kind == ItemKind.Bytes) items[^1] = new Item(ItemKind.Bytes, null, [.. items[^1].Data, .. i.Data]);
                else items.Add(i);
            w.Write7BitEncodedInt(items.Count);
            foreach (var i in items)
            {
                w.Write((byte)i.Kind);
                if (i.Kind != ItemKind.Bytes) w.Write(Named(i.Text));
                if (i.Kind is ItemKind.Bytes or ItemKind.Define) { w.Write7BitEncodedInt(i.Data.Length); w.Write(i.Data); }
                if (i.Kind == ItemKind.Generate) Texts(i.Arguments.Select(Named).ToList());
            }
        }
        return bytes.ToArray();
    }

    private List<Unit> OpenLibrary(string library)
    {
        string name = library.Split('.')[0] + ".cdl";
        string found = LibraryPaths.Append(Path.Combine(AppContext.BaseDirectory, "lib")).Select(p => Path.Combine(p, name)).FirstOrDefault(System.IO.File.Exists);
        if (found == null) throw new CompileError(library, "Library file not found: " + name);
        byte[] d = System.IO.File.ReadAllBytes(found);
        if (d.Length < 12 || !d.AsSpan(0, 4).SequenceEqual(".CDL"u8)) throw new CompileError(library, "Not a function library");
        int version = BitConverter.ToInt32(d, 4);
        if (version is not (0 or 1)) throw new CompileError(library, "This library was made by a newer AsmBuilder");
        List<Unit> read;
        try { read = version == 0 ? ReadCD3(d) : ReadUnits(d); }
        catch (Exception e) when (e is EndOfStreamException or FormatException or ArgumentException or IndexOutOfRangeException or OverflowException)
        {
            throw new CompileError(library, "The library file is damaged");
        }
        foreach (var u in read)
        {
            u.Library = name;
            u.File = new SourceFile($"{name}, {u.Names.FirstOrDefault()}", "");
        }
        return read;
    }

    private static List<Unit> ReadUnits(byte[] d)
    {
        var r = new BinaryReader(new MemoryStream(d, 8, d.Length - 8), Encoding.UTF8);
        int Count() => r.Read7BitEncodedInt() is var n && n >= 0 && n <= d.Length ? n : throw new FormatException();
        string[] Texts() { var all = new string[Count()]; for (int i = 0; i < all.Length; i++) all[i] = r.ReadString(); return all; }
        var units = new List<Unit>();
        for (int n = Count(); n > 0; n--)
        {
            var u = new Unit { Pack = r.ReadString(), State = r.ReadString(), Place = r.ReadByte(), Code = r.ReadBoolean() };
            for (int k = Count(); k > 0; k--)
            {
                var f = new Function { Name = r.ReadString(), Bare = r.ReadBoolean() };
                f.Arguments.AddRange(Texts());
                foreach (string _ in f.Arguments) f.IsFloat.Add(r.ReadBoolean());
                f.Saved.AddRange(Texts());
                u.Functions.Add(f);
            }
            for (int k = Count(); k > 0; k--)
            {
                var kind = (ItemKind)r.ReadByte();
                string text = kind == ItemKind.Bytes ? null : r.ReadString();
                byte[] data = null;
                if (kind is ItemKind.Bytes or ItemKind.Define && (Count() is var size) && (data = r.ReadBytes(size)).Length != size) throw new FormatException();
                u.Items.Add(new Item(kind, text, data, kind == ItemKind.Generate ? Texts() : null));
            }
            units.Add(u);
        }
        return units;
    }

    // CD3's own libraries are for the PlayStation 2: machine code, whose jal words name the functions they need.
    private List<Unit> ReadCD3(byte[] d)
    {
        var units = new List<Unit>();
        string Text(int at) => Encoding.Latin1.GetString(d, at, Array.IndexOf(d, (byte)0, at) - at);
        int count = BitConverter.ToInt32(d, 12);
        for (int i = 0; i < count; i++)
        {
            int row = 16 + i * 20;
            string[] words = Tokens(Text(BitConverter.ToInt32(d, row)));        // extern %thisaddr name(...) or fnc name(...)
            int name = words[0].Equals("fnc", StringComparison.OrdinalIgnoreCase) ? 1 : 2;
            var needs = new List<string>();
            int at = BitConverter.ToInt32(d, row + 4);
            for (int n = BitConverter.ToInt32(d, row + 8); n > 0; n--)
            {
                needs.Add(Text(at));
                at += needs[^1].Length;
                while (at < d.Length && d[at] == 0) at++;
            }
            var u = new Unit { Pack = "r5900", Code = true, AnyPack = true };
            var f = new Function { Name = words[name] };
            pack = FindPack(u.Pack);
            ReadArguments(words, name + 1, f);
            u.Functions.Add(f);
            u.Items.Add(new Item(ItemKind.Label, f.Name));
            int start = BitConverter.ToInt32(d, row + 12), size = BitConverter.ToInt32(d, row + 16), jal = 0;
            for (int k = 0; k + 3 < size; k += 4)
                u.Items.Add(d[start + k + 3] == 0x0C ? new Item(ItemKind.Instruction, "jal :" + needs[jal++]) : new Item(ItemKind.Bytes, null, d[(start + k)..(start + k + 4)]));
            units.Add(u);
        }
        return units;
    }

    // The functions that the sources call but do not have.
    private void ImportCalls(IReadOnlyList<SourceFile> files)
    {
        var calls = new List<(string Name, LanguagePack Pack)>();
        foreach (var f in files)
        {
            file = f;
            pack = Start;
            scanned.Clear();
            bool comment = false;
            for (line = 0; line < f.Lines.Length; line++)
            {
                string text = f.Lines[line];
                if (text.StartsWith("/*")) comment = true;
                if (!comment && text != "" && !text.StartsWith("//"))
                {
                    string[] sp = Tokens(text);
                    ScanProcessor(sp);
                    switch (sp[0].ToLowerInvariant())
                    {
                        case "import": if (!libraries.Exists(l => l.Name == sp[1])) libraries.Add((sp[1], OpenKeeping(sp[1]))); break;
                        case "call": if (!calls.Contains((sp[1], pack))) calls.Add((sp[1], pack)); break;
                    }
                }
                if (text.StartsWith("*/") || comment && text.EndsWith("*/")) comment = false;
            }
        }
        line = 0;
        foreach (var (name, from) in calls)
            if (!functions.ContainsKey(name)) Import(name, from, true);
    }

    // What is wrong with a library matters once something is needed from it.
    private readonly Dictionary<string, CompileError> unread = new();

    private List<Unit> OpenKeeping(string library)
    {
        var here = pack;
        try { return OpenLibrary(library); }
        catch (CompileError e) { unread[library] = e; return []; }
        finally { pack = here; }
    }

    // What this pass had no label for. True: there is more to compile now.
    private bool ImportMissing()
    {
        if (libraries.Count == 0 || MakeLibrary) return false;
        bool more = false;
        foreach (var (text, from) in missing.ToList())
        {
            if (Defined(text, Labels.ContainsKey) || Defined(text, n => imported.Exists(u => u.Names.Contains(n)))) continue;
            more |= Defined(text, n => Import(n, from, false));
        }
        return more;
    }

    // The name, or the name before an offset.
    private static bool Defined(string text, Func<string, bool> known)
    {
        if (known(text)) return true;
        for (int cut = text.LastIndexOfAny(['+', '-']); cut > 0; cut = text.LastIndexOfAny(['+', '-'], cut - 1))
            if (known(text.Substring(0, cut))) return true;
        return false;
    }

    private bool Import(string name, LanguagePack from, bool call)
    {
        Unit other = null;
        foreach (var (library, content) in libraries)
        {
            if (call && unread.TryGetValue(library, out var problem)) throw problem;
            var found = content.FindAll(u => call ? u.Functions.Exists(f => f.Name == name) : u.Names.Contains(name));
            if (found.Find(u => Fits(u, from, call)) is not { } u) { other ??= found.FirstOrDefault(); continue; }
            if (imported.Contains(u)) return true;
            foreach (var f in u.Functions)
                if (!functions.TryAdd(f.Name, f)) throw new CompileError(u.File.Name, $"Function '{f.Name}' is already in the program");
            if (MakeLibrary) return true;       // it is enough to know how to call it
            Log($"Importing '{name}' from library '{u.Library}'");
            imported.Add(u);
            foreach (var i in u.Items)
            {
                string need = i.Kind == ItemKind.Generate && i.Text == "call" ? i.Arguments[0] : u.AnyPack && i.Kind == ItemKind.Instruction ? i.Text[5..] : null;
                if (need != null && !functions.ContainsKey(need) && !Import(need, packs.Find(u.Pack), true))
                    throw new CompileError(u.File.Name, $"This needs the function '{need}', which is in no imported library");
            }
            return true;
        }
        if (other != null) throw new CompileError(other.File.Name, $"This is for {other.Pack}, not for {from.Name}");
        return false;
    }

    // Code calls only its own kind. Names are also used across packs that go together, like ARM and Thumb.
    private bool Fits(Unit u, LanguagePack from, bool call)
    {
        if (u.AnyPack || u.Pack == from.Name) return true;
        if (call || packs.Find(u.Pack) is not { } its) return false;
        return its.GetType().Assembly == from.GetType().Assembly || !u.Code && its.BigEndian == from.BigEndian && its.Unit == from.Unit;
    }

    private void CompileUnit(Unit u)
    {
        file = u.File;
        line = 0;
        current = null;
        Guard(() => pack = FindPack(u.Pack));
        pack.State = u.State;
        if (u.Items[0].Kind != ItemKind.Define)
        {
            addr = (addr + pack.Alignment - 1) / pack.Alignment * pack.Alignment;
            // Where instructions have 2 bytes, some count from the last multiple of 4.
            if (pack.Alignment == 2 && (addr & 3) != u.Place) addr += 2;
        }
        for (; line < u.Items.Count; line++)
        {
            var i = u.Items[line];
            place = 0;
            SkipResources();
            Guard(() =>
            {
                switch (i.Kind)
                {
                    case ItemKind.Bytes: Data(i.Data); break;
                    case ItemKind.Label: AddLabel(i.Text, addr); break;
                    case ItemKind.Define: AddFixed(i.Text, BitConverter.ToInt32(i.Data)); break;
                    case ItemKind.Instruction: Emit(i.Text); break;
                    case ItemKind.Statement: Statement(i.Text); break;
                    case ItemKind.Generate: Generate(i.Text, i.Arguments); break;
                    default: throw new SourceError("This library needs a newer AsmBuilder");
                }
            });
        }
        line = 0;
    }
}
