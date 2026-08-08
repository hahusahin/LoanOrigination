using System.Xml.Linq;
using Shouldly;

namespace LoanOrigination.ArchitectureTests;

/// <summary>
/// Checks the build graph, not the compiled types: a module may reference the
/// shared kernel and nothing else.
/// </summary>
/// <remarks>
/// Reflection cannot do this job. Roslyn writes an assembly reference into the
/// emitted metadata only when a type from it is actually used, so a
/// ProjectReference nobody has called yet is invisible to
/// <c>Assembly.GetReferencedAssemblies</c> and to any rule built on it. The
/// boundary is already open in the build graph at that point - the first
/// <c>using</c> just makes it visible. The project files are where that boundary
/// really lives, so that is what this reads.
/// </remarks>
public sealed class ProjectReferenceTests
{
    private const string SharedKernel = "LoanOrigination.Shared";

    [Theory]
    [MemberData(nameof(ModuleProjects))]
    public void A_module_references_the_shared_kernel_and_nothing_else(string relativeProjectPath)
    {
        string[] referencedProjects = XDocument.Load(Path.Combine(RepositoryRoot, relativeProjectPath))
            .Descendants("ProjectReference")
            .Select(reference => ProjectNameOf((string)reference.Attribute("Include")!))
            .Order()
            .ToArray();

        referencedProjects.ShouldBe([SharedKernel]);
    }

    /// <summary>
    /// Modules are discovered rather than listed, so a module added later cannot
    /// slip past this rule by nobody remembering to register it here.
    /// </summary>
    public static TheoryData<string> ModuleProjects()
    {
        string modulesRoot = Path.Combine(RepositoryRoot, "src", "Modules");

        Directory.Exists(modulesRoot).ShouldBeTrue($"expected the module root at {modulesRoot}");

        string[] projectPaths = Directory
            .GetFiles(modulesRoot, "*.csproj", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(RepositoryRoot, path))
            .Order()
            .ToArray();

        // Discovery is the whole coverage of this rule. If the layout moves and the
        // search comes back empty, every case disappears and the rule would sit
        // green while watching nothing - so an empty result has to be a failure.
        projectPaths.ShouldNotBeEmpty($"no module projects found under {modulesRoot}");

        TheoryData<string> data = [];

        foreach (string projectPath in projectPaths)
        {
            data.Add(projectPath);
        }

        return data;
    }

    /// <summary>
    /// MSBuild accepts backslashes in an Include on any platform, but on Linux -
    /// where CI runs - a backslash is an ordinary filename character, so
    /// Path.GetFileName would hand back the whole string. Normalise first.
    /// </summary>
    private static string ProjectNameOf(string include) =>
        Path.GetFileNameWithoutExtension(include.Replace('\\', '/'));

    /// <summary>
    /// The test binary sits several folders deep under bin/, and that depth changes
    /// with the configuration. Walking up to the solution file is stable.
    /// </summary>
    private static string RepositoryRoot { get; } = FindRepositoryRoot();

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);

        while (directory is not null &&
               !File.Exists(Path.Combine(directory.FullName, "LoanOrigination.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName
            ?? throw new InvalidOperationException(
                $"No LoanOrigination.slnx found above {AppContext.BaseDirectory}.");
    }
}
