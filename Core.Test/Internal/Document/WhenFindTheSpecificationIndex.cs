using TSpec.Assert;
using TSpec.Internal.Document;

namespace TSpec.Test.Internal.Document;

public class WhenFindTheSpecificationIndex : Spec
{
    [Fact]
    public void GivenTheSpecificationFolderWithoutItsIndex_ThenFindTheIndex()
    {
        using var project = new TempProject("MyHotel.Spec");
        Directory.CreateDirectory(Path.Combine(project.Root, "_specification"));
        Find(project.Root).Is(Path.Combine(project.Root, "_specification", "README.md"));
    }

    [Fact]
    public void GivenNoSpecificationFolder_ThenFindNone()
    {
        using var project = new TempProject("MyHotel.Spec");
        Find(project.Root).Is().Null();
    }

    private static string? Find(string projectFolder)
        => SpecificationIndex.TryFindIn(projectFolder, out var index) ? index : null;
}
