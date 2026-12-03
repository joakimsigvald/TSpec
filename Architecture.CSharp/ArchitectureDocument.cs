using TSpec.Architecture.CSharp.Internal;
using TSpec.Extensibility;

namespace TSpec.Architecture.CSharp;

/// <summary>
/// Writes the architecture of the solution to _specification.md in the spec project: the projects it
/// was built with and their references, as a graph, and the architecture tests below it. Enable it with
/// one line in the spec project:
/// <code>[assembly: AssemblyFixture(typeof(TSpec.Architecture.CSharp.ArchitectureDocument))]</code>
/// Only a run in which every test of a <see cref="Spec"/> class passed rewrites it. To leave the spec projects
/// out of the graph, enable a class of your own instead:
/// <code>public sealed class Architecture() : ArchitectureDocument(withSpecProjects: false);</code>
/// </summary>
public class ArchitectureDocument : SpecificationPage
{
    private const string FileName = "_specification.md";

    private readonly bool _withSpecProjects;

    /// <summary>
    /// Locates the spec project, or reports why it could not
    /// </summary>
    public ArchitectureDocument() : this(withSpecProjects: true) { }

    /// <summary>
    /// Locates the spec project, or reports why it could not
    /// </summary>
    /// <param name="withSpecProjects">Whether the graph draws the spec projects. Without them it draws the
    /// projects the specs are written for, those nothing references, and what they reach: not a project only
    /// spec projects reference</param>
    protected ArchitectureDocument(bool withSpecProjects) : base(FileName) => _withSpecProjects = withSpecProjects;

    /// <inheritdoc/>
    protected sealed override string Subject => SubjectOf(Source.Projects, SpecAssemblyName);

    /// <inheritdoc/>
    protected sealed override string Header(string directory)
        => ProjectDiagram.Of(Source.Projects, Indexes(directory), _withSpecProjects);

    // The solution the projects are named under, or the spec project where they share no root.
    internal static string SubjectOf(SourceProjects projects, string specAssemblyName)
        => projects.Root is { } root ? root.Segment(^1) : specAssemblyName;

    // Each spec project's own index, by the spec project, as linked from this page.
    private static Dictionary<string, string> Indexes(string directory)
    {
        Dictionary<string, string> indexes = [];
        foreach (var project in Source.Projects)
            if (Build.TryFindSpecificationIndex(project.AssemblyName, out var index))
                indexes[project.AssemblyName] = Path.GetRelativePath(directory, index).Replace('\\', '/');
        return indexes;
    }
}
