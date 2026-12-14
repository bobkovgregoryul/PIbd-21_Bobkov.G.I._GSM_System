using MigraDoc;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace GSM_System.Builders;

public class PdfBuilder
{
    private readonly Document _document;
    private readonly Section _section;

    static PdfBuilder()
    {
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
        PredefinedFontsAndChars.ErrorFontName = "Arial";
    }

    public PdfBuilder()
    {
        _document = new Document();
        var normal = _document.Styles["Normal"]!;
        normal.Font.Name = "Arial";
        normal.Font.Size = 11;

        _section = _document.AddSection();
        _section.PageSetup.PageFormat = PageFormat.A4;
        _section.PageSetup.LeftMargin = Unit.FromCentimeter(2);
        _section.PageSetup.RightMargin = Unit.FromCentimeter(2);
    }

    public PdfBuilder AddTitle(string text)
    {
        var title = _section.AddParagraph(text);
        title.Format.Font.Size = 18;
        title.Format.Font.Bold = true;
        title.Format.Alignment = ParagraphAlignment.Center;
        title.Format.SpaceAfter = Unit.FromCentimeter(0.3);
        return this;
    }

    public PdfBuilder AddText(string text)
    {
        var p = _section.AddParagraph(text);
        p.Format.Font.Size = 12;
        p.Format.Alignment = ParagraphAlignment.Center;
        p.Format.SpaceAfter = Unit.FromCentimeter(0.5);
        return this;
    }

    public PdfBuilder AddPieChart(string chartTitle, IReadOnlyList<(string Label, double Value)> slices)
    {
        if (!string.IsNullOrWhiteSpace(chartTitle))
        {
            var header = _section.AddParagraph(chartTitle);
            header.Format.Font.Size = 13;
            header.Format.Font.Bold = true;
            header.Format.Alignment = ParagraphAlignment.Center;
            header.Format.SpaceAfter = Unit.FromCentimeter(0.4);
        }

        var labels = slices.Select(s => s.Label).ToList();
        var values = slices.Select(s => s.Value).ToList();

        if (labels.Count > 0 && labels.Count == values.Count && values.Any(v => v > 0))
        {
            var chart = _section.AddChart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(11);

            var series = chart.SeriesCollection.AddSeries();
            series.Add(values.ToArray());
            series.HasDataLabel = true;
            series.DataLabel.Type = DataLabelType.Percent;
            series.DataLabel.Position = DataLabelPosition.Center;

            chart.XValues.AddXSeries().Add(labels.ToArray());

            var legend = chart.RightArea.AddLegend();
            legend.LineFormat.Color = Colors.Gray;
            legend.LineFormat.Width = Unit.FromPoint(0.5);
        }
        else
        {
            var empty = _section.AddParagraph("Нет данных для построения диаграммы");
            empty.Format.Alignment = ParagraphAlignment.Center;
        }

        return this;
    }

    public void Save(string filePath)
    {
        var renderer = new PdfDocumentRenderer { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(filePath);
    }
}