using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using D3.Grc.Core;

namespace D3.Grc.Desktop;

public sealed partial class MainWindow
{
    private static readonly CultureInfo PrivacyCulture = CultureInfo.GetCultureInfo("de-DE");
    private static readonly string[] PrivacyRegisterKinds =
    [
        PrivacyProcessing.Processing, PrivacyProcessing.Assessment, PrivacyCases.Request, PrivacyCases.Incident,
        PrivacyProviders.Processor, PrivacyProviders.Transfer, PrivacyProviders.Retention
    ];

    private sealed record PrivacyAppointment(Entry Entry, string Label, DateOnly? Day, DateTimeOffset? Time)
    {
        public string Display => Time?.ToString("dd.MM.yyyy HH:mm zzz", PrivacyCulture)
            ?? Day!.Value.ToString("dd.MM.yyyy", PrivacyCulture);

        public bool IsOverdue(DateOnly today, DateTimeOffset now) => Time is { } time ? time < now : Day < today;
        public bool IsUpcoming(DateOnly today, DateTimeOffset now) =>
            !IsOverdue(today, now) && (Time is { } time ? time <= now.AddDays(7) : Day <= today.AddDays(7));
    }

    private async Task<Control> PrivacyOverviewPage()
    {
        var records = await _workspace.PrivacyModuleRowsAsync();
        if (_searchValue.Length > 0)
            records = records.Where(row => Matches(row.Entry) || row.Fields.Values.Any(value =>
                value.Contains(_searchValue, StringComparison.CurrentCultureIgnoreCase))).ToList();
        var byKind = records.ToLookup(row => row.Entry.Kind);
        var today = DateOnly.FromDateTime(DateTime.Today);
        var now = DateTimeOffset.UtcNow;
        var terms = records.Select(PrivacyDue).OfType<PrivacyAppointment>()
            .OrderBy(item => item.Time ?? new DateTimeOffset(item.Day!.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero))
            .ToArray();
        var overdue = terms.Count(item => item.IsOverdue(today, now));
        var upcoming = terms.Count(item => item.IsUpcoming(today, now));
        int Open(string kind) => byKind[kind].Count(row => !PrivacyClosed(row.Entry));

        var hero = Ui.Card(Ui.Stack(
            Ui.Row(Ui.IconBadge(Glyph.Shield, Ui.SoftGreen, Ui.Green, 40), Ui.Heading("Datenschutzmanagement", 25)),
            Ui.Secondary("Projektweit · Verarbeitungen, Datenschutzfälle und Wiedervorlagen im geöffneten Mandanten.", 14),
            Ui.Row(Button("VVT öffnen", () => OpenModuleEntryAsync(PrivacyProcessing.Processing), true, glyph: Glyph.Documents),
                Button("VVT als Excel exportieren", ExportPrivacyRegisterAsync, glyph: Glyph.Export),
                Button("Datenschutzvorlagen", OpenPrivacyTemplatesAsync, glyph: Glyph.Templates))));
        hero.Background = Ui.SoftBlue;

        Control Metric(string title, string amount, string detail, Glyph icon, IBrush tint, IBrush accent)
        {
            var value = Ui.Text(amount, 31, true);
            value.Foreground = accent;
            return Ui.Card(Ui.Stack(Ui.Row(Ui.IconBadge(icon, tint, accent), Ui.Text(title, 14, true)),
                value, Ui.Secondary(detail, 12)));
        }

        Control Register(string kind, Glyph icon, string label, string description)
        {
            var rows = byKind[kind].ToArray();
            var status = Entry.Statuses(kind)
                .Select(state => (Name: state, Count: rows.Count(row => row.Entry.Status == state)))
                .Where(state => state.Count > 0).ToArray();
            var content = Ui.Stack(Ui.Row(Ui.IconBadge(icon), Ui.Text(label, 15, true)),
                Ui.Secondary(description, 12));
            if (status.Length == 0)
                content.Children.Add(Ui.Secondary("0 Einträge in der aktuellen Auswahl", 12));
            foreach (var state in status)
                content.Children.Add(PrivacyBar(state.Name, state.Count, rows.Length, Ui.Green));
            return Ui.Card(Ui.Fill(content, new Border(), Ui.Row(
                Button("Register öffnen", () => OpenModuleEntryAsync(kind), help: $"{label} öffnen", glyph: Glyph.Arrow))));
        }

        var tiles = Ui.AdaptiveCards(4, 205,
            Metric("Verarbeitungen", byKind[PrivacyProcessing.Processing].Count().ToString(PrivacyCulture),
                $"{byKind[PrivacyProcessing.Processing].Count(row => row.Entry.Status == PrivacyProcessing.ActiveStatus)} aktiv",
                Glyph.Documents, Ui.SoftGreen, Ui.Green),
            Metric("Offene Betroffenenanfragen", Open(PrivacyCases.Request).ToString(PrivacyCulture),
                "Entwürfe und Fälle in Bearbeitung", Glyph.Person, Ui.SoftBlue, Ui.Blue),
            Metric("Offene Datenschutzvorfälle", Open(PrivacyCases.Incident).ToString(PrivacyCulture),
                "Entwürfe und Fälle in Bewertung oder Bearbeitung", Glyph.Finding, Ui.SoftBlue, Ui.Blue),
            Metric("Überfällige Termine", overdue.ToString(PrivacyCulture),
                $"{upcoming} weitere Termine bis in sieben Tagen", Glyph.Tasks, Ui.SoftAmber, Ui.Amber));

        var board = Ui.AdaptiveCards(3, 245,
            Register(PrivacyProcessing.Processing, Glyph.Documents, "Verarbeitungsverzeichnis", "Rolle, Zweck, Datenkategorien, Empfänger und Schutzmaßnahmen."),
            PrivacyToms(records),
            Register(PrivacyProcessing.Assessment, Glyph.Risk, "Folgenabschätzungen", "Risiken für Betroffene, DSB-Beteiligung und dokumentierte Entscheidung."),
            Register(PrivacyCases.Request, Glyph.Person, "Betroffenenanfragen", "Eingang, Frist, Bearbeitung und Antwort dokumentieren."),
            Register(PrivacyCases.Incident, Glyph.Finding, "Datenschutzvorfälle", "Kenntniszeitpunkt, Risikobewertung, Meldung und Abhilfe dokumentieren."),
            Register(PrivacyProviders.Processor, Glyph.Supplier, "Auftragsverarbeitung", "Verträge, Dienstleister, Unterauftragnehmer und Reviews."),
            Register(PrivacyProviders.Transfer, Glyph.Mapping, "Drittlandübermittlungen", "Datenflüsse, Garantien und Transferbewertung."),
            Register(PrivacyProviders.Retention, Glyph.Tasks, "Löschung & Aufbewahrung", "Fristauslöser, Sperren, Verfahren und Löschkontrollen."));

        return Ui.Scroll(Ui.Stack(hero, tiles,
            Ui.AdaptiveCards(2, 370, PrivacySchedule(terms, today, now), PrivacyTrace(byKind[PrivacyProcessing.Processing].ToArray())),
            Ui.Heading("Datenschutzregister", 20), board));
    }

    private Control PrivacyToms(List<ModuleRow> records)
    {
        var privacyIds = records.Select(row => row.Entry.Id).ToHashSet(StringComparer.Ordinal);
        var controlIds = _mappings.Where(link => link.Approval == "Bestätigt" && privacyIds.Contains(link.From))
            .Select(link => link.To).Concat(_entries.Where(entry => entry.Kind == "Control").Select(entry => entry.Id))
            .ToHashSet(StringComparer.Ordinal);
        var toms = _all.Where(entry => entry.Kind == "Control" && controlIds.Contains(entry.Id))
            .OrderBy(entry => entry.Title).ToArray();
        var selection = Ui.Combo();
        selection.ItemsSource = toms.Select(entry => new Choice(entry.Id, entry.Title)).ToArray();
        selection.SelectedIndex = toms.Length == 0 ? -1 : 0;
        var open = Button("Control öffnen", async () =>
        {
            if (selection.SelectedItem is Choice choice)
                await OpenModuleEntryAsync("Control", choice.Id);
        }, glyph: Glyph.Arrow);
        open.IsEnabled = toms.Length > 0;
        selection.SelectionChanged += (_, _) => open.IsEnabled = selection.SelectedItem is Choice;
        var content = Ui.Stack(Ui.Row(Ui.IconBadge(Glyph.Shield), Ui.Text("Technische und organisatorische Maßnahmen", 15, true)),
            Ui.Secondary($"{toms.Length} Controls im Thema Datenschutz oder aus bestätigten Bezügen.", 12));
        if (toms.Length > 0)
            content.Children.Add(Ui.Field("Control auswählen", selection));
        return Ui.Card(Ui.Fill(content, new Border(), Ui.Row(open,
            Button("Control-Register", () => OpenModuleEntryAsync("Control"), glyph: Glyph.Shield))));
    }

    private Control PrivacySchedule(PrivacyAppointment[] terms, DateOnly today, DateTimeOffset now)
    {
        var choices = new[]
        {
            ("Überfällig und bis sieben Tage", terms.Where(x => x.IsOverdue(today, now) || x.IsUpcoming(today, now)).ToArray()),
            ("Nur überfällig", terms.Where(x => x.IsOverdue(today, now)).ToArray()),
            ("Alle erfassten Termine", terms)
        };
        var selection = Ui.Combo();
        selection.ItemsSource = choices.Select(choice => choice.Item1).ToArray();
        var list = new StackPanel { Spacing = 6 };
        void ShowQueue()
        {
            list.Children.Clear();
            var rows = choices[Math.Max(selection.SelectedIndex, 0)].Item2;
            list.Children.Add(Ui.Secondary($"{rows.Length} Termine · Vorgang auswählen zum Öffnen", 12));
            if (rows.Length == 0)
                list.Children.Add(Ui.Secondary("Für diese Auswahl sind keine offenen Termine erfasst."));
            foreach (var item in rows)
            {
                var meta = Ui.Text($"{item.Display} · {item.Label}" +
                    (item.IsOverdue(today, now) ? " · Überfällig" : ""), 12, true);
                meta.Foreground = item.IsOverdue(today, now) ? Ui.Amber : Ui.Blue;
                var label = string.Join(" · ", new[] { item.Entry.Code, item.Entry.Title }.Where(value => value.Length > 0));
                list.Children.Add(Ui.Stack(meta, Button(label,
                    () => OpenModuleEntryAsync(item.Entry.Kind, item.Entry.Id), glyph: Glyph.Arrow)));
            }
        }
        selection.SelectionChanged += (_, _) => ShowQueue();
        selection.SelectedIndex = 0;
        var listScroll = Ui.Scroll(list);
        listScroll.MaxHeight = 263;
        return Ui.Card(Ui.Stack(Ui.Heading("Fristen und Wiedervorlagen", 19),
            Ui.Secondary("Fallfristen dienen der fachlichen Prüfung. Wiedervorlagen stammen aus dem Termin im jeweiligen Register.", 12),
            Ui.Field("Termine filtern", selection), listScroll));
    }

    private Control PrivacyTrace(ModuleRow[] processing)
    {
        var mapped = _mappings.Where(link => link.Approval == "Bestätigt").ToLookup(link => link.From);
        var reverse = _mappings.Where(link => link.Approval == "Bestätigt").ToLookup(link => link.To);
        var entries = _all.ToDictionary(entry => entry.Id, StringComparer.Ordinal);
        var input = Ui.Combo();
        input.ItemsSource = processing.Select(row => new Choice(row.Entry.Id, row.Entry.Title)).ToArray();
        var connections = new StackPanel { Spacing = 6 };
        void ShowConnections()
        {
            connections.Children.Clear();
            if (input.SelectedItem is not Choice selected)
            {
                connections.Children.Add(Ui.Secondary("Sobald eine Verarbeitung erfasst ist, erscheinen hier ihre fachlichen Bezüge."));
                return;
            }
            var items = mapped[selected.Id].Select(link => link.To)
                .Concat(reverse[selected.Id].Select(link => link.From)).Distinct()
                .Where(entries.ContainsKey).Select(id => entries[id]).GroupBy(entry => entry.Kind);
            var links = items.ToArray();
            connections.Children.Add(Button("Verarbeitung öffnen",
                () => OpenModuleEntryAsync(PrivacyProcessing.Processing, selected.Id), glyph: Glyph.Arrow));
            if (links.Length == 0)
                connections.Children.Add(Ui.Secondary("Die Verarbeitung hat noch keine bestätigten Bezüge."));
            foreach (var group in links.OrderBy(group => PrivacyRelationTitle(group.Key)))
            {
                connections.Children.Add(Ui.Text($"{PrivacyRelationTitle(group.Key)} · {group.Count()}", 13, true));
                foreach (var entry in group.OrderBy(entry => entry.Title))
                    connections.Children.Add(Button(entry.Title, () => OpenModuleEntryAsync(entry.Kind, entry.Id), glyph: Glyph.Mapping));
            }
        }
        input.SelectionChanged += (_, _) => ShowConnections();
        input.SelectedIndex = processing.Length == 0 ? -1 : 0;
        if (processing.Length == 0)
            ShowConnections();
        var results = Ui.Scroll(connections);
        results.MaxHeight = 263;
        return Ui.Card(Ui.Stack(Ui.Heading("Verarbeitung und Bezüge", 19),
            Ui.Secondary("Vorhandene Controls als TOM verwenden und mit Verarbeitungen verknüpfen.", 12),
            Ui.Field("Verarbeitung auswählen", input), results));
    }

    private static string PrivacyRelationTitle(string kind) => kind == "Control" ? "TOM und Controls"
        : PageDefinitions.TryGetValue(kind, out var page) ? page.Title : kind;

    private static Control PrivacyBar(string label, int count, int total, IBrush color)
    {
        var bar = new ProgressBar { Height = 6, Minimum = 0, Maximum = Math.Max(1, total),
            Value = count, Foreground = color, Background = Ui.SoftGreen };
        AutomationProperties.SetName(bar, $"{label}, {count} von {total} Einträgen");
        var stack = Ui.Stack(Ui.Secondary($"{label} · {count}", 12), bar);
        stack.Spacing = 3;
        return stack;
    }

    private static bool PrivacyClosed(Entry entry) => entry.Status is "Abgeschlossen" or "Archiviert" or "Beendet";

    private static PrivacyAppointment? PrivacyDue(ModuleRow row)
    {
        if (PrivacyClosed(row.Entry) &&
            !(row.Entry.Kind == PrivacyProcessing.Assessment && row.Entry.Status == PrivacyProcessing.CompletedStatus &&
              row.Fields.GetValueOrDefault("decision") is "Freigegeben" or "Mit Auflagen freigegeben"))
            return null;
        if (row.Entry.Kind is PrivacyCases.Request or PrivacyCases.Incident)
            return PrivacyCases.Deadline(row) is { } deadline
                ? new PrivacyAppointment(row.Entry, deadline.Label, deadline.DueDate, deadline.DueAt) : null;
        return DateOnly.TryParseExact(row.Entry.DueDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var day) ? new PrivacyAppointment(row.Entry, "Wiedervorlage", day, null) : null;
    }

    private async Task OpenPrivacyTemplatesAsync()
    {
        if (!await CanLeaveFormAsync())
            return;
        _page = "Templates";
        _topicId = PrivacyProcessing.Topic;
        _search.Text = _searchValue = _statusFilter = "";
        await Render();
    }

    private async Task ExportPrivacyRegisterAsync()
    {
        if (!await Ui.Confirm(this,
                "Der Excel-Export enthält das vollständige Verarbeitungsverzeichnis des Projekts als Klartext.", "VVT exportieren"))
            return;
        var path = await SavePath("D3-GRC-Verarbeitungsverzeichnis.xlsx", "xlsx");
        if (path is null)
            return;
        var sheets = await _workspace.PrivacyRegisterSnapshotAsync();
        await Files.AtomicAsync(path, ExcelExport.Build(sheets));
        await _workspace.RecordExportAsync(path, PrivacyProcessing.Topic, "", "xlsx");
        _status.Text = "Verarbeitungsverzeichnis exportiert.";
    }
}
