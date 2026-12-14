using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace GSM_System.Builders;

public class WordBuilder
{
    private const int DefaultTotalWidthDxa = 9400;
    private readonly List<OpenXmlCompositeElement> _elements = [];

    private static RunFonts CreateFonts(string fontName = "Times New Roman") =>
        new() { Ascii = fontName, HighAnsi = fontName, ComplexScript = fontName, EastAsia = fontName };

    public WordBuilder AddTitle(string text)
    {
        var run = new Run(
            new RunProperties(
                CreateFonts(),
                new Bold(),
                new FontSize { Val = "28" }),
            new Text(text ?? string.Empty));

        var paragraph = new Paragraph(
            new ParagraphProperties(
                new Justification { Val = JustificationValues.Center },
                new SpacingBetweenLines { Before = "200", After = "120" }),
            run);

        _elements.Add(paragraph);
        return this;
    }

    public WordBuilder AddParagraph(string text)
    {
        var run = new Run(
            new RunProperties(
                CreateFonts(),
                new FontSize { Val = "24" }),
            new Text(text ?? string.Empty));

        var paragraph = new Paragraph(
            new ParagraphProperties(
                new Justification { Val = JustificationValues.Both },
                new SpacingBetweenLines { After = "100" }),
            run);

        _elements.Add(paragraph);
        return this;
    }

    public WordBuilder AddTable(IReadOnlyList<string[]> rows, int totalWidthDxa = DefaultTotalWidthDxa)
    {
        if (rows.Count == 0)
            return this;

        int columnCount = rows.Max(r => r.Length);
        if (columnCount <= 0)
            return this;

        var weights = new int[columnCount];
        for (int col = 0; col < columnCount; col++)
        {
            int maxLen = rows.Max(r => col < r.Length ? (r[col]?.Length ?? 0) : 0);
            weights[col] = Math.Max(maxLen, 4);
        }

        int totalWeight = weights.Sum();
        var widths = weights.Select(w => totalWidthDxa * w / totalWeight).ToArray();
        widths[0] += totalWidthDxa - widths.Sum();

        return AddTable(rows, widths);
    }

    public WordBuilder AddTable(IReadOnlyList<string[]> rows, int[] columnWidthsDxa)
    {
        if (rows.Count == 0)
            return this;

        var table = new Table();

        var borders = new TableBorders(
            new TopBorder { Val = BorderValues.Single, Size = 6 },
            new BottomBorder { Val = BorderValues.Single, Size = 6 },
            new LeftBorder { Val = BorderValues.Single, Size = 6 },
            new RightBorder { Val = BorderValues.Single, Size = 6 },
            new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
            new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 });

        table.AppendChild(new TableProperties(borders));

        var gridColumns = columnWidthsDxa.Select(w => new GridColumn { Width = w.ToString() });
        table.AppendChild(new TableGrid(gridColumns));

        table.AppendChild(BuildRow(rows[0], columnWidthsDxa, isHeader: true));

        foreach (var row in rows.Skip(1))
        {
            table.AppendChild(BuildRow(row, columnWidthsDxa, isHeader: false));
        }

        _elements.Add(table);
        _elements.Add(new Paragraph(new ParagraphProperties(new SpacingBetweenLines { After = "120" })));
        return this;
    }

    private static TableRow BuildRow(string[] values, int[] widths, bool isHeader)
    {
        var tr = new TableRow();
        for (int i = 0; i < values.Length; i++)
        {
            int width = i < widths.Length ? widths[i] : 2000;

            var runProps = new RunProperties(
                CreateFonts(),
                new FontSize { Val = "22" });

            if (isHeader)
                runProps.AppendChild(new Bold());

            var paragraph = new Paragraph(
                new ParagraphProperties(
                    new Justification { Val = JustificationValues.Center },
                    new SpacingBetweenLines { Before = "60", After = "60" }),
                new Run(runProps, new Text(values[i] ?? string.Empty)));

            var cell = new TableCell(
                new TableCellProperties(
                    new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = width.ToString() },
                    new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }),
                paragraph);

            tr.AppendChild(cell);
        }

        return tr;
    }

    public void Save(string filePath)
    {
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        using var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        var mainPart = doc.AddMainDocumentPart();
        mainPart.Document = new Document(new Body());

        foreach (var element in _elements)
        {
            mainPart.Document.Body!.AppendChild(element);
        }

        mainPart.Document.Save();
    }
}