using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace services.CronJobs.EmaraReport;

/// <summary>
/// Builds the Emara report workbook: one right-to-left sheet with a frozen header row.
/// </summary>
public static class EmaraReportExcelBuilder
{
    public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private const string SheetName = "EmaraReport";
    private const uint HeaderStyle = 1;
    private const uint BodyStyle = 2;

    // The headers are kept exactly as the Emara sheet spells them.
    private static readonly (string Header, double Width)[] ColumnDefinitions =
    [
        ("رقم الطلب", 18),
        ("اسم الفاعلية", 45),
        ("اسم الجھة باللغة العربیة (الجهة المنظمة )", 40),
        ("اسم الجھة باللغة العربیة (الموقع)", 40),
        ("المنطقة الإدارية", 20),
        ("المدينة", 16),
        ("الهاتف الجوال (الجهة المنظمة )", 20),
        ("تاريخ بداية المعرض هجري", 16),
        ("تاريخ انتهاء المعرض هجري", 16),
        ("عدد المشاركين من داخل المملكة", 16),
        ("ساعة بداية الفعالية", 14),
        ("ساعة نهاية الفعالية", 14),
    ];

    public static byte[] Build(IReadOnlyList<EmaraReportRow> rows)
    {
        using var stream = new MemoryStream();

        using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
        {
            var workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = BuildStylesheet();

            var sheetData = new SheetData();
            sheetData.Append(BuildRow(1, ColumnDefinitions.Select(x => TextCell(x.Header, HeaderStyle))));

            uint rowIndex = 2;
            foreach (var row in rows)
            {
                sheetData.Append(
                    BuildRow(
                        rowIndex++,
                        [
                            TextCell(row.ApplicationNumber),
                            TextCell(row.EventName),
                            TextCell(row.OrganizerName),
                            TextCell(row.VenueName),
                            TextCell(row.Region),
                            TextCell(row.City),
                            // text, not a number, so the leading zero / "+966" survives
                            TextCell(row.OrganizerMobile),
                            TextCell(row.StartDateHijri),
                            TextCell(row.EndDateHijri),
                            NumberCell(row.LocalParticipants),
                            TextCell(FormatTime(row.StartTime)),
                            TextCell(FormatTime(row.EndTime)),
                        ]
                    )
                );
            }

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet(BuildSheetViews(), BuildColumns(), sheetData);

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(
                new Sheet
                {
                    Id = workbookPart.GetIdOfPart(worksheetPart),
                    SheetId = 1,
                    Name = SheetName,
                }
            );

            workbookPart.Workbook.Save();
        }

        return stream.ToArray();
    }

    /// <summary>
    /// 12-hour clock with an Arabic AM/PM marker, e.g. "8:00 ص" / "4:30 م".
    /// </summary>
    public static string? FormatTime(TimeOnly? time)
    {
        if (time is null)
            return null;

        var hour = time.Value.Hour % 12 == 0 ? 12 : time.Value.Hour % 12;
        var marker = time.Value.Hour < 12 ? "ص" : "م";

        return $"{hour}:{time.Value.Minute.ToString("00", CultureInfo.InvariantCulture)} {marker}";
    }

    private static Row BuildRow(uint rowIndex, IEnumerable<Cell> cells)
    {
        var row = new Row { RowIndex = rowIndex };
        var columnIndex = 0;

        foreach (var cell in cells)
        {
            cell.CellReference = $"{ColumnName(columnIndex++)}{rowIndex}";
            row.Append(cell);
        }

        return row;
    }

    private static Cell TextCell(string? value, uint style = BodyStyle) =>
        new()
        {
            DataType = CellValues.InlineString,
            InlineString = new InlineString(new Text(value?.Trim() ?? string.Empty)),
            StyleIndex = style,
        };

    private static Cell NumberCell(int? value) =>
        value is null
            ? new Cell { StyleIndex = BodyStyle }
            : new Cell
            {
                DataType = CellValues.Number,
                CellValue = new CellValue(value.Value),
                StyleIndex = BodyStyle,
            };

    /// <summary>
    /// 0 -> A, 25 -> Z, 26 -> AA.
    /// </summary>
    private static string ColumnName(int index)
    {
        var name = string.Empty;

        for (var i = index + 1; i > 0; i = (i - 1) / 26)
            name = (char)('A' + (i - 1) % 26) + name;

        return name;
    }

    private static SheetViews BuildSheetViews() =>
        new(
            new SheetView(
                new Pane
                {
                    VerticalSplit = 1,
                    TopLeftCell = "A2",
                    ActivePane = PaneValues.BottomLeft,
                    State = PaneStateValues.Frozen,
                },
                new Selection { Pane = PaneValues.BottomLeft }
            )
            {
                WorkbookViewId = 0,
                RightToLeft = true,
                TabSelected = true,
            }
        );

    private static Columns BuildColumns()
    {
        var columns = new Columns();

        for (uint i = 0; i < ColumnDefinitions.Length; i++)
        {
            columns.Append(
                new Column
                {
                    Min = i + 1,
                    Max = i + 1,
                    Width = ColumnDefinitions[i].Width,
                    CustomWidth = true,
                }
            );
        }

        return columns;
    }

    /// <summary>
    /// Style 0 is the default, 1 the header (bold, shaded, bordered, centered), 2 a bordered body cell.
    /// </summary>
    private static Stylesheet BuildStylesheet()
    {
        var fonts = new Fonts(
            new Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
            new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" })
        );

        // Excel requires the first two fills to be "none" and "gray125".
        var fills = new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
            new Fill(new PatternFill(new ForegroundColor { Rgb = "FFD9E1F2" }) { PatternType = PatternValues.Solid })
        );

        var borders = new Borders(
            new Border(),
            new Border(
                new LeftBorder { Style = BorderStyleValues.Thin },
                new RightBorder { Style = BorderStyleValues.Thin },
                new TopBorder { Style = BorderStyleValues.Thin },
                new BottomBorder { Style = BorderStyleValues.Thin },
                new DiagonalBorder()
            )
        );

        var cellFormats = new CellFormats(
            new CellFormat(),
            new CellFormat(
                new Alignment
                {
                    Horizontal = HorizontalAlignmentValues.Center,
                    Vertical = VerticalAlignmentValues.Center,
                    WrapText = true,
                }
            )
            {
                FontId = 1,
                FillId = 2,
                BorderId = 1,
                ApplyFont = true,
                ApplyFill = true,
                ApplyBorder = true,
                ApplyAlignment = true,
            },
            new CellFormat(new Alignment { Vertical = VerticalAlignmentValues.Center })
            {
                FontId = 0,
                FillId = 0,
                BorderId = 1,
                ApplyBorder = true,
                ApplyAlignment = true,
            }
        );

        return new Stylesheet(
            fonts,
            fills,
            borders,
            new CellStyleFormats(new CellFormat()),
            cellFormats,
            new CellStyles(new CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 })
        );
    }
}
