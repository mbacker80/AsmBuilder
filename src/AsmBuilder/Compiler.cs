using System.Globalization;
using System.Text;

namespace AsmBuilder;

public sealed partial class Compiler(PackSet packs) : ICode
{
    private readonly record struct Scope(SourceFile File, int First, int Last, string Leave);
    private readonly record struct Footer(string Code, string Label, LanguagePack Pack);

    private const int MaxPasses = 40;

    public Dictionary<string, int> Labels = new();
    public readonly List<Emitted> Output = new();
    public readonly List<Resource> Resources = new();
    public readonly List<string> Warnings = new();
    public uint? Entry;
    public LanguagePack Start;          // the processor every file starts with
    public Action<string> Log = _ => { };

    private readonly Dictionary<string, Function> functions = new();
    private readonly List<Scope> scopes = new();
    private readonly List<Footer> footers = new();
    private readonly Dictionary<string, byte[]> resourceData = new();
    private readonly Dictionary<(LanguagePack, string), byte[]> encoded = new();

    private Dictionary<string, int> before = new();     // the labels of the last pass
    private readonly HashSet<(SourceFile, int, int)> far = new();
    private bool final;
    private bool guessed;           // the statement used a label that is not known yet

    private SourceFile file;
    private int line;
    private int place;              // counts the Reaches questions of a line
    private int addr;
    private LanguagePack pack;
    private Function current;
    private string pendingLabel;
    private string resourcePath;
    private int unique;
    private string previous;
    private uint previousEnd;

    public void Compile(IReadOnlyList<SourceFile> files)
    {
        // Functions and externs are known everywhere, whatever the file order.
        foreach (var f in files) ScanFunctions(f);
        ImportCalls(files);

        for (int pass = 1; ; pass++)
        {
            Pass(files);
            if (ImportMissing())
            {
                before = new(); far.Clear();
                pass = 0;
                final = false;
                continue;
            }
            bool same = before.Count == Labels.Count && before.All(l => Labels.TryGetValue(l.Key, out int v) && v == l.Value);
            if (final && same) break;
            if (pass >= MaxPasses) throw new CompileError("addresses", "The labels do not settle: something changes its size with its own address");
            final = same;
            before = Labels;
        }
        Check();
    }

    private void Pass(IReadOnlyList<SourceFile> files)
    {
        Labels = new();
        Output.Clear(); Resources.Clear(); Warnings.Clear(); footers.Clear();
        Entry = null;
        pendingLabel = previous = null;
        resourcePath = "";
        addr = unique = 0;
        packs.Reset();

        missing.Clear();
        units.Clear();
        unit = null;
        foreach (var f in files) CompileFile(f, Start);
        foreach (var u in imported) CompileUnit(u);
        while (footers.Count > 0)
        {
            var text = new StringBuilder();
            LanguagePack first = footers[0].Pack, mode = first;
            bool aligned = false;
            foreach (var f in footers)
            {
                // An alignment belongs to what comes behind it.
                if (MakeLibrary && !aligned) text.Append(UnitStart).Append('\n');
                aligned = f.Code.StartsWith("memalign");
                if (f.Pack != mode) text.Append("processor ").Append(f.Pack.Name).Append('\n');
                mode = f.Pack;
                if (f.Label != "") text.Append(f.Label).Append(":\n");
                text.Append(f.Code).Append('\n');
            }
            footers.Clear();
            unit = null;
            CompileFile(new SourceFile("(strings and allocations)", text.ToString()), first);
        }
    }

    private void ScanFunctions(SourceFile f)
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
                string word = sp[0].ToLowerInvariant();
                ScanProcessor(sp);
                if (word == "fnc" || word == "extern")
                {
                    string name = word == "fnc" ? sp[1] : sp[2];
                    if (functions.ContainsKey(name)) throw Error("Function '" + name + "' has already been defined");
                    var fn = new Function { Name = name };
                    string[] saved = Split("");
                    if (word == "fnc") { string[] parts = (text + "\\").Split('\\'); sp = Tokens(parts[0]); saved = Tokens(parts[1]); }
                    Guard(() =>
                    {
                        ReadArguments(sp, word == "fnc" ? 2 : 3, fn);
                        for (int i = 0; saved[i] != ""; i++)
                            if (saved[i].Equals("-none", StringComparison.OrdinalIgnoreCase)) fn.Bare = true;
                            else fn.Saved.AddRange(pack.SavedRegisters(saved[i].ToLowerInvariant()));
                    });
                    functions.Add(name, fn);
                }
            }
            if (text.StartsWith("*/") || comment && text.EndsWith("*/")) comment = false;
        }
    }

    // For what reads the sources before they are compiled: the processor of the line. One with braces ends with them.
    private readonly Stack<(int Close, LanguagePack Before)> scanned = new();

    private void ScanProcessor(string[] sp)
    {
        while (scanned.Count > 0 && line >= scanned.Peek().Close) pack = scanned.Pop().Before;
        if (sp[0].ToLowerInvariant() is not ("processor" or ".processor")) return;
        int open = NextLine(line);
        if (Line(open) == "{") scanned.Push((Closing(open, "Processor"), pack));
        pack = FindPack(sp[1]);
    }

    private LanguagePack FindPack(string name) =>
        packs.Find(name) ?? throw Error($"There is no language pack for '{name}'. Installed: {string.Join(", ", packs.All.Select(p => p.Name))}");

    private void CompileFile(SourceFile f, LanguagePack start)
    {
        file = f;
        f.Restart();
        pack = start;
        current = null;
        if (f.Name[0] != '(') unit = null;
        scopes.Clear();
        bool comment = false;
        for (line = 0; line < f.Lines.Length; line++)
        {
            SkipResources();
            string text = f.Lines[line];
            if (text.StartsWith("/*")) comment = true;
            if (!comment && text != "" && !text.StartsWith("//"))
            {
                string leave = pendingLabel;
                pendingLabel = null;
                place = 0;
                Guard(() => Statement(text));
                if (leave != null) AddLabel(leave, addr);
            }
            if (text.StartsWith("*/") || comment && text.EndsWith("*/")) comment = false;
        }
        line = Math.Min(line, f.Lines.Length - 1);
        if (comment) throw Error("Comment is never closed");
    }

    // What a pack finds wrong has no file and line yet.
    private void Guard(Action action)
    {
        try { action(); }
        catch (SourceError e) { throw Error(e.Message); }
    }

    private void SkipResources()
    {
        foreach (var r in Resources)
            if ((uint)addr == r.Offset && r.Data.Length > 0)
                addr = (addr + r.Data.Length + 4 + 3) & ~3;
    }

    private void Statement(string text)
    {
        string parsed = Parse(text);
        if (parsed == "") throw Error("No significant data");
        string[] sp = Split(parsed);

        switch (sp[0].ToLowerInvariant())
        {
            case "processor": case ".processor":
            {
                // With braces for what is in them, else from here on.
                int open = NextLine(line);
                if (Line(open) == "{")
                {
                    int close = Closing(open, "Processor");
                    file.Lines[open] = "";
                    file.Lines[close] = "endprocessor " + pack.Name;
                }
                SwitchTo(FindPack(sp[1]));
                break;
            }
            case "endprocessor": SwitchTo(FindPack(sp[1])); break;
            case UnitStart:
                unit = null;
                break;
            case "elf.entry":
                NotInLibrary();
                Entry = sp[1].StartsWith(':') ? Lookup(sp[1]) : Value(sp[1]);
                break;
            case "resource.path":
                resourcePath = Quoted(text);
                break;
            case "resource": ResourceStatement(text, sp); break;
            case "alloc":
                if (sp[1] == "" || sp[2] == "") throw Error("alloc needs a name and a size");
                footers.Add(new Footer("addradd " + sp[2], sp[1], pack));
                break;
            case "malloc":
            {
                if (sp[2] == "") throw Error("malloc needs a register and a size");
                string name = Unique("malloc");
                footers.Add(new Footer("memalign quad", "", pack));
                footers.Add(new Footer("addradd " + sp[2], name, pack));
                Generate("load", Reg(sp[1]), ":" + name, "wide");
                break;
            }
            case "memalign":
            {
                int size = sp[1].ToLowerInvariant() switch
                {
                    "double" => 8,
                    "quad" => 16,
                    _ => (int)Value(sp[1])
                };
                if (size < pack.Alignment || (size & (size - 1)) != 0) throw Error("memalign takes double, quad or a power of two");
                addr = (addr + size - 1) & -size;
                Record(ItemKind.Statement, "memalign " + size);
                break;
            }
            case "import": case "include":
                break;      // collected by ImportCalls()
            case "hook":
                NotInLibrary();
                HookStatement(sp);
                break;
            case "code":
                NotInLibrary();
                if (!IsHex8(sp[1]) || !IsHex8(sp[2])) throw Error("code takes two 8 digit hex values");
                RawCode(sp[1], sp[2]);
                break;
            case "address":
                if (MakeLibrary) { Warn("address means nothing in a library: the program that imports from it places the code"); break; }
                addr = (int)Value(sp[1]);
                if ((uint)addr % pack.Alignment != 0) throw Error("Address is not aligned");
                break;
            case "addradd":
                addr += Number(sp[1]) / pack.Alignment * pack.Alignment + pack.Alignment;
                Record(ItemKind.Statement, parsed);
                break;
            case "define":
                AddFixed(sp[1].Replace(":", ""), (int)Value(sp[2]));
                break;
            case "hexcode":
                WithAddress(parsed, () => Word(sp[1].StartsWith(':') ? Lookup(sp[1]) / (uint)pack.Unit : Value(sp[1])));
                break;
            case "hexfloat":
                WithAddress(parsed, () => Data(LanguagePack.Bytes(sp[1].StartsWith(':') ? Lookup(sp[1])
                    : BitConverter.SingleToUInt32Bits(sp[1].StartsWith('$') ? Number(sp[1]) : float.TryParse(sp[1], CultureInfo.InvariantCulture, out float real) ? real
                    : throw Error("Not a number: " + sp[1])), 4, pack.BigEndian)));
                break;
            case ".byte": WithAddress(parsed, () => DataList(text, 1)); break;
            case ".half": WithAddress(parsed, () => DataList(text, 2)); break;
            case ".word": WithAddress(parsed, () => DataList(text, 4)); break;
            case "string":
                if (sp[1] == "" || !sp[2].StartsWith('"')) throw Error("string needs a name and a \"value\"");
                Quoted(text);
                footers.Add(new Footer("print " + text.Substring(text.IndexOf('"')), sp[1], pack));
                break;
            case "print":
                if (!sp[1].StartsWith('"')) throw Error("Strings must start with a \"");
                Padded(Escaped(text));
                break;
            case "setreg":
            {
                string register = Reg(sp[1]);
                if (!sp[2].StartsWith(':') && (uint)Number(sp[2]) != Value(sp[2]) && pack.Bits(register) > 16)
                    Warn($"{sp[2]} loads as {Number(sp[2]):X8}; write it in decimal, or use define, for {Value(sp[2]):X8}");
                Generate("load", register, sp[2].StartsWith(':') ? sp[2] : Number(sp[2]).ToString(), "wide");
                break;
            }
            case "setfpr": case "setfloat":
                Generate("float", pack.FloatRegister(sp[1]) ?? throw Error("Bad argument: " + sp[1]),
                    sp[2].StartsWith(':') ? sp[2] : Number(sp[2]).ToString(), sp[0].Equals("setfloat", StringComparison.OrdinalIgnoreCase) ? "convert" : "");
                break;
            case "padding":
                Padded(new byte[Math.Max(0, Number(sp[1]) / pack.Alignment * pack.Alignment)]);
                break;
            case "goto":
                if (sp[1].StartsWith(':')) Generate("jump", sp[1].Substring(1));
                else if (sp[1] == "") throw Error("goto needs a label or an address");
                else
                {
                    // An address without a name: as if it had one.
                    string name = Unique("goto");
                    AddFixed(name, (int)Value(sp[1]));
                    Generate("jumpto", Labels[name].ToString(), name);
                }
                break;
            case "call":
                if (!functions.ContainsKey(sp[1]) && !pack.BareWords && pack.Knows("call")) { PlainLine(text, parsed, sp); break; }
                CallStatement(sp);
                break;
            case "fnc": FunctionStatement(sp); break;
            case "return": ReturnStatement(sp); break;
            case "endfunc":
                AddLabel(ExitLabel(current), addr);
                Generate("leave", current.Name);
                current = null;
                unit = null;
                break;
            case "extern":
                if (sp[1].StartsWith(':')) throw Error("External functions must have a static address");
                if (sp[1].Equals("%thisaddr", StringComparison.OrdinalIgnoreCase)) AddLabel(sp[2], addr);
                else AddFixed(sp[2], (int)Value(sp[1]));
                break;
            case "}": case "{":
                throw Error("Unexpected brace");
            case "else":
                throw Error("ELSE without a matching IF");
            case "break": BreakStatement(text, parsed, sp); break;
            case "for": ForStatement(sp); break;
            case "forloopbranch": EndFor(sp); break;
            case "while": WhileStatement(sp); break;
            case "endwhile":
                Generate("jump", sp[1]);
                AddLabel(sp[2], addr);
                break;
            case "__ifelse%":
                Generate("jump", sp[1]);
                AddLabel(sp[2], addr);
                pendingLabel = sp[1];
                break;
            case "if": IfStatement(sp); break;
            case "switch": SwitchStatement(sp); break;
            default: PlainLine(text, parsed, sp); break;
        }
    }

    private void SwitchTo(LanguagePack other)
    {
        if (other == pack) return;
        if (MakeLibrary && current != null) throw Error("A function of a library is for one processor");
        unit = null;
        pack = other;
    }

    private void PlainLine(string text, string parsed, string[] sp)
    {
        if (sp[0].EndsWith(':'))
        {
            if (sp[0] == ":" || sp[1] != "") throw Error("Bad label definition");
            AddLabel(sp[0].Substring(0, sp[0].Length - 1), addr);
            return;
        }
        if (sp[0] != "0" && sp[1] is "=" or "+=" or "-=" or "++" or "--" or "<<" or ">>" or "<<<" or ">>>" or "<<32" or ">>32" && pack.Register(sp[0]) is { } register)
        {
            var (op, value) = Operator(sp, 1);
            if (op == "=") Generate("assign", register, Text(value));
            else Generate("math", register, op, Text(value));
            return;
        }
        if (IsHex8(sp[0]) && IsHex8(sp[1]) && sp[2] == "")
        {
            NotInLibrary();
            RawCode(sp[0], sp[1]);
            return;
        }
        Emit(pack.BareWords ? parsed : Written(text));
    }

    // The operator and value of "a0 += 4" from its operator on.
    private (string Op, Operand Value) Operator(string[] sp, int at)
    {
        if (sp[at] is "++" or "--") return (sp[at] == "++" ? "+=" : "-=", Operand.Number(1));
        if (sp[at + 1] == "") throw Error("Incomplete statement");
        return (sp[at], Arg(sp[at + 1]));
    }

    // An instruction for an assembler that reads its own syntax: only the comment goes, and blanks that line it up.
    private static string Written(string text)
    {
        char quote = '\0';
        var kept = new StringBuilder(text.Length);
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i] == '\t' ? ' ' : text[i];
            if (quote != '\0') { if (c == quote) quote = '\0'; }
            else if (c == '"') quote = c;
            else if (c == ';' || c == '/' && i + 1 < text.Length && text[i + 1] == '/') break;
            else if (c == ' ' && (kept.Length == 0 || kept[^1] == ' ')) continue;
            kept.Append(c);
        }
        return Dollars(kept.ToString()).Trim();
    }

    internal byte[] Try(LanguagePack with, string text, uint at, Dictionary<string, int> labels)
    {
        file ??= new SourceFile("(one)", "");
        (pack, Labels, final, line, place) = (with, labels, true, 0, 0);
        far.Clear();
        try
        {
            text = with.BareWords ? Parse(text) : Written(text);
            if (text.Contains(':')) text = WithLabels(text, at, false);
            return Encode(with.Prepare(text));
        }
        catch (Exception e) when (e is SourceError or CompileError) { return null; }
    }

    internal int Again(SourceFile source)
    {
        (final, Labels) = (false, new());
        before = new();
        far.Clear();
        try { Compile([source]); return -1; }
        catch (CompileError) { return line; }
    }

    private void ResourceStatement(string text, string[] sp)
    {
        string path = Quoted(text);
        if (path == "") throw Error("Resources must have a valid file path");
        if (sp[2] == "" || sp[2].StartsWith('"')) throw Error("Resource must be given a name for usage");
        string where = sp[1].ToLowerInvariant();
        if (where == "%append")
        {
            footers.Add(new Footer("memalign quad", "", pack));
            footers.Add(new Footer($"resource %here {sp[2]} \"{path}\"", "", pack));
            return;
        }
        string full = Path.Combine(resourcePath, path);
        if (!resourceData.TryGetValue(full, out byte[] data))
        {
            try { data = resourceData[full] = File.ReadAllBytes(full); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { throw Error("Cannot read resource: " + e.Message); }
        }

        uint offset;
        if (where[0] != '%') NotInLibrary();
        if (where == "%here")
        {
            addr = (addr + 15) & ~15;
            offset = (uint)addr;
            addr = (addr + data.Length + 4 + 3) & ~3;
        }
        else if (where == "%next")   // packed: 16 byte aligned, with nothing after the data
        {
            addr = (addr + 15) & ~15;
            offset = (uint)addr;
            addr = (addr + data.Length + 15) & ~15;
        }
        else
        {
            if (where.StartsWith(':')) throw Error("Dynamic resource placement not supported yet");
            offset = Value(sp[1]);
        }
        Resources.Add(new Resource { Offset = offset, Data = data });
        Record(ItemKind.Statement, "memalign 16");
        AddLabel(sp[2], (int)offset);
        Record(ItemKind.Bytes, null, data);
        AddLabel(sp[2] + ".end", (int)offset + data.Length);
        Record(ItemKind.Bytes, null, new byte[Math.Max(0, addr - (int)offset - data.Length)]);
        AddFixed(sp[2] + ".size", data.Length);
        if (final) Log($"Resource '{path}' at {offset:X8}, {data.Length} bytes");
    }

    private void HookStatement(string[] sp)
    {
        // hook %me $00100000 -j | hook label $00100000 -jal | hook label $00100000 -pointer
        uint target = Value(sp[2]);
        string kind = sp[3].ToLowerInvariant();
        string name = sp[1].TrimStart(':');
        if (name.Equals("%me", StringComparison.OrdinalIgnoreCase))
        {
            name = Unique("hook");
            AddLabel(name, addr);
        }
        if (kind == "-pointer") Put(target, Sized(Lookup(name) / (uint)pack.Unit), false, true);
        else Instruction(pack.Hook(name, kind == "-jal"), target, true);
    }

    private void RawCode(string address, string value) =>
        Put(Convert.ToUInt32(address, 16) & 0x0FFFFFFF, LanguagePack.Bytes(Convert.ToUInt32(value, 16), 4, pack.BigEndian), false, true);

    private void CallStatement(string[] sp)
    {
        if (!functions.TryGetValue(sp[1], out var fn)) throw Error("Function '" + sp[1] + "' has not been declared");
        int given = 0;
        while (sp[2 + given] != "") given++;
        if (given != fn.Arguments.Count)
            throw Error($"Wrong number of arguments for '{fn.Name}': {given} given, {fn.Arguments.Count} declared");

        var arguments = new Operand[given];
        for (int i = 0; i < given; i++)
        {
            string arg = sp[2 + i];
            if (fn.IsFloat[i]) { arguments[i] = Operand.Register(pack.FloatRegister(arg) ?? throw Error("Invalid input argument type: " + arg)); continue; }
            if (pack.Register(arg) == null && !arg.StartsWith(':') && !IsNumber(arg)) throw Error("Invalid input argument type: " + arg);
            arguments[i] = Arg(arg);
            if (!arguments[i].IsRegister) continue;
            for (int k = 0; k < i; k++)
                if (!fn.IsFloat[k] && pack.Overlaps(fn.Arguments[k], arguments[i].Text) && !(arguments[k].IsRegister && pack.Overlaps(arguments[k].Text, fn.Arguments[k])))
                    Warn($"{arg} was already overwritten by argument {k + 1} of '{fn.Name}'");
        }
        Generate("call", [fn.Name, .. arguments.Select(Text)]);
    }

    private void ReadArguments(string[] sp, int start, Function fn)
    {
        for (int i = start; sp[i] != ""; i += 2)
        {
            string type = sp[i].ToLowerInvariant();
            if (type == "void") { i--; continue; }
            char kind = pack.ArgumentType(type);
            if (kind == '\0') throw Error("Register type was not defined; EX: fnc myFunc(REG a0, REG a1)");
            fn.Arguments.Add((kind == 'f' ? pack.FloatRegister(sp[i + 1]) : pack.Register(sp[i + 1])) ?? throw Error("Register type is different from declaration"));
            fn.IsFloat.Add(kind == 'f');
        }
    }

    private void FunctionStatement(string[] sp)
    {
        if (current != null) throw Error("Functions cannot be declared inside another function");
        int open = NextLine(line);
        if (Line(open) != "{") throw Error("Function declaration must be followed by open brace '{'");
        int close = Closing(open, "Function");
        file.Lines[open] = "";
        file.Lines[close] = "endfunc";
        current = functions[sp[1]];
        unit = null;
        AddLabel(current.Name, addr);
        Generate("enter", current.Name);
    }

    private static string ExitLabel(Function fn) => "%exit%" + fn.Name;

    private void ReturnStatement(string[] sp)
    {
        if (current == null) throw Error("Cannot return from undeclared function");
        Generate("return", sp[1] == "" ? "" : Text(Arg(sp[1])), ExitLabel(current));
    }

    private void BreakStatement(string text, string parsed, string[] sp)
    {
        var inside = scopes.Where(s => s.File == file && line > s.First && line < s.Last).OrderByDescending(s => s.First).ToList();
        if (inside.Count == 0) { PlainLine(text, parsed, sp); return; }
        int depth = sp[1] == "" ? 0 : Number(sp[1]);
        if (depth < 0 || depth >= inside.Count) throw Error($"Break ({depth}) out of range, {inside.Count - 1} max value");
        Generate("jump", inside[depth].Leave);
    }

    private void ForStatement(string[] sp)
    {
        // for (a0 = 0; a0 < 10; a0++)
        int open = NextLine(line);
        if (Line(open) != "{") throw Error("FOR loop declared without opening brace '{'");
        int close = Closing(open, "FOR loop");
        string top = Unique("for.top"), leave = Unique("for.leave");
        if (pack.Register(sp[1]) is not { } counter || sp[2] != "=") throw Error("Bad FOR loop initialize statement");
        if (pack.Register(sp[4]) == null) throw Error("FOR loops require a register for the conditional statement");
        Generate("load", counter, Text(Arg(sp[3])), "");

        file.Lines[open] = "";
        file.Lines[close] = $"forloopbranch {top} {leave} {sp[7]} {sp[8]} {sp[9]}";
        scopes.Add(new Scope(file, open, close, leave));
        AddLabel(top, addr);
        Condition(sp[4], sp[5], sp[6], leave, false);
        Generate("settle");
    }

    private void EndFor(string[] sp)
    {
        string register = "", op = "";
        Operand value = Operand.Number(0);
        if (sp[3] != "")
        {
            register = pack.Register(sp[3]) ?? throw Error("FOR loops require a register for the increment statement");
            (op, value) = Operator(sp, 4);
        }
        Generate("loop", sp[1], register, op, Text(value));
        AddLabel(sp[2], addr);
    }

    private void WhileStatement(string[] sp)
    {
        int open = NextLine(line);
        if (Line(open) != "{") throw Error("WHILE declared without opening brace '{'");
        int close = Closing(open, "WHILE");
        string top = Unique("while.top"), leave = Unique("while.leave");
        file.Lines[open] = "";
        file.Lines[close] = $"endwhile {top} {leave}";
        scopes.Add(new Scope(file, open, close, leave));
        AddLabel(top, addr);
        if (sp[1] == "1" && sp[2] == "") return;
        OneCondition(sp, 1, leave, false);
        Generate("settle");
    }

    private void IfStatement(string[] sp)
    {
        int open = NextLine(line);
        if (Line(open) != "{") { SingleIf(sp, open); return; }

        int close = Closing(open, "IF");
        var others = new List<(int At, int Open, int Close)>();
        int last = close, elseAt = -1, elseOpen = -1, elseClose = -1;
        while (true)
        {
            int next = NextLine(last);
            string[] word = next < file.Lines.Length ? Tokens(file.Lines[next].ToLowerInvariant()) : Split("");
            if (word[0] != "else") break;
            int brace = NextLine(next);
            if (Line(brace) != "{") throw Error("ELSE declared without opening brace '{'");
            int end = Closing(brace, "ELSE");
            if (word[1] == "if") { others.Add((next, brace, end)); last = end; continue; }
            (elseAt, elseOpen, elseClose) = (next, brace, end);
            break;
        }

        string leave = Unique("if.leave"), other = Unique("if.else");
        string failed = elseAt < 0 ? leave : other;
        int finish = elseAt >= 0 ? elseClose : others.Count > 0 ? others[^1].Close : close;

        if (others.Count == 0)
        {
            OneCondition(sp, 1, failed, false);
            Generate("settle");
            file.Lines[open] = "";
        }
        else
        {
            string enter = Unique("if.enter");
            OneCondition(sp, 1, enter, true);
            foreach (var o in others)
            {
                string label = Unique("if.enter");
                OneCondition(Tokens(file.Lines[o.At]), 2, label, true);
                file.Lines[o.At] = "goto :" + leave;
                file.Lines[o.Open] = label + ":";
                file.Lines[o.Close] = "";
            }
            Generate("settle");
            Generate("jump", failed);
            AddLabel(enter, addr);
            file.Lines[open] = "";
        }
        file.Lines[close] = "";
        if (elseAt >= 0)
        {
            file.Lines[elseAt] = "goto :" + leave;
            file.Lines[elseOpen] = other + ":";
        }
        file.Lines[finish] = leave + ":";
    }

    private void SingleIf(string[] sp, int body)
    {
        string first = Tokens(Line(body).ToLowerInvariant())[0];
        if (first is "" or "if" or "fnc" or "for" or "while" or "switch" or "processor" or ".processor")
            throw Error("Single IF statements cannot be followed by '" + first + "'; use braces");
        string leave = Unique("if.leave"), other = Unique("if.else");
        int elseAt = NextLine(body);
        bool hasElse = Line(elseAt).Equals("else", StringComparison.OrdinalIgnoreCase);
        OneCondition(sp, 1, hasElse ? other : leave, false);
        Generate("settle");
        if (hasElse)
        {
            string word = Tokens(Line(NextLine(elseAt)).ToLowerInvariant())[0];
            if (word is "" or "{" or "if" or "fnc" or "for" or "while" or "switch" or "processor" or ".processor")
                throw Error("Single ELSE statements cannot be followed by '" + word + "'");
            file.Lines[elseAt] = "__ifelse% " + leave + " " + other;
        }
        else pendingLabel = leave;
    }

    private void SwitchStatement(string[] sp)
    {
        string register = pack.Register(sp[1]) ?? throw Error("SWITCH statements require a single register");
        int open = NextLine(line);
        if (Line(open) != "{") throw Error("SWITCH statements must be followed by opening brace '{'");
        int close = Closing(open, "SWITCH");
        string leave = Unique("switch.leave"), fallback = null;
        var cases = new List<(string Value, string Label)>();
        file.Lines[open] = "";
        for (int i = NextLine(open); i < close; i = NextLine(i))
        {
            string[] word = Tokens(file.Lines[i]);
            string kind = word[0].ToLowerInvariant();
            if (kind != "case" && kind != "default") throw Error("Only CASE and DEFAULT may appear directly inside SWITCH", i);
            int brace = NextLine(i);
            if (Line(brace) != "{") throw Error("All case declarations must be followed by opening brace '{'", i);
            int end = Closing(brace, "Case");
            string label = Unique("switch.case");
            if (kind == "default") fallback = label;
            else if (word[1] == "") throw Error("Cases need a value", i);
            else cases.Add((word[1], label));
            file.Lines[i] = "";
            file.Lines[brace] = label + ":";
            file.Lines[end] = "goto :" + leave;
            i = end;
        }
        file.Lines[close] = leave + ":";
        scopes.Add(new Scope(file, open, close, leave));

        foreach (var c in cases) Generate("case", register, Text(Arg(c.Value)), c.Label);
        Generate("settle");
        Generate("jump", fallback ?? leave);
    }

    private void OneCondition(string[] sp, int at, string label, bool onTrue)
    {
        // A constant is compared like any other value where a register is always zero, and is known elsewhere.
        if (sp[at + 1] == "" && pack.Register(sp[at]) == null && (sp[at].StartsWith(':') || IsNumber(sp[at])))
        {
            if (pack.Zero.IsRegister) Compare(pack.Zero.Text, "!=", Arg(sp[at]), label, onTrue);
            else if (((sp[at].StartsWith(':') ? Lookup(sp[at]) : (uint)Number(sp[at])) != 0) == onTrue) Generate("jump", label);
        }
        else if (sp[at + 1] == "") Compare(Reg(sp[at]), "!=", pack.Zero, label, onTrue);
        else Condition(sp[at], sp[at + 1], sp[at + 2], label, onTrue);
    }

    private void Condition(string a, string op, string b, string label, bool onTrue)
    {
        if (op == "<>") throw Error("Use != instead of <>");
        if (op is not ("==" or "!=" or "<" or "<=" or ">" or ">=")) throw Error("Conditions only support ==, !=, >, >=, <, <=");
        if (pack.Register(a) == null)
        {
            if (pack.Register(b) == null) throw Error("Conditions require at least 1 register");
            (a, b, op) = (b, a, LanguagePack.Swapped(op));
        }
        Compare(pack.Register(a), op, Arg(b), label, onTrue);
    }

    private void Compare(string a, string op, Operand b, string label, bool onTrue) =>
        Generate("branch", a, onTrue ? op : LanguagePack.Opposite(op), Text(b), label);

    public uint Address => (uint)addr;
    public string Previous { get { placed = true; return previousEnd == (uint)addr ? previous : null; } }
    void ICode.Label(string name) => AddLabel(name, addr);
    public string Unique(string kind) => "%" + kind + "%" + unique++;
    public void Warn(string message) { if (final) Warnings.Add($"{file.Name}({line + 1}): {message}"); }

    public bool Reaches(string label, long least, long most)
    {
        guessed = false;
        placed = true;
        return Near((int)Lookup(label), (uint)addr, least, most);
    }

    private bool Near(int target, uint from, long least, long most)
    {
        var here = (file, line, place++);
        if (file.Name[0] == '(') here.file = null;     // made anew in each pass
        if (far.Contains(here)) return false;
        long distance = (int)((uint)target - from);
        if (distance >= least && distance <= most) return true;
        if (!guessed) far.Add(here);
        guessed = false;
        return false;
    }

    public void Emit(string instruction) => Instruction(instruction, (uint)addr, false);

    private void Instruction(string text, uint at, bool patch)
    {
        if (at % pack.Alignment != 0) throw Error($"Instructions must be at a multiple of {pack.Alignment}; use memalign");
        guessed = false;
        text = pack.Named(text);
        bool named = text.Contains(':');
        string ready = named ? WithLabels(text, at, patch) : text;
        bool unsure = guessed || named && !final;
        guessed = false;
        string state = pack.State;
        ready = pack.Prepare(ready);

        byte[] data = Encode(ready);
        if (data == null && unsure) data = new byte[pack.Alignment];
        if (data == null)
        {
            string mnemonic = text.Split(' ')[0];
            throw Error(pack.Knows(mnemonic) ? "Bad arguments: " + ready : $"Unknown {pack.Name} instruction: {mnemonic}");
        }
        if (!patch)
        {
            if (named || pack.State != state) Record(ItemKind.Instruction, text);
            else Record(ItemKind.Bytes, null, data);
        }
        Put(at, data, true, patch);
        if (!patch) (previous, previousEnd) = (named ? text : null, (uint)addr);
    }

    private byte[] Encode(string text)
    {
        if (encoded.TryGetValue((pack, text), out byte[] data)) return data;
        try { data = pack.Encode(text); }
        catch (Exception e) when (e is FormatException or OverflowException or ArgumentException or IndexOutOfRangeException) { data = null; }
        return encoded[(pack, text)] = data;
    }

    // Labels become numbers: :label, :label+$10, :label-4, and in assembly with a syntax of its own also
    // <:label, >:label and ^:label for its low, high and bank byte.
    private string WithLabels(string text, uint at, bool patch)
    {
        int space = text.IndexOf(' ');
        if (space < 0) return text;
        string mnemonic = text.Substring(0, space).ToLowerInvariant();
        var done = new StringBuilder(text, 0, space + 1, text.Length + 16);
        for (int i = space + 1; i < text.Length; i++)
        {
            if (text[i] == ':' && FarName(text, i)) done.Append(':');
            else if (text[i] != ':' || i + 1 == text.Length || text[i + 1] == ' ' || char.IsAsciiLetterOrDigit(text[i - 1]) || text[i - 1] == '$') { done.Append(text[i]); continue; }
            int end = i + 1;
            while (end < text.Length && " ,()[]{}".IndexOf(text[end]) < 0) end++;
            int value = Find(text.Substring(i + 1, end - i - 1), out int used);
            end = i + 1 + used;
            int part = pack.BareWords ? -1 : "<>^".IndexOf(text[i - 1]);
            if (part >= 0)
            {
                done.Length--;
                done.Append('$').Append((value >> part * 8 & 0xFF).ToString("X2"));
            }
            else done.Append(pack.Number(new Symbol
            {
                Mnemonic = mnemonic, Value = pack.Unit == 1 ? value : value / pack.Unit, Address = at / (uint)pack.Unit, Final = final && !guessed, Patch = patch,
                Before = done.ToString(space + 1, done.Length - space - 1), After = text.Substring(end),
                Reaches = (least, most) => Near(value, at, least, most)
            }));
            i = end - 1;
        }
        return done.ToString();
    }

    // $0008:name, a label in a far address.
    private bool FarName(string text, int colon)
    {
        if (pack.BareWords || colon + 1 == text.Length || !(char.IsAsciiLetter(text[colon + 1]) || text[colon + 1] == '_')) return false;
        int from = colon;
        while (from > 0 && (char.IsAsciiLetterOrDigit(text[from - 1]) || text[from - 1] == '$')) from--;
        return IsNumber(text[from..colon]);
    }

    private void Put(uint at, byte[] data, bool code, bool patch)
    {
        Output.Add(new Emitted { Address = at, Data = data, Pack = pack, IsCode = code, Patch = patch, File = file, Line = line });
        if (!patch) addr += data.Length;
    }

    private void Data(byte[] data)
    {
        Record(ItemKind.Bytes, null, data);
        Put((uint)addr, data, false, false);
    }

    private byte[] Sized(uint value)
    {
        int bits = pack.WordBytes * 8;
        if (bits < 32 && final && value >> bits != 0 && (int)value < -(1 << bits - 1)) throw Error($"{value:X8} does not fit in {pack.WordBytes} bytes");
        if (bits < 32 && final && (int)value >= 1 << bits) throw Error($"{value:X8} does not fit in {pack.WordBytes} bytes");
        return LanguagePack.Bytes(value, pack.WordBytes, pack.BigEndian);
    }

    private void Word(uint value) => Data(Sized(value));

    // Data up to the next instruction address, in words where instructions are words.
    private void Padded(byte[] data)
    {
        int align = pack.Alignment, length = (data.Length + align - 1) / align * align;
        Array.Resize(ref data, length);
        if (align != 4) { if (length > 0) Data(data); return; }
        for (int i = 0; i < length; i += 4) Data(data[i..(i + 4)]);
    }

    private void DataList(string text, int size)
    {
        var bytes = new List<byte>();
        foreach (string item in Parse(text).Split(' ').Skip(1))
        {
            long value = item.StartsWith(':') ? Lookup(item) : item.StartsWith('-') ? (int)Value(item) : Value(item);
            if (size < 4 && final && (value >= 1L << size * 8 || value < -(1L << size * 8 - 1))) throw Error($"{item} does not fit in {size} byte{(size > 1 ? "s" : "")}");
            bytes.AddRange(LanguagePack.Bytes((ulong)value, size, pack.BigEndian));
        }
        if (bytes.Count == 0) throw Error("A value is needed");
        Data(bytes.ToArray());
    }

    private void AddLabel(string name, int value)
    {
        Name(name, value);
        Record(ItemKind.Label, name);
    }

    // A name for a number, which stays the same wherever the code around it goes.
    private void AddFixed(string name, int value)
    {
        Name(name, value);
        if (!MakeLibrary) return;
        var around = unit;
        unit = null;
        Record(ItemKind.Define, name, LanguagePack.Bytes((uint)value, 4));
        unit = around;
    }

    private void Name(string name, int value)
    {
        if (name == "") throw Error("Empty label name");
        if (!Labels.TryAdd(name, value)) throw Error("Duplicate label '" + name + "'");
    }

    public uint Lookup(string label)
    {
        placed = true;
        string name = label.TrimStart(':');
        int value = Find(name, out int used);
        return used == name.Length ? (uint)value : throw Error("Label not found: " + name);
    }

    private bool Known(string name, out int value) => Labels.TryGetValue(name, out value) || before.TryGetValue(name, out value);

    // The whole name, or a name with an offset behind it. "used" is what belongs to the label.
    private int Find(string text, out int used)
    {
        used = text.Length;
        if (Known(text, out int value)) return value;
        for (int cut = text.LastIndexOfAny(['+', '-']); cut > 0; cut = text.LastIndexOfAny(['+', '-'], cut - 1))
        {
            if (!Known(text.Substring(0, cut), out value)) continue;
            int end = cut + 1;
            while (end < text.Length && (char.IsAsciiHexDigit(text[end]) || text[end] == '$' && end == cut + 1)) end++;
            string offset = text.Substring(cut + 1, end - cut - 1);
            if (!IsNumber(offset)) { used = cut; return value; }        // :table+X
            used = end;
            return value + (text[cut] == '-' ? -Number(offset) : Number(offset));
        }
        if (final && !MakeLibrary) throw Error("Label not found: " + text + string.Concat(unread.Values.Select(e => $" ({e.Message})")));
        missing.Add((text, pack));
        guessed = true;
        return addr;
    }

    private string Line(int at) => at < file.Lines.Length ? file.Lines[at] : "";

    private int NextLine(int from)
    {
        bool comment = false;
        for (int i = from + 1; i < file.Lines.Length; i++)
        {
            string l = file.Lines[i];
            if (l.StartsWith("/*")) comment = true;
            if (!comment && l != "" && !l.StartsWith("//")) return i;
            if (l.StartsWith("*/") || comment && l.EndsWith("*/")) comment = false;
        }
        return file.Lines.Length;
    }

    private int Closing(int open, string what)
    {
        int depth = 0;
        for (int i = open; i < file.Lines.Length; i = NextLine(i))
        {
            if (file.Lines[i] == "{") depth++;
            if (file.Lines[i] == "}" && --depth == 0) return i;
        }
        throw Error(what + " declared without closing brace '}'");
    }

    private CompileError Error(string message, int at = -1)
    {
        if (at < 0) at = line;
        string text = at < file.Original.Length ? file.Original[at].Trim() : "";
        return new CompileError($"{file.Name}({at + 1})", message + "\n    " + text);
    }

    private void Warn(Emitted e, string message)
    {
        string text = e.Line < e.File.Original.Length ? e.File.Original[e.Line].Trim() : "";
        Warnings.Add($"{e.File.Name}({e.Line + 1}): {message}\n    {text}");
    }

    // 0x12 is $12. In vf20x it is no number.
    private static string Dollars(string text)
    {
        for (int at = text.IndexOf("0x", StringComparison.Ordinal); at >= 0; at = text.IndexOf("0x", at + 1, StringComparison.Ordinal))
            if (at == 0 || !char.IsAsciiLetterOrDigit(text[at - 1])) text = text.Remove(at, 2).Insert(at, "$");
        return text;
    }

    internal static string Parse(string text)
    {
        int comment = text.IndexOf("//", StringComparison.Ordinal);
        if (comment >= 0) text = text.Substring(0, comment);
        var sb = new StringBuilder(text);
        sb.Replace('\t', ' ').Replace(',', ' ').Replace(';', ' ').Replace("--", " --").Replace("++", " ++")
          .Replace('(', ' ').Replace(')', ' ');
        return string.Join(' ', Dollars(sb.ToString()).Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    internal static string[] Split(string parsed)
    {
        string[] sp = parsed.Split(' ');
        int used = sp.Length;
        Array.Resize(ref sp, used + 12);
        for (int i = used; i < sp.Length; i++) sp[i] = "";
        return sp;
    }

    internal static string[] Tokens(string text) => Split(Parse(text));

    private string Reg(string s) => pack.Register(s) ?? throw Error("Bad argument: " + (s == "" ? "a register is missing" : s));

    private Operand Arg(string s) =>
        pack.Register(s) is { } register ? Operand.Register(register)
        : s.StartsWith(':') ? new Operand(OperandKind.Label, s, 0)
        : Operand.Number(Number(s));

    private static bool IsHex8(string s) => s.Length == 8 && s.All(Uri.IsHexDigit);

    private static bool IsNumber(string s) =>
        s != "" && (s[0] == '$' ? s.Length > 1 && s.Skip(1).All(Uri.IsHexDigit) : s.TrimStart('-') is var d && d != "" && d.All(char.IsAsciiDigit));

    private uint Value(string s)
    {
        bool negative = s.StartsWith('-');
        if (negative) s = s.Substring(1);
        if (!IsNumber(s)) throw Error("Not a number: " + (s == "" ? "(missing)" : s));
        ulong v = s[0] == '$' ? Convert.ToUInt64(s.Substring(1), 16) : ulong.Parse(s);
        if (v > uint.MaxValue) throw Error("Number is larger than 32 bits: " + s);
        return negative ? (uint)-(long)v : (uint)v;
    }

    // Everywhere but in address, define, hexcode and elf.entry, a hex value of up to
    // four digits is a signed halfword: $fffb is -5.
    private int Number(string s)
    {
        uint v = Value(s);
        return s[0] == '$' && v is >= 0x8000 and <= 0xFFFF ? (short)v : (int)v;
    }

    private string Quoted(string text)
    {
        int a = text.IndexOf('"'), b = text.LastIndexOf('"');
        if (a < 0 || b == a) throw Error("Strings must start and end with a \"");
        return text.Substring(a + 1, b - a - 1);
    }

    private byte[] Escaped(string text)
    {
        var bytes = new List<byte>();
        int i = text.IndexOf('"') + 1;
        for (; i < text.Length && text[i] != '"'; i++)
        {
            if (text[i] == '\\' && i + 1 < text.Length)
            {
                if (text[i + 1] == '\'' && i + 2 < text.Length && text[i + 2] == '\'') { bytes.Add(0x22); i += 2; continue; }
                int at = "abfnrtv\\'\"0".IndexOf(text[i + 1]);
                if (at >= 0) { bytes.Add(new byte[] { 7, 8, 12, 10, 13, 9, 11, 0x5C, 0x27, 0x22, 0 }[at]); i++; continue; }
            }
            bytes.Add((byte)text[i]);
        }
        if (i >= text.Length) throw Error("Strings must end with a \"");
        bytes.Add(0);
        return bytes.ToArray();
    }
}
