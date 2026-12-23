using System.Globalization;
using System.Text;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPC.Plc.Communication.Core;
using Microsoft.VisualBasic.FileIO;

namespace IPCClient;

// 两种表格共用列定义。只交换点位配置，不包含采样值或写入指令。
internal static class PointTable
{
    internal const int MaxPoints = 100_000;
    private static readonly string[] Headers = ["名称", "地址", "数据类型", "长度", "元素偏移", "采集周期(ms)"];
    private static readonly Dictionary<string, PlcDataType> Types = Enum.GetNames(typeof(PlcDataType))
        .ToDictionary(name => name, name => (PlcDataType)Enum.Parse(typeof(PlcDataType), name), StringComparer.OrdinalIgnoreCase);

    internal static List<PointDefinition> Read(Stream input, bool excel)
    {
        var points = new List<PointDefinition>();
        int[]? columns = null;
        foreach (var (number, cells) in excel ? ExcelRows(input) : CsvRows(input))
        {
            if (cells.All(string.IsNullOrWhiteSpace)) continue;
            if (columns == null)
            {
                columns = MapHeaders(cells, number);
                continue;
            }

            string Field(int index)
            {
                int column = columns[index];
                return column >= 0 && column < cells.Length ? cells[column].Trim() : "";
            }
            int Integer(int index, int fallback)
            {
                var value = Field(index);
                if (value.Length == 0) return fallback;
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)) return n;
                throw new InvalidDataException($"第 {number} 行的“{Headers[index]}”应为整数。");
            }

            if (points.Count >= MaxPoints) throw new InvalidDataException("单次最多导入 100000 个点位。");
            var name = Field(0);
            var address = Field(1);
            if (address.Length == 0) throw new InvalidDataException($"第 {number} 行缺少地址。");
            if (!Types.TryGetValue(Field(2), out var type))
                throw new InvalidDataException($"第 {number} 行的数据类型无效，请填写 Int16、Float 等类型名。");
            points.Add(new PointDefinition(name.Length == 0 ? address : name, address, type,
                Integer(3, 1), Integer(4, 0), Integer(5, 0)));
        }
        if (columns == null) throw new InvalidDataException("点表缺少表头，请先导出模板。");
        return points;
    }

    private static int[] MapHeaders(string[] cells, long number)
    {
        var columns = Enumerable.Repeat(-1, Headers.Length).ToArray();
        for (int i = 0; i < cells.Length; i++)
        {
            int field = cells[i].Trim().ToLowerInvariant().Replace(" ", "").Replace("_", "")
                .Replace('（', '(').Replace('）', ')') switch
            {
                "名称" or "点位名称" or "标签名称" or "name" or "tagname" => 0,
                "地址" or "点位地址" or "标签地址" or "address" => 1,
                "数据类型" or "类型" or "type" or "datatype" => 2,
                "长度" or "元素个数" or "length" => 3,
                "元素偏移" or "偏移" or "offset" or "elementoffset" => 4,
                "采集周期(ms)" or "采集周期" or "周期" or "周期(ms)" or "周期ms"
                    or "period" or "periodms" or "scanratems" => 5,
                _ => -1
            };
            if (field < 0) continue;
            if (columns[field] >= 0) throw new InvalidDataException($"第 {number} 行有重复的“{Headers[field]}”列。");
            columns[field] = i;
        }
        if (columns[1] < 0 || columns[2] < 0)
            throw new InvalidDataException($"第 {number} 行表头必须包含“地址”和“数据类型”。");
        return columns;
    }

    internal static void Write(Stream output, bool excel, IReadOnlyList<PointDefinition> points)
    {
        if (points.Count > MaxPoints) throw new InvalidDataException("单次最多导出 100000 个点位。");
        if (excel)
        {
            WriteExcel(output, points);
            return;
        }
        using var writer = new StreamWriter(output, new UTF8Encoding(true, true), 4096, true);
        foreach (var fields in Fields(points)) writer.WriteLine(string.Join(",", fields.Select(CsvField)));
    }

    private static IEnumerable<string[]> Fields(IReadOnlyList<PointDefinition> points)
    {
        yield return Headers;
        foreach (var point in points)
            yield return [point.Name, point.Address, point.Type.ToString(), point.Length.ToString(CultureInfo.InvariantCulture),
                point.Offset.ToString(CultureInfo.InvariantCulture), point.Period.ToString(CultureInfo.InvariantCulture)];
    }

    // CSV 中仅加双引号不能阻止 Excel 解析公式。对危险前缀和原有单引号做可逆转义。
    private static bool NeedsEscape(string text) => text.Length > 0 && "'=+-@\t\r\n".IndexOf(text[0]) >= 0;

    private static string CsvField(string text) =>
        (NeedsEscape(text) ? "\"'" : "\"") + text.Replace("\"", "\"\"") + "\"";

    private static IEnumerable<(long, string[])> CsvRows(Stream input)
    {
        using var csv = new TextFieldParser(input, new UTF8Encoding(false, true), true, true)
        {
            HasFieldsEnclosedInQuotes = true, TrimWhiteSpace = false
        };
        csv.SetDelimiters(",");
        while (!csv.EndOfData)
        {
            var number = csv.LineNumber;
            string[]? fields;
            try { fields = csv.ReadFields(); }
            catch (MalformedLineException ex)
            {
                throw new InvalidDataException($"CSV 第 {ex.LineNumber} 行格式错误，请检查引号及逗号。");
            }
            if (fields == null) break;
            for (int i = 0; i < fields.Length; i++)
                if (fields[i].StartsWith("'", StringComparison.Ordinal) && NeedsEscape(fields[i].Substring(1)))
                    fields[i] = fields[i].Substring(1);
            yield return (number, fields);
        }
    }

    // 逐行读取，避免将整张工作表加载为对象树。引用共享字符串时按索引取值。
    private static IEnumerable<T> Elements<T>(OpenXmlPart part) where T : OpenXmlElement
    {
        using var reader = OpenXmlReader.Create(part);
        while (reader.Read())
            if (reader.IsStartElement && reader.ElementType == typeof(T)) yield return (T)reader.LoadCurrentElement()!;
    }

    private static IEnumerable<(long, string[])> ExcelRows(Stream input)
    {
        using var document = SpreadsheetDocument.Open(input, false, new OpenSettings { MaxCharactersInPart = 64_000_000 });
        var workbook = document.WorkbookPart;
        var id = workbook?.Workbook.Sheets?.Elements<Sheet>().FirstOrDefault()?.Id?.Value;
        if (workbook == null || id == null || workbook.GetPartById(id) is not WorksheetPart sheet)
            throw new InvalidDataException("Excel 文件的第一张表必须是点位工作表。");

        var strings = new List<string>();
        if (workbook.SharedStringTablePart is { } shared)
            foreach (var item in Elements<SharedStringItem>(shared))
            {
                if (strings.Count >= 1_000_000) throw new InvalidDataException("工作簿过大，请单独保存点位工作表。");
                strings.Add(item.InnerText);
            }

        long number = 0;
        foreach (var row in Elements<Row>(sheet))
        {
            number = row.RowIndex?.Value ?? number + 1;
            var fields = new List<string>();
            foreach (var cell in row.Elements<Cell>())
            {
                var kind = cell.DataType?.Value;
                if (cell.CellFormula != null || kind == CellValues.Error)
                    throw new InvalidDataException($"第 {number} 行包含公式或错误值，请先粘贴为纯值。");
                var value = cell.InlineString?.InnerText ?? cell.CellValue?.Text ?? "";
                if (kind == CellValues.SharedString)
                {
                    if (!int.TryParse(value, out int index) || index < 0 || index >= strings.Count)
                        throw new InvalidDataException($"第 {number} 行引用的文本不存在。");
                    value = strings[index];
                }
                // Excel 可能省略空单元格，必须按 A、B、C 等列号对齐。
                int column = 0;
                foreach (char c in cell.CellReference?.Value ?? "")
                {
                    if (c < 'A' || c > 'Z') break;
                    column = column * 26 + c - 'A' + 1;
                    if (column > 16384) throw new InvalidDataException($"第 {number} 行列号无效。");
                }
                if (column != 0 && column <= fields.Count)
                    throw new InvalidDataException($"第 {number} 行的单元格列号重复或顺序错误。");
                while (fields.Count < column - 1) fields.Add("");
                fields.Add(value);
            }
            yield return (number, fields.ToArray());
        }
    }

    private static void WriteExcel(Stream output, IReadOnlyList<PointDefinition> points)
    {
        using var document = SpreadsheetDocument.Create(output, SpreadsheetDocumentType.Workbook);
        var workbook = document.AddWorkbookPart();
        // 将地址列设为文本格式，新填入的线圈地址也能保留前导零。
        var styles = workbook.AddNewPart<WorkbookStylesPart>();
        styles.Stylesheet = new Stylesheet(
            new Fonts(new DocumentFormat.OpenXml.Spreadsheet.Font(), new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold())) { Count = 2 },
            new Fills(new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 })) { Count = 2 },
            new Borders(new Border()) { Count = 1 },
            new CellStyleFormats(new CellFormat()) { Count = 1 },
            new CellFormats(new CellFormat(),
                new CellFormat { NumberFormatId = 49, ApplyNumberFormat = true },
                new CellFormat { FontId = 1, ApplyFont = true }) { Count = 3 },
            new CellStyles(new CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 }) { Count = 1 });
        var sheet = workbook.AddNewPart<WorksheetPart>();
        workbook.Workbook = new Workbook(new Sheets(new Sheet
        {
            Name = "监控点位", SheetId = 1U, Id = workbook.GetIdOfPart(sheet)
        }));
        using var writer = OpenXmlWriter.Create(sheet);
        writer.WriteStartElement(new Worksheet());
        writer.WriteElement(new SheetViews(new SheetView(new Pane
        {
            VerticalSplit = 1D, TopLeftCell = "A2", State = PaneStateValues.Frozen, ActivePane = PaneValues.BottomLeft
        }) { WorkbookViewId = 0U }));
        writer.WriteElement(new Columns(
            new Column { Min = 1U, Max = 2U, Width = 32, CustomWidth = true, Style = 1 },
            new Column { Min = 3U, Max = 6U, Width = 19, CustomWidth = true }));
        writer.WriteStartElement(new SheetData());
        uint row = 0;
        foreach (var fields in Fields(points))
        {
            writer.WriteStartElement(new Row { RowIndex = ++row });
            for (int i = 0; i < fields.Length; i++)
            {
                // 文本地址保留 Modbus 等协议中的前导零。
                var cell = row == 1 || i < 3
                    ? new Cell(new InlineString(new Text(fields[i]))) { DataType = CellValues.InlineString }
                    : new Cell(new CellValue(fields[i])) { DataType = CellValues.Number };
                if (row == 1) cell.StyleIndex = 2;
                else if (i < 2) cell.StyleIndex = 1;
                cell.CellReference = $"{(char)('A' + i)}{row}";
                writer.WriteElement(cell);
            }
            writer.WriteEndElement();
        }
        writer.WriteEndElement();
        writer.WriteElement(new AutoFilter { Reference = $"A1:F{row}" });
        writer.WriteEndElement();
    }
}
