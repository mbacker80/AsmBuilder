namespace AsmBuilder;

public sealed class SourceFile
{
    public readonly string Name;
    public string[] Lines;              // working copy: block statements rewrite their own braces
    public readonly string[] Original;  // what error messages quote
    private readonly string[] clean;

    public SourceFile(string name, string text)
    {
        Name = name;
        Original = text.Replace("\r\n", "\n").Split('\n');
        clean = Original.Select(Clean).ToArray();
        Restart();
    }

    public void Restart() => Lines = (string[])clean.Clone();

    // Leading/trailing blanks never matter. A brace, label or else may carry a trailing comment.
    private static string Clean(string line)
    {
        line = line.Trim(' ', '\t');
        int comment = line.IndexOf("//", StringComparison.Ordinal);
        if (comment > 0)
        {
            string head = line.Substring(0, comment).TrimEnd(' ', '\t');
            if (head == "{" || head == "}" || head.Equals("else", StringComparison.OrdinalIgnoreCase)
                || (head.EndsWith(':') && head.IndexOfAny([' ', '\t', '"']) < 0))
                return head;
        }
        return line;
    }
}

public sealed class CompileError(string where, string message) : Exception(where + ": " + message);

public sealed class Resource
{
    public uint Offset;
    public byte[] Data;
}

public sealed class Emitted
{
    public uint Address;
    public byte[] Data;
    public LanguagePack Pack;
    public bool IsCode;
    public bool Patch;      // hook / raw code line: meant to overwrite
    public SourceFile File;
    public int Line;
}
