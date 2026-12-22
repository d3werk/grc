using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace D3.Grc.Core;

public static partial class ExcelExport
{
    private static readonly XNamespace Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private static readonly XNamespace Office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private static readonly XNamespace Package = "http://schemas.openxmlformats.org/package/2006/relationships";
    private static readonly XNamespace Content = "http://schemas.openxmlformats.org/package/2006/content-types";
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private static readonly HashSet<string> NumberHeaders = new(StringComparer.Ordinal)
    {
        "Anzahl", "Version", "Aktuelle Version", "Zuletzt veröffentlichte Version", "Risikodatensatzversion",
        "Eintritt (Ausgangsrisiko)", "Auswirkung (Ausgangsrisiko)", "Risikowert (Ausgangsrisiko)",
        "Eintritt (Restrisiko)", "Auswirkung (Restrisiko)", "Risikowert (Restrisiko)"
    };

    private static readonly HashSet<string> DateHeaders = new(StringComparer.Ordinal)
    {
        "Termin", "Gültig bis", "Erhoben", "Nächste Prüfung", "Geändert am (UTC)", "Bewertungsstichtag",
        "Wirksam ab", "Letzte Vertrags- und Dienstleisterprüfung", "Letzte Nachprüfung",
        "Letzte Prüfung eines Löschlaufs", "Nächste Prüfung der Aufbewahrungssperre", "Vertragsbeginn",
        "Ende der aktuellen Laufzeit", "Nächster Kündigungsstichtag", "Nächster Prüftermin", "Entscheidungsfrist"
    };

    public static byte[] Build(IReadOnlyList<ExportSheet> sheets)
    {
        ValidateSheets(sheets);
        var context = ReportContext.From(sheets);
        using var buffer = new MemoryStream();
        using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, true))
        {
            var types = new XElement(Content + "Types",
                new XElement(Content + "Default", new XAttribute("Extension", "rels"),
                    new XAttribute("ContentType", "application/vnd.openxmlformats-package.relationships+xml")),
                new XElement(Content + "Default", new XAttribute("Extension", "xml"),
                    new XAttribute("ContentType", "application/xml")),
                TypeOverride("xl/workbook.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"),
                TypeOverride("xl/styles.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"),
                TypeOverride("docProps/core.xml", "application/vnd.openxmlformats-package.core-properties+xml"));
            WritePart(zip, "_rels/.rels", new XElement(Package + "Relationships",
                Relationship("rId1", Office.NamespaceName + "/officeDocument", "xl/workbook.xml"),
                Relationship("rId2", Package.NamespaceName + "/metadata/core-properties", "docProps/core.xml")));

            var book = new XElement(Main + "workbook", new XAttribute(XNamespace.Xmlns + "r", Office),
                new XElement(Main + "bookViews", new XElement(Main + "workbookView")));
            var bookSheets = new XElement(Main + "sheets");
            var printNames = new XElement(Main + "definedNames");
            var bookRelationships = new XElement(Package + "Relationships");
            for (var index = 0; index < sheets.Count; index++)
            {
                var sheet = sheets[index];
                var position = index + 1;
                var name = SheetName(sheet.Name, position);
                var sheetPath = $"worksheets/sheet{position}.xml";
                var relationshipId = $"rId{position}";
                bookSheets.Add(new XElement(Main + "sheet", new XAttribute("name", name),
                    new XAttribute("sheetId", position), new XAttribute(Office + "id", relationshipId)));
                bookRelationships.Add(Relationship(relationshipId, Office.NamespaceName + "/worksheet", sheetPath));
                types.Add(TypeOverride($"xl/{sheetPath}", "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"));

                var reference = $"'{name.Replace("'", "''", StringComparison.Ordinal)}'!";
                var repeatColumns = IdentityColumns(sheet);
                var repeat = reference + "$1:$1";
                if (repeatColumns > 0)
                    repeat += "," + reference + "$A:$" + Column(repeatColumns - 1);
                printNames.Add(PrintName("_xlnm.Print_Titles", index, repeat),
                    PrintName("_xlnm.Print_Area", index, reference + "$A$1:$" + Column(sheet.Headers.Length - 1) + "$" + (sheet.Rows.Count + 1)));
                WriteWorksheet(zip, $"xl/{sheetPath}", sheet, context, repeatColumns);
            }
            book.Add(bookSheets, printNames);
            bookRelationships.Add(Relationship($"rId{sheets.Count + 1}", Office.NamespaceName + "/styles", "styles.xml"));
            WritePart(zip, "xl/workbook.xml", book);
            WritePart(zip, "xl/_rels/workbook.xml.rels", bookRelationships);
            WritePart(zip, "xl/styles.xml", WorkbookStyles());
            WritePart(zip, "docProps/core.xml", WorkbookProperties(context));
            WritePart(zip, "[Content_Types].xml", types);
        }
        return buffer.ToArray();
    }

    private static void WriteWorksheet(ZipArchive zip, string path, ExportSheet sheet, ReportContext context, int repeatColumns)
    {
        var widths = ColumnWidths(sheet);
        var extent = $"A1:{Column(sheet.Headers.Length - 1)}{sheet.Rows.Count + 1}";
        var scrollCell = $"{Column(repeatColumns)}2";
        var paneName = repeatColumns > 0 ? "bottomRight" : "bottomLeft";
        var pane = new XElement(Main + "pane", new XAttribute("ySplit", 1), new XAttribute("topLeftCell", scrollCell),
            new XAttribute("activePane", paneName), new XAttribute("state", "frozen"));
        if (repeatColumns > 0)
            pane.Add(new XAttribute("xSplit", repeatColumns));

        using var stream = zip.CreateEntry(path, CompressionLevel.Fastest).Open();
        using var writer = XmlWriter.Create(stream, new XmlWriterSettings { NewLineHandling = NewLineHandling.Entitize });
        writer.WriteStartDocument(true);
        writer.WriteStartElement("worksheet", Main.NamespaceName);
        var landscape = widths.Sum() > 84;
        var paginateColumns = widths.Sum() > 208;
        Element("sheetPr", new XElement(Main + "pageSetUpPr", new XAttribute("fitToPage", paginateColumns ? 0 : 1)));
        Element("dimension", new XAttribute("ref", extent));
        var view = new XElement(Main + "sheetView", new XAttribute("showGridLines", 0), new XAttribute("workbookViewId", 0), pane);
        if (repeatColumns > 0)
            view.Add(new XElement(Main + "selection", new XAttribute("pane", "topRight")),
                new XElement(Main + "selection", new XAttribute("pane", "bottomLeft")));
        view.Add(new XElement(Main + "selection", new XAttribute("pane", paneName),
            new XAttribute("activeCell", scrollCell), new XAttribute("sqref", scrollCell)));
        Element("sheetViews", view);
        Element("sheetFormatPr", new XAttribute("defaultRowHeight", 19));
        Element("cols", widths.Select((width, column) => new XElement(Main + "col",
            new XAttribute("min", column + 1), new XAttribute("max", column + 1),
            new XAttribute("width", width), new XAttribute("customWidth", 1))));

        writer.WriteStartElement("sheetData", Main.NamespaceName);
        Element("row", new XAttribute("r", 1), new XAttribute("ht", RowHeight(sheet.Headers, widths, 30)), new XAttribute("customHeight", 1),
            sheet.Headers.Select((value, column) => TextCell($"{Column(column)}1", value, 1)));
        var contextSheet = IsContextSheet(sheet);
        for (var index = 0; index < sheet.Rows.Count; index++)
        {
            var row = sheet.Rows[index];
            var rowNumber = index + 2;
            Element("row", new XAttribute("r", rowNumber), new XAttribute("ht", RowHeight(row, widths, 21)), new XAttribute("customHeight", 1),
                sheet.Headers.Select((header, column) => DataCell($"{Column(column)}{rowNumber}",
                    header, CellValue(row, column), contextSheet ? CellValue(row, 0) : "", column, index % 2 == 1)));
        }
        writer.WriteEndElement();

        if (sheet.Rows.Count > 0 && !contextSheet)
            Element("autoFilter", new XAttribute("ref", extent));
        Element("printOptions", new XAttribute("horizontalCentered", paginateColumns ? 0 : 1));
        Element("pageMargins", new XAttribute("left", 0.38), new XAttribute("right", 0.38),
            new XAttribute("top", 0.64), new XAttribute("bottom", 0.54), new XAttribute("header", 0.26), new XAttribute("footer", 0.24));
        Element("pageSetup", new XAttribute("paperSize", 9),
            new XAttribute("orientation", landscape ? "landscape" : "portrait"),
            paginateColumns
                ? new XAttribute[] { new("scale", 78), new("pageOrder", "overThenDown") }
                : new XAttribute[] { new("fitToWidth", 1), new("fitToHeight", 0) });
        var project = PrintText(context.Project.Length > 0 ? context.Project : "D3 GRC");
        var scope = PrintText(context.Scope);
        var date = context.Timestamp is { } timestamp ? timestamp.ToString("dd.MM.yyyy HH:mm 'UTC'", Invariant) : "";
        Element("headerFooter",
            new XElement(Main + "oddHeader", $"&L&B{project}&B&C{PrintText(sheet.Name)}&R{scope}"),
            new XElement(Main + "oddFooter", $"&L{date}&RSeite &P von &N"));
        writer.WriteEndElement();
        writer.WriteEndDocument();

        void Element(string name, params object?[] children) => new XElement(Main + name, children).WriteTo(writer);
    }

    private static XElement DataCell(string reference, string header, string value, string contextLabel, int column, bool banded)
    {
        if (column == 1 && contextLabel == "Stichtag UTC" && TryUtcTime(value, out var timestamp))
            return TypedCell(reference, timestamp.UtcDateTime.ToOADate().ToString("R", Invariant), banded ? 9 : 8);
        if (IsDateHeader(header) && TryDate(value, out var date) && date.Year >= 1900)
        {
            var serial = date.ToDateTime(TimeOnly.MinValue).ToOADate();
            if (date < new DateOnly(1900, 3, 1))
                serial--;
            return TypedCell(reference, serial.ToString(Invariant), banded ? 5 : 2);
        }
        if (NumberHeaders.Contains(header) && long.TryParse(value, NumberStyles.AllowLeadingSign, Invariant, out var number)
            && value.Length <= 15)
            return TypedCell(reference, number.ToString(Invariant), banded ? 6 : 4);
        var style = column == 0 && contextLabel.Length > 0 ? 7 : banded ? 3 : 0;
        return TextCell(reference, value, style);
    }

    private static XElement TypedCell(string reference, string value, int style) =>
        new(Main + "c", new XAttribute("r", reference), new XAttribute("s", style), new XElement(Main + "v", value));

    private static XElement TextCell(string reference, string value, int style) =>
        new(Main + "c", new XAttribute("r", reference), new XAttribute("s", style), new XAttribute("t", "inlineStr"),
            new XElement(Main + "is", new XElement(Main + "t", new XAttribute(XNamespace.Xml + "space", "preserve"),
                SpreadsheetText(CleanText(value, 32_767)))));

    private static double[] ColumnWidths(ExportSheet sheet) => sheet.Headers.Select((header, column) =>
    {
        if (IsContextSheet(sheet))
            return column == 0 ? 36 : 78.0;
        if (IsDateHeader(header))
            return 15;
        if (header == "ID" || header.EndsWith("-ID", StringComparison.Ordinal) || header == "SHA256")
            return 33;
        if (header.Contains("Zeitzone", StringComparison.OrdinalIgnoreCase))
            return 34;
        if (NumberHeaders.Contains(header))
            return Math.Clamp(header.Length / 2.0 + 1, 11, 23);
        var content = sheet.Rows.Take(120).Select(row => LongestLine(CellValue(row, column))).Order().ToArray();
        var typical = content.Length == 0 ? 0 : content[(content.Length - 1) * 9 / 10];
        var prose = header.Contains("Beschreibung", StringComparison.OrdinalIgnoreCase)
            || header.Contains("Begründung", StringComparison.OrdinalIgnoreCase)
            || header.Contains("Definition", StringComparison.OrdinalIgnoreCase)
            || header.Contains("Maßnahmen", StringComparison.OrdinalIgnoreCase);
        return Math.Clamp(Math.Max(header.Length + 3, typical + 4), prose ? 35 : 12, prose ? 65 : 48);
    }).ToArray();

    private static int LongestLine(string value) =>
        value.Length > 1_000 ? 1_000 : value.Split('\n').Max(line => line.Length);

    private static int RowHeight(string[] row, double[] widths, int minimum)
    {
        var lines = widths.Select((width, column) =>
        {
            var value = CellValue(row, column);
            if (value.Length > 4_000)
                return 22;
            return value.Split('\n').Sum(line => Math.Max(1, (int)Math.Ceiling(line.Length / Math.Max(6, width - 3))));
        }).Max();
        return Math.Clamp(9 + 14 * lines, minimum, 318);
    }

    private static int IdentityColumns(ExportSheet sheet)
    {
        if (sheet.Headers.Length < 7)
            return 0;
        if (sheet.Headers[1] is "Code" or "VVT-Code")
            return 2;
        return sheet.Headers[0] == "ID" || sheet.Headers[0].EndsWith("-ID", StringComparison.Ordinal) ? 1 : 0;
    }

    private static void ValidateSheets(IReadOnlyList<ExportSheet> sheets)
    {
        if (sheets.Count is < 1 or > 100 || sheets.Any(sheet => sheet.Headers.Length is < 1 or > 100 || sheet.Rows.Count > 100_000))
            throw new ArgumentException("Exportumfang überschritten.", nameof(sheets));
    }

    private static bool IsContextSheet(ExportSheet sheet) => sheet.Name is "Exportkontext" or "VVT Exportkontext";
    private static string CellValue(string[] row, int column) => column < row.Length ? row[column] ?? "" : "";
    private static bool IsDateHeader(string header) => DateHeaders.Contains(header)
        || header.StartsWith("Datum ", StringComparison.Ordinal) || header.EndsWith("datum", StringComparison.Ordinal)
        || header.EndsWith(" am", StringComparison.Ordinal);
    private static bool TryDate(string value, out DateOnly date) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", Invariant, DateTimeStyles.None, out date);
    private static bool TryUtcTime(string value, out DateTimeOffset timestamp)
    {
        timestamp = default;
        return value.Length >= 20 && value[10] == 'T'
            && (value.EndsWith('Z') || value[^6] is '+' or '-')
            && DateTimeOffset.TryParse(value, Invariant, DateTimeStyles.None, out timestamp);
    }

    private sealed record ReportContext(string Project, string Scope, string Topic, string Search, DateTimeOffset? Timestamp)
    {
        public static ReportContext From(IReadOnlyList<ExportSheet> sheets)
        {
            var context = sheets.FirstOrDefault(IsContextSheet);
            if (context is null)
                return new("", "", "", "", null);

            string Read(string label) => context.Rows.Where(row => CellValue(row, 0) == label)
                .Select(row => CellValue(row, 1)).FirstOrDefault() ?? "";

            var scope = Read("Geltungsbereich");
            if (scope.Length == 0)
                scope = Read("Scope");
            if (scope == "Alle Scopes")
                scope = "Alle Geltungsbereiche";
            var topic = Read("Thema");
            topic = CompanyPlanning.TopicLabels.GetValueOrDefault(topic, topic);
            return new(Read("Projekt"), scope, topic, Read("Suche"),
                TryUtcTime(Read("Stichtag UTC"), out var timestamp) ? timestamp.ToUniversalTime() : null);
        }
    }

    private static string Column(int index)
    {
        var result = "";
        do
        {
            result = (char)('A' + index % 26) + result;
            index = index / 26 - 1;
        } while (index >= 0);
        return result;
    }

    private static string CleanText(string value, int limit = int.MaxValue)
    {
        var text = new StringBuilder(Math.Min(value.Length, limit));
        for (var index = 0; index < value.Length && text.Length < limit; index++)
        {
            var character = value[index];
            if (char.IsHighSurrogate(character) && index + 1 < value.Length && char.IsLowSurrogate(value[index + 1]))
            {
                if (text.Length + 2 > limit)
                    break;
                text.Append(character).Append(value[++index]);
            }
            else if (XmlConvert.IsXmlChar(character))
                text.Append(character);
        }
        return text.ToString();
    }

    private static string SpreadsheetText(string value)
    {
        if (!value.Contains("_x", StringComparison.Ordinal))
            return value;
        var text = new StringBuilder(value.Length);
        for (var index = 0; index < value.Length; index++)
        {
            if (value[index] == '_' && index + 6 < value.Length && value[index + 1] == 'x' && value[index + 6] == '_'
                && value.AsSpan(index + 2, 4).IndexOfAnyExcept("0123456789abcdefABCDEF") < 0)
                text.Append("_x005F_");
            else
                text.Append(value[index]);
        }
        return text.ToString();
    }

    private static string SheetName(string name, int index)
    {
        var prefix = $"{index} ";
        var title = CleanText(new string(name.Where(character => !"[]:*?/\\\t\r\n".Contains(character)).ToArray()),
            31 - prefix.Length).Trim().Trim('\'');
        return prefix + (title.Length == 0 ? "Blatt" : title);
    }

    private static string PrintText(string value) => CleanText(value.Replace('\n', ' ').Replace('\r', ' '), 46)
        .Replace("&", "&&", StringComparison.Ordinal);
    private static XElement TypeOverride(string name, string contentType) => new(Content + "Override",
        new XAttribute("PartName", "/" + name), new XAttribute("ContentType", contentType));
    private static XElement Relationship(string id, string type, string target) => new(Package + "Relationship",
        new XAttribute("Id", id), new XAttribute("Type", type), new XAttribute("Target", target));
    private static XElement PrintName(string name, int index, string expression) => new(Main + "definedName",
        new XAttribute("name", name), new XAttribute("localSheetId", index), expression);

    private static void WritePart(ZipArchive zip, string path, XElement document)
    {
        using var stream = zip.CreateEntry(path, CompressionLevel.Fastest).Open();
        new XDocument(new XDeclaration("1.0", "utf-8", "yes"), document).Save(stream);
    }

    private static XElement WorkbookProperties(ReportContext context)
    {
        XNamespace core = "http://schemas.openxmlformats.org/package/2006/metadata/core-properties";
        XNamespace dc = "http://purl.org/dc/elements/1.1/";
        XNamespace terms = "http://purl.org/dc/terms/";
        XNamespace instance = "http://www.w3.org/2001/XMLSchema-instance";
        var document = new XElement(core + "coreProperties",
            new XAttribute(XNamespace.Xmlns + "cp", core), new XAttribute(XNamespace.Xmlns + "dc", dc),
            new XAttribute(XNamespace.Xmlns + "dcterms", terms), new XAttribute(XNamespace.Xmlns + "xsi", instance),
            new XElement(dc + "title", context.Project.Length > 0 ? CleanText(context.Project) : "D3 GRC"),
            new XElement(dc + "subject", CleanText(context.Scope)), new XElement(dc + "creator", "D3 GRC"));
        if (context.Timestamp is { } timestamp)
            document.Add(new XElement(terms + "created", new XAttribute(instance + "type", "dcterms:W3CDTF"),
                timestamp.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", Invariant)));
        return document;
    }
}
