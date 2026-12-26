using AsmBuilder;

const string Usage = """
    AsmBuilder - compiler and disassembler for CodeDesigner source (.cds), with a language pack for each processor
    usage: AsmBuilder [options] file.cds [more.cds ...]
           AsmBuilder -cdl library.cdl file.cds [more.cds ...]
           AsmBuilder -dis file [-cpu name] [-base addr] [-o file.cds]
           AsmBuilder -langs
           AsmBuilder -install pack.dll
           AsmBuilder -self-unpack [-at addr] -elf file file.cds [more.cds ...]
           AsmBuilder -self-unpack [-at addr] -elf file -pack program.elf
           AsmBuilder -pack file -elf file | -o file [-info file] [-at addr]
           AsmBuilder -unpack file -o file

      -cpu name      the processor that files start with (default r5900, or the only one there is); "processor name" in a source switches
      -o file        raw image
      -elf file      ELF executable
      -codes file    code lines (2aaaaaaa vvvvvvvv); printed when no output is named
      -map file      label addresses
      -base addr     first address of the raw image (default: lowest address used)
      -size n        exact size of the raw image; an error if the code does not fit
      -fill byte     value for unused bytes (default 0)
      -lib folder    where import looks for .cdl libraries (always also: lib, beside the compiler)
      -cdl file      compiles functions and data to a library, which other sources import
      -iop           the same as -cpu iop
      -strict        warnings are errors
      -q             only errors and warnings

      -dis file      the opposite: writes a raw image or an ELF file as source that compiles to the same bytes. With
                     -cpu, -base, and -o for the source, which is printed without it
      -entry addr    where code starts; there may be several (default: the ELF file's entry, or the first address).
                     addr:name when it is for another processor than -cpu says: $08000100:thumb
      -skip n        leaves out the first n bytes of a raw image; -size n reads only so many
      -follow        only what is reached from the entries is code, and all the rest data
      -comments      the address and bytes of each line behind it

      -langs         lists the language packs
      -install file  adds a language pack, or updates the one of the same file name
      -packs folder  another folder of language packs (default: packs, beside the compiler)

      -packed        with -elf: a compressed PS2 executable. A PS2 with the PX86 BIOS unpacks it when it starts
      -self-unpack   with -elf: a compressed PlayStation 2 executable with the code in it that unpacks and starts
                     it. It runs by itself, on any PlayStation 2. The program is compiled, or named by -pack
      -pack file     compresses this file instead of compiling. With -elf, a PS2 executable becomes one that the
                     PX86 BIOS unpacks, as -packed makes; with -self-unpack too, one that unpacks itself. With
                     -o, any file becomes compressed data ALONE: no unpacking code is in it
      -info file     with -pack and -o: the description goes to this file, and only the compressed data to the other
      -at addr       with -elf: where the compressed executable lies in memory (default: after the program).
                     With -pack and -o: the address that the description has for the file (default 0)
      -unpack file   the opposite of -pack with -o
    Numbers may be written 1234, $4D2 or 0x4D2. The files compile as one project.
    """;

string raw = null, elf = null, codes = null, map = null, pack = null, unpack = null, info = null, install = null, cpu = null, cdl = null, dis = null;
string packFolder = Path.Combine(AppContext.BaseDirectory, "packs");
uint? start = null, size = null, at = null, skip = null;
byte fill = 0;
bool strict = false, quiet = false, packed = false, selfUnpack = false, langs = false, follow = false, comments = false;
var paths = new List<string>();
var libraries = new List<string>();
var entries = new List<string>();

static uint Number(string s)
{
    s = s.ToLowerInvariant();
    if (s.StartsWith("0x")) return Convert.ToUInt32(s.Substring(2), 16);
    return s.StartsWith('$') ? Convert.ToUInt32(s.Substring(1), 16) : uint.Parse(s);
}

try
{
    for (int i = 0; i < args.Length; i++)
    {
        string Next() => ++i < args.Length ? args[i] : throw new CompileError(args[i - 1], "needs a value");
        switch (args[i])
        {
            case "-cpu": cpu = Next(); break;
            case "-o": raw = Next(); break;
            case "-elf": elf = Next(); break;
            case "-codes": codes = Next(); break;
            case "-map": map = Next(); break;
            case "-base": start = Number(Next()); break;
            case "-size": size = Number(Next()); break;
            case "-fill": fill = (byte)Number(Next()); break;
            case "-cdl": cdl = Next(); break;
            case "-dis": dis = Next(); break;
            case "-entry": entries.Add(Next()); break;
            case "-skip": skip = Number(Next()); break;
            case "-follow": follow = true; break;
            case "-comments": comments = true; break;
            case "-lib": libraries.Add(Next()); break;
            case "-iop": cpu = "iop"; break;
            case "-strict": strict = true; break;
            case "-q": quiet = true; break;
            case "-langs": langs = true; break;
            case "-install": install = Next(); break;
            case "-packs": packFolder = Next(); break;
            case "-packed": packed = true; break;
            case "-self-unpack": selfUnpack = true; break;
            case "-pack": pack = Next(); break;
            case "-info": info = Next(); break;
            case "-at": at = Number(Next()); break;
            case "-unpack": unpack = Next(); break;
            default:
                if (args[i].StartsWith('-')) throw new CompileError(args[i], "unknown option");
                paths.Add(args[i]);
                break;
        }
    }
    if (packed && selfUnpack) throw new CompileError("-packed", "The PX86 BIOS unpacks what -packed makes, and -self-unpack makes one that does it itself: use one of them");
    if (pack != null || unpack != null)
    {
        if (paths.Count > 0 || packed || (pack != null && unpack != null)) throw new CompileError(pack ?? unpack, "-pack and -unpack take one file and do not compile");
        if (unpack != null && (raw == null || elf != null || selfUnpack || at != null)) throw new CompileError("-unpack", "goes with -o only");
        if (selfUnpack && (elf == null || raw != null)) throw new CompileError("-self-unpack", "makes an executable: it needs -elf, and no -o");
        if (raw == null == (elf == null)) throw new CompileError(pack ?? unpack, "needs either -elf or -o");
        if (info != null && (pack == null || raw == null)) throw new CompileError("-info", "goes with -pack and -o");
        byte[] input = File.ReadAllBytes(pack ?? unpack), output;
        if (unpack != null) output = Compression.Unpack(input);
        else if (selfUnpack) output = Compression.SelfUnpacking(input, at, PackSet.Load(packFolder));
        else if (elf != null) output = Compression.Elf(input, at);
        else
        {
            var p = Compression.IsProgram(input) ? Compression.Program(input) : Compression.File(input, at ?? 0);
            if (info != null) File.WriteAllBytes(info, p.Info);
            output = info != null ? p.Blob : [.. p.Info, .. p.Blob];
        }
        File.WriteAllBytes(raw ?? elf, output);
        if (!quiet) Console.Error.WriteLine($"{input.Length} bytes to {output.Length}, {(input.Length == 0 ? 100 : 100.0 * output.Length / input.Length):0.0}%");
        return 0;
    }
    if (install != null)
    {
        // Only what loads and fits beside the others goes into the folder.
        string target = Path.Combine(packFolder, Path.GetFileName(install));
        if (!install.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) throw new CompileError(install, "a language pack is a .dll file");
        if (Path.GetFullPath(install).Equals(Path.GetFullPath(target), StringComparison.OrdinalIgnoreCase)) throw new CompileError(install, "is already in the packs folder");
        var with = new PackSet();
        if (Directory.Exists(packFolder))
            foreach (string other in Directory.GetFiles(packFolder, "*.dll").Where(f => !Path.GetFileName(f).Equals(Path.GetFileName(install), StringComparison.OrdinalIgnoreCase))) with.Add(other);
        with.Problems.Clear();
        int added = with.Add(install);
        if (with.Problems.Count > 0 || added == 0) throw new CompileError("-install", string.Join("; ", with.Problems));
        bool update = File.Exists(target);
        Directory.CreateDirectory(packFolder);
        File.Copy(install, target, true);
        Console.Error.WriteLine($"{(update ? "Updated" : "Added")} {string.Join(", ", with.All.TakeLast(added).Select(p => $"{p.Name} ({with.Versions[p]})"))}");
        return 0;
    }

    var packs = PackSet.Load(packFolder);
    foreach (string problem in packs.Problems) Console.Error.WriteLine("warning: " + problem);
    if (langs)
    {
        foreach (var p in packs.All.OrderBy(p => p.Name))
            Console.WriteLine($"{p.Name,-12} {string.Join(", ", p.Aliases),-28} {p.Description} [{packs.Versions[p]}]");
        return 0;
    }
    if (dis != null)
    {
        if (paths.Count > 0 || (elf ?? codes ?? map ?? cdl) != null || packed || selfUnpack) throw new CompileError("-dis", "takes one file and does not compile");
        byte[] input = File.ReadAllBytes(dis);
        LanguagePack Named(string name) => packs.Find(name) ?? throw new CompileError("-cpu", $"There is no language pack for '{name}'; -langs lists them");
        bool program = Disassembler.IsElf(input);
        var parts = new List<(uint, byte[])>();
        uint? entry = null;
        LanguagePack reads;
        if (program)
        {
            if ((start ?? skip ?? size) != null) throw new CompileError("-dis", "-base, -skip and -size are for raw images; an ELF file has its addresses");
            var file = Disassembler.ReadElf(input);
            (parts, entry) = (file.Parts, file.Entry);
            var fit = packs.All.FindAll(p => p.ElfMachine == file.Machine && p.BigEndian == file.Big);
            reads = cpu != null ? Named(cpu) : fit.Find(p => p.Name == "r5900") ?? (fit.Count == 1 ? fit[0] : null)
                ?? throw new CompileError("-dis", fit.Count == 0 ? "There is no language pack for this ELF file" : $"-cpu has to say which processor it is: {string.Join(", ", fit.Select(p => p.Name))}");
        }
        else
        {
            reads = cpu != null ? Named(cpu) : packs.Find("r5900") ?? (packs.All.Count == 1 ? packs.All[0] : null) ?? throw new CompileError("-dis", "-cpu has to say which processor it is");
            long from = skip ?? 0, length = size ?? input.Length - from;
            if (from + length > input.Length || length < 0) throw new CompileError("-dis", $"The file has only {input.Length} bytes");
            parts.Add((start ?? 0, input[(int)from..(int)(from + length)]));
        }
        var disassembler = new Disassembler(packs, reads) { FollowOnly = follow, Comments = comments, ElfEntry = entry };
        foreach (var (address, data) in parts) disassembler.Add(address, data);
        foreach (string e in entries)
        {
            string[] halves = e.Split(':');
            disassembler.Enter(Number(halves[0]), halves.Length > 1 ? Named(halves[1]) : reads);
        }
        if (entries.Count == 0 && entry is { } first) disassembler.Enter(first, reads);
        string name = Path.GetFileName(dis);
        disassembler.Title = $"{name}\nTo compile: AsmBuilder {(program ? "-elf" : $"-base ${parts[0].Item1:X8} -size {parts[0].Item2.Length} -o")} {name} {(raw == null ? "file.cds" : Path.GetFileName(raw))}";
        string source = disassembler.Write();
        if (raw != null) File.WriteAllText(raw, source); else Console.Write(source);
        if (!quiet) Console.Error.WriteLine($"{disassembler.Instructions} instructions{(disassembler.NotWritable == 0 ? "" : $", {disassembler.NotWritable} of them as data: no text assembles to the same bytes")}");
        return 0;
    }
    if (entries.Count > 0 || skip != null || follow || comments) throw new CompileError("options", "-entry, -skip, -follow and -comments go with -dis");
    if (info != null || (at != null && !packed && !selfUnpack) || ((packed || selfUnpack) && elf == null)) throw new CompileError("options", "-info needs -pack, -at needs -pack, -packed or -self-unpack, and -packed and -self-unpack need -elf");
    if (cdl != null && (raw ?? elf ?? codes ?? map) != null) throw new CompileError("-cdl", "a library has no addresses, so there is no other output with it");
    if (paths.Count == 0) { Console.Error.WriteLine(Usage); return 2; }

    var compiler = new Compiler(packs)
    {
        MakeLibrary = cdl != null,
        Start = packs.Find(cpu ?? "r5900") ?? (cpu == null && packs.All.Count == 1 ? packs.All[0] : null) ?? throw new CompileError("-cpu", packs.All.Count == 0 ? $"There are no language packs in {packFolder}" : $"There is no language pack for '{cpu ?? "r5900"}'; -langs lists them")
    };
    compiler.LibraryPaths.AddRange(libraries);
    if (!quiet) compiler.Log = Console.Error.WriteLine;

    compiler.Compile(paths.Select(p => new SourceFile(Path.GetFileName(p), File.ReadAllText(p))).ToList());
    byte[] library = cdl != null ? compiler.Library() : null;
    foreach (string w in compiler.Warnings) Console.Error.WriteLine((strict ? "error: " : "warning: ") + w);
    if (strict && compiler.Warnings.Count > 0) return 1;

    if (cdl != null)
    {
        File.WriteAllBytes(cdl, library);
        if (!quiet) Console.Error.WriteLine($"Compiled {paths.Count} file(s) to a library of {library.Length} bytes");
        return 0;
    }
    if (raw != null) File.WriteAllBytes(raw, compiler.Raw(start, size, fill));
    if (elf != null)
    {
        byte[] program = compiler.Elf();
        if (selfUnpack && compiler.ElfPack.Name != "r5900") throw new CompileError("-self-unpack", $"There is unpacking code for r5900 only, and this program is for {compiler.ElfPack.Name}");
        File.WriteAllBytes(elf, selfUnpack ? Compression.SelfUnpacking(program, at, packs) : packed ? Compression.Elf(program, at) : program);
    }
    if (codes != null) File.WriteAllText(codes, compiler.CodeLines());
    if (map != null) File.WriteAllText(map, compiler.Map());
    if (raw == null && elf == null && codes == null && map == null) Console.Write(compiler.CodeLines());
    if (!quiet)
    {
        var (low, high) = compiler.Range();
        Console.Error.WriteLine($"Compiled {paths.Count} file(s): {low:X8}-{high:X8}, {compiler.Output.Sum(e => e.Data.Length)} bytes of code and data");
    }
    return 0;
}
catch (Exception e) when (e is CompileError or IOException or UnauthorizedAccessException or FormatException or OverflowException)
{
    Console.Error.WriteLine("error: " + e.Message);
    return 1;
}
