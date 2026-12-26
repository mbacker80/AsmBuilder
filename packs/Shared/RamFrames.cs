namespace AsmBuilder.Packs;

public abstract class RamFramePack : LanguagePack
{
    private readonly Dictionary<string, int> frames = new();
    private int used;

    protected abstract int DataWords { get; }

    public override void Reset() { frames.Clear(); used = 0; }

    protected int Frame(ICode c, Function function)
    {
        if (function.Saved.Count == 0) return 0;
        long start;
        try { start = c.Lookup("ram.saved"); }
        catch (Exception) { throw new SourceError($"The {Name} has no stack for registers: name unused data memory for them, like \"define ram.saved $E0\""); }
        if (!frames.TryGetValue(function.Name, out int at))
        {
            frames[function.Name] = at = used;
            used += function.Saved.Count;
        }
        if (start + used > DataWords) throw new SourceError($"The saved registers go past the end of the data memory: {used} words from ram.saved on");
        return (int)start + at;
    }
}
