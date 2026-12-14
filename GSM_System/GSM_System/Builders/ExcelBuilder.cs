using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSM_System.Builders;

public class ExcelBuilder
{
    private readonly List<(string[] Values, uint StyleIndex)> _rows = [];
    private int _expectedColumnCount;

    public ExcelBuilder AddTitle(string title)
    {
        _rows.Add(([title], 1)); 
        return this;
    }

    public ExcelBuilder AddText(string text)
    {
        _rows.Add(([text], 0)); 
        return this;
    }

    public ExcelBuilder AddTable(IReadOnlyList<string> headers, IReadOnlyList<string[]> dataRows, string[]? totalRow = null)
    {
        if (headers.Count == 0)
            throw new ArgumentException("Заголовки таблицы не могут быть пустыми.");

        _expectedColumnCount = headers.Count;

        if (dataRows.Any(r => r.Length != _expectedColumnCount))
            throw new InvalidOperationException($"Количество столбцов в строках данных должно совпадать с заголовком ({_expectedColumnCount}).");

        if (totalRow != null && totalRow.Length != _expectedColumnCount)
            throw new InvalidOperationException($"Количество столбцов в строке «Итого» должно быть равно {_expectedColumnCount}.");

        _rows.Add((headers.ToArray(), 2));

        foreach (var row in dataRows)
        {
            _rows.Add((row, 3)); 
        }

        if (totalRow != null)
        {
            _rows.Add((totalRow, 4));
        }

        return this;
    }

    public void Save(string filePath)
    {
        using var document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
        var workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();

        var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = CreateStylesheet();
        stylesPart.Stylesheet.Save();

        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        var sheetData = new SheetData();

        var columns = new Columns();
        int colCount = Math.Max(_expectedColumnCount, 1);
        for (uint i = 1; i <= colCount; i++)
        {
            columns.Append(new Column { Min = i, Max = i, Width = 22, CustomWidth = true });
        }

        worksheetPart.Worksheet = new Worksheet(columns, sheetData);

        uint rowIndex = 1;
        foreach (var (values, styleIndex) in _rows)
        {
            var row = new Row { RowIndex = rowIndex };
            for (int col = 0; col < values.Length; col++)
            {
                string cellRef = $"{GetColumnName(col + 1)}{rowIndex}";
                var cell = new Cell
                {
                    CellReference = cellRef,
                    StyleIndex = styleIndex
                };

                if (styleIndex is 3 or 4 && double.TryParse(values[col], out double numValue))
                {
                    cell.DataType = CellValues.Number;
                    cell.CellValue = new CellValue(numValue);
                }
                else
                {
                    cell.DataType = CellValues.InlineString;
                    cell.InlineString = new InlineString(new Text(values[col] ?? string.Empty));
                }

                row.Append(cell);
            }
            sheetData.Append(row);
            rowIndex++;
        }

        var sheets = workbookPart.Workbook.AppendChild(new Sheets());
        sheets.Append(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = "Отчет"
        });

        workbookPart.Workbook.Save();
    }

    private static string GetColumnName(int columnIndex)
    {
        string name = string.Empty;
        while (columnIndex > 0)
        {
            int modulo = (columnIndex - 1) % 26;
            name = Convert.ToChar('A' + modulo) + name;
            columnIndex = (columnIndex - modulo) / 26;
        }
        return name;
    }

    private static Stylesheet CreateStylesheet()
    {
        var fonts = new Fonts(
        new DocumentFormat.OpenXml.Spreadsheet.Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),               
        new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Calibri" }),   
        new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" })    
        );

        var fills = new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 })
        );

        var borders = new Borders(
            new Border(),
            new Border(  
                new LeftBorder { Style = BorderStyleValues.Thin },
                new RightBorder { Style = BorderStyleValues.Thin },
                new TopBorder { Style = BorderStyleValues.Thin },
                new BottomBorder { Style = BorderStyleValues.Thin })
        );

        var cellFormats = new CellFormats(
            new CellFormat { FontId = 0, FillId = 0, BorderId = 0 }, 
            new CellFormat { FontId = 1, FillId = 0, BorderId = 0 }, 
            new CellFormat                                     
            {
                FontId = 2,
                FillId = 0,
                BorderId = 1,
                ApplyFont = true,
                ApplyBorder = true,
                ApplyAlignment = true,
                Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
            },
            new CellFormat                                          
            {
                FontId = 0,
                FillId = 0,
                BorderId = 1,
                ApplyBorder = true,
                ApplyAlignment = true,
                Alignment = new Alignment { Vertical = VerticalAlignmentValues.Center }
            },
            new CellFormat                                   
            {
                FontId = 2,
                FillId = 0,
                BorderId = 1,
                ApplyFont = true,
                ApplyBorder = true
            }
        );

        return new Stylesheet(fonts, fills, borders, cellFormats);
    }
}
