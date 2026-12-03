namespace TSpec.Internal.Document.RenderPipeline;

/// <summary>
/// One line per file of the specification, the file as a link and nothing it counts, so the line changes only
/// when the file is added, removed or renamed.
/// </summary>
internal sealed record IndexListSegment(IReadOnlyList<Document> Documents) : DocumentSegment
{
    internal override string Render()
        => "\n" + string.Concat(Documents.Select(document => $"- {SpecificationFile.LinkTo(document.Name)}\n")) + "\n";
}
