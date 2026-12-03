using System.Diagnostics.CodeAnalysis;
using TSpec.Internal.Document.RenderPipeline;

namespace TSpec.Internal.Document;

internal static class SpecificationIndex
{
    // The folder decides, not the index: a checkout may git-ignore the index, and a page linking to it must
    // read the same in CI, where no run may have written it yet.
    internal static bool TryFindIn(string projectFolder, [NotNullWhen(true)] out string? index)
    {
        var folder = Path.Combine(projectFolder, SpecificationDocument.FolderName);
        index = Directory.Exists(folder) ? Path.Combine(folder, $"{IndexRenderer.Name}.md") : null;
        return index is not null;
    }
}
