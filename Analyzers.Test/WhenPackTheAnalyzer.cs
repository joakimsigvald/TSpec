namespace TSpec.Analyzers.Test;

/// A compiler refuses an analyzer that references a newer Roslyn than its own (CS9057), so a newer
/// reference breaks every consumer whose SDK ships an older compiler.
public class WhenPackTheAnalyzer
{
    [Fact]
    public void ThenItReferencesRoslyn4_11OrOlder()
        => typeof(SharedRunScopeSuppressor).Assembly.GetReferencedAssemblies()
            .Single(reference => reference.Name == "Microsoft.CodeAnalysis").Version!
            .Is().LessThan(new Version(4, 12));
}
