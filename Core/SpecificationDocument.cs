using System.Reflection;
using TSpec.Internal.Document;

namespace TSpec;

/// <summary>
/// Generates the specification of a spec project — one markdown file per top-level folder, and one
/// for what sits at the root, in a _specification folder. Enable it with one line in the spec project:
/// <code>[assembly: AssemblyFixture(typeof(SpecificationDocument))]</code>
/// The files are written to the spec project's source directory when the test run ends.
/// A project without that line behaves exactly as before. To leave the counts out of the README,
/// enable a class of your own instead:
/// <code>internal sealed class Specification() : SpecificationDocument(withCounts: false);</code>
/// </summary>
/// <remarks>
/// Everything the document depends on is resolved when the fixture is constructed, before any
/// test runs, so a misconfigured project fails at the start of the run rather than after it.
/// </remarks>
public class SpecificationDocument : IDisposable
{
    internal const string FolderName = "_specification";

    private const string Written = $"{FolderName}/";

    private readonly PendingSpecification? _specification;
    private readonly Assembly _specAssembly;

    /// <summary>
    /// Resolves the spec assembly, its subject and the output path. Throws
    /// <see cref="SetupFailed"/> if the assembly or its subject cannot be determined. Where the
    /// output path cannot be, nothing is collected and the reason is reported: the specification
    /// is a by-product of the run and no test claims it, so nothing fails over it.
    /// </summary>
    public SpecificationDocument() : this(withCounts: true) { }

    /// <inheritdoc cref="SpecificationDocument()"/>
    /// <param name="withCounts">Whether the README counts what each file holds. Without counts it lists the
    /// files, and changes only when one is added, removed or renamed</param>
    protected SpecificationDocument(bool withCounts)
    {
        _specAssembly = CompleteRun.SpecAssemblyDeclaring(GetType());
        _specification = PendingSpecification.Prepare(
            ReadName(_specAssembly), AppContext.BaseDirectory, SpecClasses.SourcesOf(_specAssembly), withCounts);
        CompleteRun.Begin(Written, located: _specification is not null);
    }

    /// <summary>
    /// Writes the files, but only when every test in the assembly that is neither skipped nor
    /// explicit reported a pass.
    /// A filtered run, a failure, or a test whose constructor threw all leave requirements
    /// unreported, and publishing then would silently shorten the specification — so the existing files
    /// are left alone and the missing requirements are named instead.
    /// </summary>
    public void Dispose()
    {
        if (_specification is null)
            return;

        CompleteRun.End(Written, _specAssembly, _specification.Write);
    }

    private static string ReadName(Assembly assembly)
        => assembly.GetName().Name
        ?? throw new SetupFailed("TSpec could not read the name of the spec assembly.");
}
