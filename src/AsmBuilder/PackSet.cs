using System.Reflection;
using System.Runtime.Loader;

namespace AsmBuilder;

public sealed class PackSet
{
    public readonly List<LanguagePack> All = new();
    public readonly List<string> Problems = new();
    private readonly Dictionary<LanguagePack, string> sources = new();

    public static PackSet Load(string folder)
    {
        var set = new PackSet();
        if (Directory.Exists(folder))
            foreach (string path in Directory.GetFiles(folder, "*.dll").Order(StringComparer.OrdinalIgnoreCase)) set.Add(path);
        return set;
    }

    public int Add(string path)
    {
        int before = All.Count;
        try
        {
            // From memory, so that a pack can be replaced while a compiler runs.
            var context = new AssemblyLoadContext(Path.GetFileName(path));
            Assembly assembly = context.LoadFromStream(new MemoryStream(File.ReadAllBytes(path)));
            string version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? assembly.GetName().Version?.ToString();
            foreach (Type type in assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(LanguagePack)) && !t.IsAbstract && t.GetConstructor(Type.EmptyTypes) != null))
            {
                var pack = (LanguagePack)Activator.CreateInstance(type);
                string taken = pack.Aliases.Prepend(pack.Name).FirstOrDefault(n => Find(n) != null);
                if (taken != null) { Problems.Add($"{Path.GetFileName(path)}: '{taken}' is already the name of the pack in {Path.GetFileName(sources[Find(taken)])}"); continue; }
                All.Add(pack);
                sources[pack] = path;
                Versions[pack] = version;
            }
            if (All.Count == before && Problems.Count == 0) Problems.Add($"{Path.GetFileName(path)} has no language pack in it");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or BadImageFormatException or TypeLoadException or ReflectionTypeLoadException or MissingMethodException or TargetInvocationException)
        {
            Problems.Add($"{Path.GetFileName(path)} is not a language pack for this version: {(e as ReflectionTypeLoadException)?.LoaderExceptions.FirstOrDefault()?.Message ?? e.InnerException?.Message ?? e.Message}");
        }
        return All.Count - before;
    }

    public readonly Dictionary<LanguagePack, string> Versions = new();

    public LanguagePack Find(string name) =>
        All.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase) || p.Aliases.Contains(name, StringComparer.OrdinalIgnoreCase));

    public void Reset() { foreach (var p in All) p.Reset(); }
}
