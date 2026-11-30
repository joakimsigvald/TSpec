using System.Globalization;

namespace TSpec.Internal.Document.RenderPipeline;

/// <summary>
/// One row per file of the specification: the file as a link, and how many acts, cases and
/// requirements it holds — each counted as the file shows them, and from 95 up rounded to two
/// significant digits, so a pull request adding a few specs rarely changes a row.
/// </summary>
internal sealed record IndexTableSegment(IReadOnlyList<Document> Documents) : DocumentSegment
{
    private static readonly string[] _headers = ["Specification", "When", "Given", "Then"];

    /// The columns holding a count, which read best right-aligned.
    private const int FirstCount = 1;

    /// The first count that rounds to 100, so every count shown rounded has a tilde and three digits.
    private const int FirstRounded = 95;

    internal override string Render()
    {
        string[][] rows = [_headers, .. Documents.Select(Row)];
        var widths = Enumerable.Range(0, _headers.Length)
            .Select(column => rows.Max(row => row[column].Length))
            .ToArray();
        return "\n"
            + Line(rows[0], widths)
            + Rule(widths)
            + string.Concat(rows.Skip(1).Select(row => Line(row, widths)))
            + "\n";
    }

    private static string[] Row(Document document) => [
        $"[{document.Name}]({SpecificationFile.FileNameOf(document.Name)})",
        Count(document.Whens), Count(document.Givens), Count(document.Thens)];

    internal static string Count(int count)
        => count < FirstRounded ? Number(count) : $"~{Number(RoundedToTwoSignificantDigits(count))}";

    private static int RoundedToTwoSignificantDigits(int count)
    {
        var unit = 10;
        while (count / unit >= 100)
            unit *= 10;
        return (int)Math.Round((decimal)count / unit, MidpointRounding.AwayFromZero) * unit;
    }

    private static string Number(int count) => count.ToString(CultureInfo.InvariantCulture);

    /// Dashes over the cell and its margins, ending in a colon where the column is right-aligned.
    private static string Rule(int[] widths)
        => "|"
            + string.Concat(widths.Select((width, column) =>
                column < FirstCount ? $"{new string('-', width + 2)}|" : $"{new string('-', width + 1)}:|"))
            + "\n";

    private static string Line(string[] row, int[] widths)
        => "|"
            + string.Concat(row.Select((cell, column) =>
                $" {(column < FirstCount ? cell.PadRight(widths[column]) : cell.PadLeft(widths[column]))} |"))
            + "\n";
}
