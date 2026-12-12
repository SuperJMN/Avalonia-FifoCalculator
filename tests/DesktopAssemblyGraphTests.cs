using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace TestProject1;

public class DesktopAssemblyGraphTests
{
    private const string DesktopAssembly = "FIFOCalculator.Desktop";

    [Fact]
    public void Every_assembly_the_desktop_app_loads_is_shipped_with_a_satisfying_version()
    {
        var shipped = Directory.GetFiles(AppContext.BaseDirectory, "*.dll")
            .Select(ReadAssembly)
            .OfType<ShippedAssembly>()
            .GroupBy(assembly => assembly.Name)
            .ToDictionary(group => group.Key, group => group.First());

        var reachable = ReachableFrom(DesktopAssembly, shipped).ToList();
        reachable.Should().Contain(assembly => assembly.Name == DesktopAssembly, "the desktop host must be in the test output for the check to mean anything");

        var unsatisfied = reachable
            .SelectMany(assembly => assembly.References
                .Where(reference => shipped.TryGetValue(reference.Name, out var target) && target.Version < reference.Version)
                .Select(reference => $"{assembly.Name} references {reference.Name} {reference.Version}, but {shipped[reference.Name].Version} is shipped"))
            .ToList();

        unsatisfied.Should().BeEmpty();
    }

    private static IEnumerable<ShippedAssembly> ReachableFrom(string root, IReadOnlyDictionary<string, ShippedAssembly> shipped)
    {
        var visited = new HashSet<string>();
        var pending = new Queue<string>([root]);

        while (pending.TryDequeue(out var name))
        {
            if (!visited.Add(name) || !shipped.TryGetValue(name, out var assembly))
            {
                continue;
            }

            foreach (var reference in assembly.References)
            {
                pending.Enqueue(reference.Name);
            }

            yield return assembly;
        }
    }

    private static ShippedAssembly? ReadAssembly(string path)
    {
        using var stream = File.OpenRead(path);
        using var peReader = new PEReader(stream);

        if (!peReader.HasMetadata)
        {
            return null;
        }

        var metadata = peReader.GetMetadataReader();
        if (!metadata.IsAssembly)
        {
            return null;
        }

        var definition = metadata.GetAssemblyDefinition();
        var references = metadata.AssemblyReferences
            .Select(metadata.GetAssemblyReference)
            .Select(reference => new AssemblyReferenceInfo(metadata.GetString(reference.Name), reference.Version))
            .ToList();

        return new ShippedAssembly(metadata.GetString(definition.Name), definition.Version, references);
    }

    private sealed record ShippedAssembly(string Name, Version Version, IReadOnlyList<AssemblyReferenceInfo> References);

    private sealed record AssemblyReferenceInfo(string Name, Version Version);
}
