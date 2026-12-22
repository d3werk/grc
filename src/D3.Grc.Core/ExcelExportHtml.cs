using System.Net;
using System.Text;

namespace D3.Grc.Core;

public static partial class ExcelExport
{
    public static string Html(string title, IReadOnlyList<ExportSheet> sheets)
    {
        ValidateSheets(sheets);
        var context = ReportContext.From(sheets);
        var privacy = sheets.Any(sheet => sheet.Name == "VVT Exportkontext");
        var heading = privacy ? "Verzeichnis der Verarbeitungstätigkeiten" : "GRC-Bericht";
        if (!privacy && sheets.Count == 1 && sheets[0].Name == "Glossar")
            heading = "Glossar";
        var project = context.Project.Length > 0 ? context.Project : title;
        var html = new StringBuilder("""
            <!doctype html>
            <html lang="de">
            <head>
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            """);
        html.Append("<title>").Append(Escape(heading)).Append(" · ").Append(Escape(project)).Append("</title>")
            .Append(HtmlStyles).Append("""
            </head>
            <body>
            <div class="report-actions"><button type="button" onclick="window.print()">Drucken / PDF</button></div>
            <header class="report-header"><span class="brand">D3 GRC</span>
            """)
            .Append("<h1>").Append(Escape(heading)).Append("</h1><dl class=\"context\">");
        if (project.Length > 0 && project != heading)
            AppendField(html, "Projekt", project);
        if (context.Topic.Length > 0)
            AppendField(html, "Thema", context.Topic);
        if (context.Scope.Length > 0)
            AppendField(html, "Geltungsbereich", context.Scope);
        if (context.Search.Length > 0)
            AppendField(html, "Suche", context.Search);
        if (context.Timestamp is { } timestamp)
            AppendField(html, "Berichtsstand", timestamp.ToString("dd.MM.yyyy HH:mm 'UTC'", Invariant));
        html.Append("</dl></header><main>");
        foreach (var sheet in sheets)
        {
            html.Append("<section><h2>").Append(Escape(Heading(sheet.Name))).Append("</h2>");
            if (sheet.Rows.Count == 0)
                html.Append("<p class=\"empty\">Keine Einträge im Bericht.</p>");
            else if (IsContextSheet(sheet))
            {
                html.Append("<dl class=\"fields\">");
                foreach (var row in sheet.Rows)
                    AppendField(html, CellValue(row, 0), RenderValue(CellValue(row, 0), CellValue(row, 1)));
                html.Append("</dl>");
            }
            else if (sheet.Headers.Length <= 6)
                AppendTable(html, sheet);
            else if (sheet.Name == "VVT Fachbezüge" && sheet.Headers.Length == 11)
                AppendPrivacyRelations(html, sheet.Rows);
            else
                AppendRecords(html, sheet);
            html.Append("</section>");
        }
        html.Append("</main></body></html>");
        return html.ToString();
    }

    private static void AppendTable(StringBuilder html, ExportSheet sheet)
    {
        html.Append("<table><thead><tr>");
        foreach (var header in sheet.Headers)
            html.Append("<th scope=\"col\"").Append(NumberHeaders.Contains(header) ? " class=\"number\"" : "")
                .Append('>').Append(Escape(header)).Append("</th>");
        html.Append("</tr></thead><tbody>");
        foreach (var row in sheet.Rows)
        {
            html.Append("<tr>");
            for (var column = 0; column < sheet.Headers.Length; column++)
            {
                var header = sheet.Headers[column];
                html.Append("<td").Append(NumberHeaders.Contains(header) ? " class=\"number\"" : "")
                    .Append('>').Append(Escape(RenderValue(header, CellValue(row, column)))).Append("</td>");
            }
            html.Append("</tr>");
        }
        html.Append("</tbody></table>");
    }

    private static void AppendPrivacyRelations(StringBuilder html, List<string[]> rows)
    {
        foreach (var group in rows.GroupBy(row => CellValue(row, 0)))
        {
            var activity = group.First();
            html.Append("<article><h3>").Append(Escape(JoinValues(CellValue(activity, 1), CellValue(activity, 2))))
                .Append("</h3><p class=\"relation-context\">")
                .Append(Escape(JoinValues(CellValue(activity, 3), group.Key)))
                .Append("</p><table><thead><tr><th scope=\"col\">Bezugstyp</th><th scope=\"col\">Bezugsobjekt</th>")
                .Append("<th scope=\"col\">Status</th><th scope=\"col\">Freigabestand</th></tr></thead><tbody>");
            foreach (var link in group)
            {
                html.Append("<tr><td>").Append(Escape(CellValue(link, 4))).Append("</td><td>")
                    .Append(Escape(JoinValues(CellValue(link, 6), CellValue(link, 7))))
                    .Append("<small>").Append(Escape(JoinValues(CellValue(link, 8), CellValue(link, 5))))
                    .Append("</small></td><td>").Append(Escape(CellValue(link, 9))).Append("</td><td>")
                    .Append(Escape(CellValue(link, 10))).Append("</td></tr>");
            }
            html.Append("</tbody></table></article>");
        }

        static string JoinValues(string first, string second) => first.Length == 0 ? second : $"{first} · {second}";
    }

    private static void AppendRecords(StringBuilder html, ExportSheet sheet)
    {
        var titleColumn = Array.FindIndex(sheet.Headers, header => header is
            "Titel" or "Verarbeitungstätigkeit" or "Lieferant / Dienstleister" or "Risiko" or "Anforderung" or "Kontrolle");
        for (var index = 0; index < sheet.Rows.Count; index++)
        {
            var row = sheet.Rows[index];
            var title = titleColumn < 0 ? "" : CellValue(row, titleColumn);
            html.Append("<article><h3>").Append(Escape(title.Length > 0 ? title : $"Eintrag {index + 1}")).Append("</h3><dl class=\"fields\">");
            for (var column = 0; column < sheet.Headers.Length; column++)
            {
                var value = CellValue(row, column);
                if (value.Length > 0 && column != titleColumn)
                    AppendField(html, sheet.Headers[column], RenderValue(sheet.Headers[column], value));
            }
            html.Append("</dl></article>");
        }
    }

    private static void AppendField(StringBuilder html, string label, string value) =>
        html.Append(value.Length > 180 || value.Contains('\n') ? "<div class=\"full\"><dt>" : "<div><dt>")
            .Append(Escape(label)).Append("</dt><dd>").Append(Escape(value)).Append("</dd></div>");

    private static string RenderValue(string header, string value)
    {
        if (IsDateHeader(header) && TryDate(value, out var date))
            return date.ToString("dd.MM.yyyy", Invariant);
        if (header == "Stichtag UTC" && TryUtcTime(value, out var timestamp))
            return timestamp.UtcDateTime.ToString("dd.MM.yyyy HH:mm 'UTC'", Invariant);
        return value;
    }

    private static string Escape(string value) => WebUtility.HtmlEncode(CleanText(value));

    private static string Heading(string name) => name switch
    {
        "VVT Exportkontext" => "Berichtsumfang",
        "VVT Verantwortliche" => "Verarbeitungen als Verantwortlicher",
        "VVT Auftragsverarbeitung" => "Verarbeitungen als Auftragsverarbeiter",
        "VVT Rollenklärung" => "Verarbeitungen mit offener Rollenklärung",
        "VVT Fachbezüge" => "Fachbezüge zum Verarbeitungsverzeichnis",
        "Requirement" => "Anforderungen",
        "Control" => "Controls",
        "Risk" => "Risiken",
        "Measure" => "Maßnahmen",
        "OssComponent" => "Open-Source-Komponenten",
        "Audit" => "Audits",
        "Finding" => "Feststellungen",
        "Evidence" => "Nachweise",
        "AuditTests" => "Auditprüfungen",
        "Mappings" => "Zuordnungen",
        "ControlStatus" => "Bearbeitungsstand der Controls",
        "RequirementStatus" => "Bearbeitungsstand der Anforderungen",
        "FindingStatus" => "Bearbeitungsstand der Feststellungen",
        _ => DesktopModules.Specs.GetValueOrDefault(name)?.Title ?? name
    };

    private const string HtmlStyles = """
        <style>
          @page { size: A4; margin: 15mm 15mm 17mm; @bottom-right { content: "Seite " counter(page) " von " counter(pages); font: 9pt Arial, sans-serif; color: #536157; } }
          :root { color: #263329; background: #f0f4ef; font: 15px/1.5 "Segoe UI", Arial, sans-serif; }
          body { max-width: 930px; margin: 0 auto; padding: 2rem; background: white; }
          .report-header { border-top: 5px solid #355841; border-bottom: 1px solid #aebfae; padding: 1rem 0; margin-bottom: 1.8rem; }
          .report-actions { display: flex; justify-content: flex-end; margin-bottom: 1rem; }
          .report-actions button { padding: .5em .9em; border: 0; border-radius: .35em; color: white; background: #355841; font: inherit; cursor: pointer; }
          .brand { display: inline-block; font-size: .83em; font-weight: 700; color: #355841; letter-spacing: .08em; }
          h1, h2, h3 { line-height: 1.25; break-after: avoid-page; margin: 0; }
          h1 { font-size: 2.15em; margin: .25em 0 .4em; }
          h2 { font-size: 1.45em; border-bottom: 1px solid #aebfae; padding-bottom: .35em; }
          h3 { font-size: 1.12em; color: #30573d; margin-bottom: .25em; }
          section { margin: 1.65rem 0 0; }
          article { padding: .8rem 0; border-bottom: 1px solid #b7c7b7; }
          .context { display: flex; flex-wrap: wrap; gap: .6rem 1.5rem; margin: 0; }
          .context dt, .empty { color: #536157; }
          .context dt { font-size: .88em; }
          .context dd { font-weight: 600; }
          .relation-context { color: #536157; margin: 0; break-after: avoid-page; }
          .fields { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 0 1.4em; margin: .4rem 0 0; }
          .fields .full { grid-column: 1 / -1; }
          .fields div { padding: .3em 0; border-bottom: 1px solid #e3ebe3; }
          .fields div:not(.full) { break-inside: avoid-page; }
          .fields dt { font-weight: 600; color: #30573d; break-after: avoid-page; }
          dd { margin: 0; }
          dd, td, th { white-space: pre-wrap; overflow-wrap: anywhere; orphans: 3; widows: 3; }
          table { width: 100%; margin-top: .65rem; border-collapse: collapse; table-layout: auto; font-size: .94em; }
          thead { display: table-header-group; }
          tr { break-inside: avoid-page; }
          th, td { padding: .38em .6em; border-bottom: 1px solid #d6e0d6; text-align: left; vertical-align: top; }
          th { background: #e3ede2; color: #284534; }
          td small { display: block; color: #536157; }
          tbody tr:nth-child(even) { background: #f4f7f3; }
          .number { text-align: right; font-variant-numeric: tabular-nums; }
          @media screen and (max-width: 650px) {
            body { padding: 1rem; }
            .fields { grid-template-columns: minmax(0, 1fr); }
          }
          @media print {
            :root { background: white; font-size: 10.5pt; }
            body { max-width: none; margin: 0; padding: 0; }
            .report-actions { display: none; }
            .report-header { break-inside: avoid-page; }
            th, tbody tr:nth-child(even) { print-color-adjust: exact; }
          }
        </style>
        """;
}
