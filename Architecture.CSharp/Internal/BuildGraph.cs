using System.Diagnostics.CodeAnalysis;

namespace TSpec.Architecture.CSharp.Internal;

/// <summary>
/// The projects of a build by their full names, each with the projects and packages it references
/// directly, and which of them is the running spec project.
/// </summary>
internal sealed class BuildGraph(IReadOnlyDictionary<string, IReadOnlyList<string>> references, string? spec)
{
    private const string Package = "P:";

    internal string? Spec => spec;

    internal IEnumerable<string> Projects => references.Keys;

    // The running spec project references every project to read the build, so no rule is about its references.
    internal IEnumerable<string> ProjectsButTheSpec
        => references.Keys.Where(project => project != spec).Order(StringComparer.Ordinal);

    internal IEnumerable<(string From, string To)> References
        => ProjectsButTheSpec.SelectMany(project => ReferencesOf(project).Order(StringComparer.Ordinal).Select(to => (project, to)));

    // The longest leading part of the running spec project's name that another project's name shares:
    // the shortest would root the names at a prefix every solution of a company shares.
    internal bool TryGetRoot([NotNullWhen(true)] out string? root)
    {
        root = spec is null ? null : LeadingParts(spec).FirstOrDefault(IsShared);
        return root is not null;
    }

    internal bool Contains(string project) => references.ContainsKey(project);

    internal IReadOnlyList<string> ReferencesOf(string project)
        => references.TryGetValue(project, out var direct) ? direct : [];

    // A spec project reaches TSpec, directly or through a project its specs share.
    internal bool IsSpecProject(string project) => ReachedFrom(project).Contains($"{Package}TSpec");

    // The projects the specs are written for, those nothing references, and what they reach: not a project only
    // spec projects bring in, such as another solution's host that prepares test data.
    internal IEnumerable<string> Production
        => ProductionStarts
            .SelectMany(start => ReachedFrom(start).Append(start))
            .Where(project => !IsPackage(project))
            .Distinct();

    // A spec project is named for the project it specifies and references it: MyHotel.Spec for MyHotel.
    internal bool TryGetTheProjectItsNameExtends(string project, [NotNullWhen(true)] out string? extended)
    {
        extended = ReferencesOf(project).FirstOrDefault(to => IsToTheProjectItsNameExtends((project, to)));
        return extended is not null;
    }

    internal bool IsRedundant((string From, string To) reference)
        => !IsPackage(reference.To) && !IsToTheProjectItsNameExtends(reference) && IsReachedThroughAnother(reference);

    internal static bool IsPackage(string name) => name.StartsWith(Package, StringComparison.Ordinal);

    internal static string PackageName(string name) => name[Package.Length..];

    internal IReadOnlySet<string> ReachedFrom(string project)
    {
        HashSet<string> reached = [];
        Stack<string> pending = new([project]);
        while (pending.TryPop(out var current))
            foreach (var next in ReferencesOf(current))
                if (reached.Add(next))
                    pending.Push(next);
        return reached;
    }

    private IEnumerable<string> ProductionStarts
        => ProjectsButTheSpec.Where(project => !IsSpecProject(project) && (IsSpecified(project) || !IsReferenced(project)));

    private bool IsSpecified(string project)
        => ReferencersOf(project).Any(referencer => IsSpecProject(referencer) && IsToTheProjectItsNameExtends((referencer, project)));

    private bool IsReferenced(string project) => ReferencersOf(project).Any();

    private IEnumerable<string> ReferencersOf(string project)
        => ProjectsButTheSpec.Where(other => ReferencesOf(other).Contains(project));

    // A spec project must reference the project it specifies directly, even when a shared spec project reaches it too.
    private static bool IsToTheProjectItsNameExtends((string From, string To) reference)
        => reference.From.Segment(..^1) == reference.To;

    private static IEnumerable<string> LeadingParts(string name)
        => Enumerable.Range(1, name.Split('.').Length - 1).Select(dropped => name.Segment(..^dropped));

    private bool IsShared(string part)
        => ProjectsButTheSpec.Any(project => project == part || project.StartsWith($"{part}.", StringComparison.Ordinal));

    private bool IsReachedThroughAnother((string From, string To) reference)
        => ReferencesOf(reference.From).Any(other => other != reference.To && ReachedFrom(other).Contains(reference.To));
}
