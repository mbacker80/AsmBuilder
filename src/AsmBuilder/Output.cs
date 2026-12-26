using System.Text;

namespace AsmBuilder;

public sealed partial class Compiler
{
    private void Check()
    {
        var at = new Dictionary<uint, Emitted>();
        foreach (var e in Output)
        {
            if (e.Patch) continue;
            Emitted under = null;
            for (uint i = 0; i < e.Data.Length; i++)
                if (!at.TryAdd(e.Address + i, e)) under ??= at[e.Address + i];
            if (under != null) Warn(e, $"{e.Address:X8} was already written by {under.File.Name}({under.Line + 1})");
        }
        foreach (var r in Resources)
            for (uint i = 0; i < r.Data.Length; i++)
                if (at.TryGetValue(r.Offset + i, out var hit)) { Warn(hit, $"{r.Offset + i:X8} lies inside a resource"); break; }

        foreach (var e in Output)
        {
            if (!e.IsCode || !e.Pack.IsBranch(e.Data) || !at.TryGetValue(e.Address + (uint)e.Data.Length, out var next) || !next.IsCode) continue;
            if (next.Pack.IsBranch(next.Data)) Warn(next, "Branch in a branch delay slot");
        }
    }

    public (uint Low, uint High) Range()
    {
        uint low = uint.MaxValue, high = 0;
        foreach (var e in Output) { low = Math.Min(low, e.Address); high = Math.Max(high, e.Address + (uint)e.Data.Length); }
        foreach (var r in Resources) { low = Math.Min(low, r.Offset); high = Math.Max(high, r.Offset + (uint)r.Data.Length); }
        return low > high ? (0, 0) : (low, high);
    }

    public byte[] Raw(uint? start, uint? size, byte fill)
    {
        var (low, high) = Range();
        uint from = start ?? low, length = size ?? (high - from + 15 & ~15u);
        if (low < from || high - from > length)
            throw new CompileError("output", $"Code spans {low:X8}-{high:X8}, outside {from:X8}-{from + length:X8}");
        var image = new byte[length];
        Array.Fill(image, fill);
        foreach (var r in Resources) r.Data.CopyTo(image, r.Offset - from);
        foreach (var e in Output) e.Data.CopyTo(image, e.Address - from);
        return image;
    }

    // CD3's own output: "2aaaaaaa vvvvvvvv" writes a word. What is no whole word is written with the
    // code types for less: "1aaaaaaa 0000vvvv" two bytes, "0aaaaaaa 000000vv" one.
    public string CodeLines()
    {
        var sb = new StringBuilder();
        foreach (var e in Output)
            for (int i = 0; i < e.Data.Length;)
            {
                uint at = e.Address + (uint)i, value = 0;
                int left = e.Data.Length - i, size = (at & 3) == 0 && left >= 4 ? 4 : (at & 1) == 0 && left >= 2 ? 2 : 1;
                for (int k = 0; k < size; k++) value |= (uint)e.Data[i + k] << (e.Pack.BigEndian ? size - 1 - k : k) * 8;
                sb.Append($"{(uint)(size / 2) << 28 | at & 0x0FFFFFFF:X8} {value:X8}\r\n");
                i += size;
            }
        return sb.ToString();
    }

    public string Map()
    {
        var sb = new StringBuilder();
        foreach (var l in Labels.Where(l => !l.Key.StartsWith('%')).OrderBy(l => (uint)l.Value).ThenBy(l => l.Key, StringComparer.Ordinal))
            sb.Append($"{(uint)l.Value:X8} {l.Key}\n");
        return sb.ToString();
    }

    private List<(uint Start, byte[] Data)> Segments()
    {
        // A small gap (an alloc, an alignment) stays inside one segment.
        var parts = Output.Select(e => (From: e.Address, To: e.Address + (uint)e.Data.Length))
            .Concat(Resources.Select(r => (From: r.Offset, To: r.Offset + ((uint)r.Data.Length + 3 & ~3u)))).Where(p => p.To > p.From).OrderBy(p => p.From);
        var spans = new List<(uint From, uint To)>();
        foreach (var p in parts)
        {
            if (spans.Count > 0 && (p.From <= spans[^1].To || p.From - spans[^1].To <= 0x1000)) spans[^1] = (spans[^1].From, Math.Max(spans[^1].To, p.To));
            else spans.Add(p);
        }
        var ret = spans.Select(s => (Start: s.From, Data: new byte[s.To - s.From])).ToList();
        void Write(uint at, byte[] data)
        {
            if (data.Length == 0) return;
            var into = ret.FindLast(s => s.Start <= at);
            data.CopyTo(into.Data, at - into.Start);
        }
        foreach (var r in Enumerable.Reverse(Resources)) Write(r.Offset, r.Data);
        foreach (var e in Output) Write(e.Address, e.Data);
        return ret;
    }

    public LanguagePack ElfPack { get; private set; }

    public byte[] Elf()
    {
        // Of the processor that the program starts on: the one at its entry, or of its first instruction.
        var segments = Segments();
        if (segments.Count == 0) throw new CompileError("output", "There is nothing to write");
        uint entry = Entry ?? segments[0].Start;
        var cpu = (Output.Find(e => e.Address == entry && e.IsCode) ?? Output.Find(e => e.IsCode))?.Pack ?? Start;
        if (cpu.ElfMachine == 0) throw new CompileError("output", $"There are no ELF files for {cpu.Name}; use -o");
        ElfPack = cpu;
        return WriteElf(entry, segments, cpu.ElfMachine, cpu.ElfFlags, cpu.BigEndian);
    }

    internal static byte[] WriteElf(uint entry, List<(uint Start, byte[] Data)> segments, ushort machine, uint flags, bool big, uint extra = 0)
    {
        var ms = new MemoryStream();
        void Half(int v) => ms.Write(LanguagePack.Bytes((uint)v, 2, big));
        void Word(uint v) => ms.Write(LanguagePack.Bytes(v, 4, big));
        ms.Write([0x7F, 0x45, 0x4C, 0x46, 1, (byte)(big ? 2 : 1), 1, 0, 0, 0, 0, 0, 0, 0, 0, 0]);
        Half(2); Half(machine); Word(1);
        Word(entry);
        Word(0x34); Word(0); Word(flags);
        Half(0x34); Half(0x20); Half(segments.Count);
        Half(0); Half(0); Half(0);
        uint offset = (uint)(0x34 + segments.Count * 0x20 + 15 & ~15);
        foreach (var s in segments)
        {
            uint size = (uint)s.Data.Length;
            Word(1); Word(offset); Word(s.Start); Word(s.Start);
            Word(size); Word(size + extra); Word(7); Word(16);
            offset += size + 15 & ~15u;
        }
        foreach (var s in segments)
        {
            while ((ms.Position & 15) != 0) ms.WriteByte(0);
            ms.Write(s.Data);
        }
        return ms.ToArray();
    }
}
