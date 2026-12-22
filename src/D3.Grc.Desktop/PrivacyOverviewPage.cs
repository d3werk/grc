using System.Diagnostics;
using System.Globalization;
using System.Text;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using D3.Grc.Core;

namespace D3.Grc.Desktop;

public sealed partial class MainWindow
{
    private const string PrivacyOverviewRoute = "PrivacyOverview";
    private const string PrivacyTomRoute = "PrivacyTom";
    private const string ProcessingControlRelation = "Verarbeitung → Control";
    private static readonly CultureInfo PrivacyCulture = CultureInfo.GetCultureInfo("de-DE");
    private static readonly IBrush PrivacyLateInk = Brush.Parse("#8C3039");
    private static readonly IBrush PrivacyLateSurface = Brush.Parse("#FCEFF0");
    private static readonly IBrush PrivacyLateBorder = Brush.Parse("#EDCBD0");

    private sealed record PrivacyRegister(string Route, string Title, string Description);
    private sealed record PrivacyGroup(string Title, PrivacyRegister[] Registers);
    private sealed record PrivacyTom(Entry Control, Entry[] Processing)
    {
        public bool IsLinked => Processing.Length > 0;
    }

    private static readonly PrivacyGroup[] PrivacyGroups =
    [
        new("Verarbeitungen und Schutzmaßnahmen",
        [
            new(PrivacyProcessing.Processing, "Verarbeitungsverzeichnis", "Verarbeitungen erfassen und Prozesse, Dienstleister, Risiken und Schutzmaßnahmen zuordnen."),
            new(PrivacyTomRoute, "TOM", "Technische und organisatorische Maßnahmen mit ihren Verarbeitungsbezügen und Prüfplänen einsehen."),
            new(PrivacyProcessing.Assessment, "Folgenabschätzungen", "Risiken für betroffene Personen, Schutzmaßnahmen und Entscheidungen zur Verarbeitung dokumentieren.")
        ]),
        new("Datenschutzvorgänge",
        [
            new(PrivacyCases.Request, "Betroffenenanfragen", "Eingang, Frist, Identitätsprüfung und Antwort zu Auskunft, Löschung und weiteren Rechten dokumentieren."),
            new(PrivacyCases.Incident, "Datenschutzvorfälle", "Kenntniszeitpunkt, Risiken, Sofortmaßnahmen und Entscheidungen über Meldungen dokumentieren.")
        ]),
        new("Verträge und Datenlebenszyklus",
        [
            new(PrivacyProviders.Processor, "Auftragsverarbeitung", "Verträge, Weisungen, Unterauftragnehmer und deren Überprüfung dokumentieren."),
            new(PrivacyProviders.Transfer, "Drittlandübermittlungen", "Zielland, Übermittlungsgrundlage, Prüfung und zusätzliche Schutzmaßnahmen festhalten."),
            new(PrivacyProviders.Retention, "Aufbewahrung und Löschung", "Fristauslöser, Aufbewahrung, Löschverfahren und Nachweise zum Löschlauf pflegen.")
        ])
    ];

    private sealed record PrivacyAppointment(Entry Entry, string Label, DateOnly? Day, DateTimeOffset? Time)
    {
        public DateTimeOffset SortTime => Time ?? new DateTimeOffset(Day!.Value.ToDateTime(TimeOnly.MinValue));
        public string Display => Time?.ToLocalTime().ToString("dd.MM.yyyy HH:mm zzz", PrivacyCulture)
            ?? Day!.Value.ToString("dd.MM.yyyy", PrivacyCulture);

        public bool IsOverdue(DateOnly today, DateTimeOffset now) => Time is { } time ? time < now : Day < today;
        public bool IsUpcoming(DateOnly today, DateTimeOffset now) =>
            !IsOverdue(today, now) && (Time is { } time ? time <= now.AddDays(7) : Day <= today.AddDays(7));
    }

    private Control PrivacyNavigation(string? current = null)
    {
        var active = current ?? _page;
        Button Open(string page, string label)
        {
            var link = Button(label, () => OpenPrivacyViewAsync(page));
            link.MinHeight = 32;
            link.Padding = new Thickness(9, 5);
            if (page == active)
            {
                link.Background = Ui.SoftGreen;
                link.BorderBrush = Ui.Green;
                link.Foreground = Ui.Green;
                link.FontWeight = FontWeight.SemiBold;
                AutomationProperties.SetItemStatus(link, "Aktuelle Ansicht");
            }
            return link;
        }
        var home = Open(PrivacyOverviewRoute, "Datenschutzübersicht");
        home.VerticalAlignment = VerticalAlignment.Center;
        var groups = PrivacyGroups.Select(group =>
        {
            var groupTitle = Ui.Secondary(group.Title, 11);
            var links = Ui.Row(group.Registers.Select(register => Open(register.Route, register.Title)).ToArray());
            var stack = Ui.Stack(groupTitle, links);
            stack.Spacing = 5;
            return new Border
            {
                Background = Ui.Surface, BorderBrush = Ui.Line, BorderThickness = new Thickness(1),
                Padding = new Thickness(9, 6), CornerRadius = new CornerRadius(8), Child = stack
            };
        }).ToArray();
        var header = Ui.Row([home, .. groups]);
        AutomationProperties.SetName(header, "Ansichten für Datenschutzmanagement");
        return header;
    }

    private async Task OpenPrivacyViewAsync(string page)
    {
        if (_page == page)
            return;
        if (page is not (PrivacyOverviewRoute or PrivacyTomRoute))
        {
            await OpenModuleEntryAsync(page);
            return;
        }
        if (!await CanLeaveFormAsync())
            return;
        if (_topicId != PrivacyProcessing.Topic)
            _searchValue = _search.Text = "";
        _topicId = PrivacyProcessing.Topic;
        _statusFilter = "";
        _page = page;
        await Render();
    }

    private async Task<List<ModuleRow>> PrivacyVisibleRowsAsync()
    {
        var records = await _workspace.PrivacyModuleRowsAsync();
        return records.Where(row => Matches(row.Entry)).ToList();
    }

    private async Task<Control> PrivacyOverviewPage()
    {
        var records = await PrivacyVisibleRowsAsync();
        var byKind = records.ToLookup(row => row.Entry.Kind);
        var processing = byKind[PrivacyProcessing.Processing].Select(row => row.Entry).ToArray();
        var toms = PrivacyToms(processing);
        var linkedToms = toms.Where(tom => tom.IsLinked).ToArray();
        var tomCoverage = linkedToms.SelectMany(tom => tom.Processing).Select(entry => entry.Id)
            .Distinct(StringComparer.Ordinal).Count();
        var now = DateTimeOffset.Now;
        var today = DateOnly.FromDateTime(now.DateTime);
        var tomIds = linkedToms.Select(tom => tom.Control.Id).ToHashSet(StringComparer.Ordinal);
        var reviews = tomIds.Count == 0 ? [] : await _workspace.ControlReviewItemsAsync("", now);
        var terms = records.SelectMany(PrivacyAppointments)
            .Concat(reviews.Where(item => item.Schedule is not null && tomIds.Contains(item.Control.Id))
                .Select(item => new PrivacyAppointment(item.Control, "TOM-Wirksamkeitsprüfung", item.Schedule!.NextReviewOn, null)))
            .OrderBy(item => item.SortTime).ThenBy(item => item.Entry.Title, StringComparer.CurrentCultureIgnoreCase).ToArray();

        var context = Ui.IconLabel(PageDefinitions[PrivacyOverviewRoute].Icon, "Projektweit", Ui.Green);
        var heroBody = Ui.Stack(context, Ui.Heading("Datenschutzmanagement", 30, 1),
            Ui.Secondary("Verarbeitungen, Schutzmaßnahmen, Vorgänge und Prüffristen im Überblick.", 14));
        var heroActions = Ui.Row(
            Button("Anfrage erfassen", () => OpenModuleEntryAsync(PrivacyCases.Request, create: true), true, glyph: Glyph.Plus),
            Button("Vorfall erfassen", () => OpenModuleEntryAsync(PrivacyCases.Incident, create: true), glyph: PrivacyIcon(PrivacyCases.Incident)));
        heroActions.HorizontalAlignment = HorizontalAlignment.Right;
        heroActions.VerticalAlignment = VerticalAlignment.Center;
        var heroLayout = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 18 };
        heroLayout.Children.Add(heroBody);
        Grid.SetColumn(heroActions, 1);
        heroLayout.Children.Add(heroActions);
        var hero = Ui.Card(heroLayout);
        hero.Background = Ui.BrandWash;
        hero.BorderBrush = Ui.Green;
        hero.BorderThickness = new Thickness(4, 1, 1, 1);
        hero.Padding = new Thickness(22, 18);

        int Open(string kind) => byKind[kind].Count(row => !PrivacyClosed(row.Entry) &&
            (kind != PrivacyCases.Request || ReadPrivacyDate(row.Fields.GetValueOrDefault("response_on")) is null &&
                !(row.Fields.GetValueOrDefault("decision") == "Zurückgenommen" &&
                    ReadPrivacyDate(row.Fields.GetValueOrDefault("withdrawn_on")) is not null)));
        var tiles = Ui.AdaptiveCards(4, 168,
            PrivacyMetric(PrivacyProcessing.Processing, "Verarbeitungen", processing.Length),
            PrivacyMetric(PrivacyTomRoute, "Zugeordnete TOM", linkedToms.Length),
            PrivacyMetric(PrivacyCases.Request, "Offene Anfragen", Open(PrivacyCases.Request)),
            PrivacyMetric(PrivacyCases.Incident, "Offene Vorfälle", Open(PrivacyCases.Incident)));

        var sections = new List<Control>
        {
            hero, tiles, Ui.AdaptiveCards(2, 330, PrivacySchedule(terms, today, now), PrivacyProgress(tomCoverage, processing.Length, byKind))
        };
        foreach (var group in PrivacyGroups)
        {
            var cards = group.Registers.Select(register => PrivacyRegisterCard(register,
                register.Route == PrivacyTomRoute ? toms.Length : byKind[register.Route].Count())).ToArray();
            sections.Add(Ui.Stack(Ui.Heading(group.Title, 18), Ui.AdaptiveCards(cards.Length, 232, cards)));
        }
        sections.Add(PrivacyTrace(processing));
        sections.Add(Ui.Card(Ui.Row(
            Button("VVT als Excel exportieren", () => ExportPrivacyRegisterAsync(excel: true), glyph: Glyph.Export),
            Button("VVT drucken / PDF", () => ExportPrivacyRegisterAsync(excel: false), glyph: Glyph.Print),
            Button("Datenschutzvorlagen", OpenPrivacyTemplatesAsync, glyph: Glyph.Templates))));
        var content = new StackPanel { Spacing = 18 };
        content.Children.AddRange(sections);
        return Ui.Fill(PrivacyNavigation(), Ui.Scroll(content));
    }

    private static Glyph PrivacyIcon(string page) => PageDefinitions[page].Icon;

    private Button PrivacyMetric(string page, string title, int count)
    {
        var button = Button(title, () => OpenPrivacyViewAsync(page));
        var arrow = Icons.Draw(Glyph.Arrow, 16, Ui.Muted);
        var iconRow = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        var badge = Ui.IconBadge(PrivacyIcon(page));
        badge.HorizontalAlignment = HorizontalAlignment.Left;
        iconRow.Children.Add(badge);
        Grid.SetColumn(arrow, 1);
        iconRow.Children.Add(arrow);
        var content = Ui.Stack(iconRow, Ui.Text(count.ToString(PrivacyCulture), 28, true), Ui.Secondary(title));
        content.Spacing = 5;
        button.Content = content;
        button.Padding = new Thickness(14, 12);
        button.HorizontalAlignment = HorizontalAlignment.Stretch;
        button.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        AutomationProperties.SetName(button, $"{title}, {count}");
        return button;
    }

    private Control PrivacyRegisterCard(PrivacyRegister register, int count)
    {
        var title = Ui.Text(register.Title, 15, true);
        title.VerticalAlignment = VerticalAlignment.Center;
        var top = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), ColumnSpacing = 8 };
        top.Children.Add(Ui.IconBadge(PrivacyIcon(register.Route)));
        Grid.SetColumn(title, 1);
        top.Children.Add(title);
        var total = Ui.Secondary(count.ToString(PrivacyCulture), 13);
        total.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(total, 2);
        top.Children.Add(total);
        var summary = Ui.Stack(top, Ui.Secondary(register.Description));
        summary.Spacing = 8;
        var open = Button("Register öffnen", () => OpenPrivacyViewAsync(register.Route),
            help: $"{register.Title} öffnen", glyph: Glyph.Arrow);
        AutomationProperties.SetName(open, $"{register.Title} öffnen");
        return Ui.Card(Ui.Fill(summary, new Border(), open));
    }

    private Control PrivacyProgress(int covered, int total, ILookup<string, ModuleRow> byKind)
    {
        var ratio = Ui.Text($"{covered} von {total}", 21, true);
        var body = Ui.Stack(Ui.IconLabel(Glyph.RiskMatrix, "Bearbeitungsstand", Ui.Ink, 17),
            ratio, Ui.Secondary("Verarbeitungen mit zugeordneten TOM"));
        var bar = new ProgressBar
        {
            Height = 6, Minimum = 0, Maximum = Math.Max(1, total), Value = covered,
            Foreground = Ui.Green, Background = Ui.SoftGreen
        };
        AutomationProperties.SetName(bar, $"{covered} von {total} Verarbeitungen mit zugeordneten TOM");
        body.Children.Add(bar);
        foreach (var (kind, title) in new[]
        {
            (PrivacyProcessing.Assessment, "Folgenabschätzungen"),
            (PrivacyCases.Request, "Betroffenenanfragen"),
            (PrivacyCases.Incident, "Datenschutzvorfälle")
        })
        {
            var rows = byKind[kind].ToArray();
            var entry = Button(title, () => OpenModuleEntryAsync(kind), glyph: Glyph.Arrow);
            var block = Ui.Stack(entry);
            block.Spacing = 5;
            if (rows.Length == 0)
                block.Children.Add(Ui.Secondary("Keine Einträge", 12));
            else
            {
                var order = Entry.Statuses(kind);
                var counts = rows.GroupBy(row => row.Entry.Status).Select(group => (Status: group.Key, Total: group.Count()))
                    .OrderBy(item => Array.IndexOf(order, item.Status)).ToArray();
                var segments = new Grid { Height = 7, Background = Ui.SoftGreen, ColumnSpacing = 2 };
                for (var index = 0; index < counts.Length; index++)
                {
                    var (status, count) = counts[index];
                    segments.ColumnDefinitions.Add(new ColumnDefinition(count, GridUnitType.Star));
                    var segment = new Border { Background = PrivacyStatusBrush(status), CornerRadius = new CornerRadius(3) };
                    Grid.SetColumn(segment, index);
                    segments.Children.Add(segment);
                }
                block.Children.Add(segments);
                block.Children.Add(Ui.Secondary(string.Join(" · ", counts.Select(item => $"{item.Total} {item.Status}")), 12));
            }
            body.Children.Add(block);
        }
        return Ui.Card(body);
    }

    private static IBrush PrivacyStatusBrush(string status) => status switch
    {
        "Entwurf" => Ui.Muted,
        "Aktiv" or "Abgeschlossen" => Ui.Green,
        "In Prüfung" or "In Bewertung" or "Eingegangen" => Ui.Blue,
        _ => Ui.Amber
    };

    private Control PrivacySchedule(PrivacyAppointment[] terms, DateOnly today, DateTimeOffset now)
    {
        var overdue = terms.Where(item => item.IsOverdue(today, now)).ToArray();
        var upcoming = terms.Where(item => item.IsUpcoming(today, now)).ToArray();
        var list = new StackPanel { Spacing = 6 };
        var hint = Ui.Secondary("", 12);
        var actions = new StackPanel();

        void ShowQueue(PrivacyAppointment[] rows, string label, bool showAll = false)
        {
            hint.Text = $"{label} · {rows.Length} {(rows.Length == 1 ? "Termin" : "Termine")}";
            list.Children.Clear();
            actions.Children.Clear();
            if (rows.Length == 0)
                list.Children.Add(Ui.Secondary("Für diese Auswahl sind keine offenen Termine erfasst."));
            foreach (var item in rows.Take(showAll ? rows.Length : 5))
            {
                var details = Ui.Secondary(string.Join(" · ", new[] { item.Label, item.Entry.Owner }
                    .Where(value => !string.IsNullOrWhiteSpace(value))), 12);
                var date = Ui.Text(item.Display, 12, true);
                date.Foreground = item.IsOverdue(today, now) ? PrivacyLateInk : Ui.Ink;
                date.TextAlignment = TextAlignment.Right;
                var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto"), ColumnSpacing = 8 };
                var open = Button(EntryLabel(item.Entry), () => OpenModuleEntryAsync(item.Entry.Kind, item.Entry.Id), glyph: Glyph.Arrow);
                row.Children.Add(Ui.Stack(open, details));
                Grid.SetColumn(date, 1);
                row.Children.Add(date);
                list.Children.Add(new Border { BorderBrush = Ui.Line, BorderThickness = new Thickness(0, 0, 0, 1),
                    Padding = new Thickness(0, 2, 0, 7), Child = row });
            }
            if (rows.Length > 5)
                actions.Children.Add(Button(showAll ? "Erste fünf anzeigen" : "Alle Termine der Auswahl anzeigen", () =>
                {
                    ShowQueue(rows, label, !showAll);
                    return Task.CompletedTask;
                }));
        }

        Button Tile(string label, PrivacyAppointment[] rows, IBrush surface, IBrush ink, IBrush border)
        {
            var button = Button(label, () => { ShowQueue(rows, label); return Task.CompletedTask; });
            var title = Ui.Secondary(label, 12);
            title.Foreground = ink;
            var number = Ui.Text(rows.Length.ToString(PrivacyCulture), 20, true);
            number.Foreground = ink;
            button.Content = Ui.Stack(title, number);
            button.Background = surface;
            button.BorderBrush = border;
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            AutomationProperties.SetName(button, $"{label}, {rows.Length} Termine");
            return button;
        }

        const string all = "Alle offenen Termine";
        ShowQueue(terms, all);
        var indicators = Ui.AdaptiveCards(2, 115,
            Tile("Überfällig", overdue, PrivacyLateSurface, PrivacyLateInk, PrivacyLateBorder),
            Tile("Bis in sieben Tagen", upcoming, Ui.SoftBlue, Ui.Blue, Ui.Line));
        var results = Ui.Scroll(list);
        results.MaxHeight = 276;
        return Ui.Card(Ui.Stack(Ui.IconLabel(Glyph.Tasks, "Fristen und Prüfungen", Ui.Ink, 17), indicators,
            Ui.Row(hint, Button("Alle offenen Termine", () => { ShowQueue(terms, all); return Task.CompletedTask; })),
            results, actions));
    }

    private PrivacyTom[] PrivacyToms(Entry[] processing)
    {
        var byId = processing.ToDictionary(entry => entry.Id, StringComparer.Ordinal);
        var links = _mappings.Where(link => link is { Approval: "Bestätigt", Type: ProcessingControlRelation } && byId.ContainsKey(link.From))
            .ToLookup(link => link.To, StringComparer.Ordinal);
        var declared = _entries.Where(entry => entry.Kind == "Control").Select(entry => entry.Id).ToHashSet(StringComparer.Ordinal);
        return _all.Where(entry => entry.Kind == "Control" && (links.Contains(entry.Id) || declared.Contains(entry.Id)))
            .Select(entry => new PrivacyTom(entry, links[entry.Id].Select(link => byId[link.From]).DistinctBy(row => row.Id).ToArray()))
            .OrderByDescending(tom => tom.IsLinked)
            .ThenBy(tom => tom.Control.Title, StringComparer.CurrentCultureIgnoreCase)
            .ToArray();
    }

    private async Task<Control> PrivacyTomPage()
    {
        var processing = (await PrivacyVisibleRowsAsync()).Where(row => row.Entry.Kind == PrivacyProcessing.Processing)
            .Select(row => row.Entry).ToArray();
        var toms = PrivacyToms(processing);
        var header = Ui.Card(Ui.Stack(
            Ui.Heading("Technische und organisatorische Maßnahmen", 24, 1),
            Ui.Secondary($"{toms.Count(tom => tom.IsLinked)} mit Verarbeitungen verknüpft · {toms.Length} Controls in dieser Ansicht"),
            Button("Zum Verarbeitungsverzeichnis", () => OpenModuleEntryAsync(PrivacyProcessing.Processing), glyph: Glyph.Arrow)));
        if (toms.Length == 0)
        {
            var empty = Ui.Card(Ui.Stack(Ui.Heading("Noch keine TOM erfasst", 18),
                Ui.Secondary("Öffne eine Verarbeitung und verknüpfe unter Bezüge ein bestehendes Control.")));
            return Ui.Fill(PrivacyNavigation(), Ui.Scroll(Ui.Stack(header, empty)));
        }

        var now = DateTimeOffset.Now;
        var controlIds = toms.Select(tom => tom.Control.Id).ToHashSet(StringComparer.Ordinal);
        var reviews = (await _workspace.ControlReviewItemsAsync("", now)).Where(item => controlIds.Contains(item.Control.Id))
            .ToDictionary(item => item.Control.Id, StringComparer.Ordinal);
        var selector = new ListBox
        {
            ItemsSource = toms,
            ItemTemplate = new FuncDataTemplate<PrivacyTom>((item, _) =>
            {
                if (item is null)
                    return null;
                var context = item.Processing.Length switch
                {
                    0 => "Dem Thema Datenschutz zugeordnet",
                    1 => "1 bezogene Verarbeitung",
                    var count => $"{count} bezogene Verarbeitungen"
                };
                var row = Ui.Stack(Ui.Text(EntryLabel(item.Control), 14, true), Ui.Secondary(context, 12));
                row.Spacing = 5;
                AutomationProperties.SetName(row, $"{EntryLabel(item.Control)}, {context}");
                return row;
            })
        };
        ScrollViewer.SetHorizontalScrollBarVisibility(selector, ScrollBarVisibility.Disabled);
        AutomationProperties.SetName(selector, "Technische und organisatorische Maßnahmen auswählen");
        var detail = new ContentControl();
        void UpdateSelection()
        {
            if (selector.SelectedItem is not PrivacyTom tom)
            {
                detail.Content = Ui.Secondary("Eine Maßnahme auswählen.");
                return;
            }
            var item = reviews.GetValueOrDefault(tom.Control.Id);
            var context = Ui.Stack(Ui.Heading(EntryLabel(tom.Control), 19), Ui.Secondary(tom.Control.Status));
            context.Children.Add(Ui.Text($"Verantwortung · {(tom.Control.Owner.Length == 0 ? "Noch zuzuweisen" : tom.Control.Owner)}"));
            context.Children.Add(Ui.Text(item?.Schedule is { } schedule
                ? $"Nächste Wirksamkeitsprüfung · {schedule.NextReviewOn:dd.MM.yyyy}" : "Kein Prüfplan erfasst"));
            context.Children.Add(Ui.Row(Button("Control und Nachweise öffnen", () => OpenModuleEntryAsync("Control", tom.Control.Id), true,
                glyph: Glyph.Arrow)));
            context.Children.Add(Ui.Heading("Bezogene Verarbeitungen", 16));
            if (!tom.IsLinked)
                context.Children.Add(Ui.Secondary("Dieses Control ist dem Thema Datenschutz zugeordnet. Ein Bezug zu einer Verarbeitung ist noch offen."));
            foreach (var activity in tom.Processing)
                context.Children.Add(Button(EntryLabel(activity), () => OpenModuleEntryAsync(activity.Kind, activity.Id), glyph: Glyph.Arrow));
            detail.Content = context;
        }
        selector.SelectionChanged += (_, _) => UpdateSelection();
        selector.SelectedIndex = 0;
        var work = Ui.Split(Ui.Card(Ui.Fill(Ui.Heading("TOM auswählen", 18), selector)), Ui.Card(Ui.Scroll(detail)));
        return Ui.Fill(Ui.Stack(PrivacyNavigation(), header), work);
    }

    private Control PrivacyTrace(Entry[] processing)
    {
        var confirmed = _mappings.Where(link => link.Approval == "Bestätigt").ToArray();
        var mapped = confirmed.ToLookup(link => link.From);
        var reverse = confirmed.ToLookup(link => link.To);
        var entries = _all.ToDictionary(entry => entry.Id, StringComparer.Ordinal);
        var input = Ui.Combo();
        input.ItemsSource = processing.Select(entry => new Choice(entry.Id, EntryLabel(entry))).ToArray();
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
                    connections.Children.Add(Button(EntryLabel(entry), () => OpenModuleEntryAsync(entry.Kind, entry.Id), glyph: Glyph.Mapping));
            }
        }
        input.SelectionChanged += (_, _) => ShowConnections();
        input.SelectedIndex = processing.Length == 0 ? -1 : 0;
        if (processing.Length == 0)
            ShowConnections();
        var results = Ui.Scroll(connections);
        results.MaxHeight = 263;
        return Ui.Card(new Expander
        {
            Header = Ui.Heading("Verarbeitung und Bezüge", 18),
            Content = Ui.Stack(Ui.Field("Verarbeitung auswählen", input), results)
        });
    }

    private static string PrivacyRelationTitle(string kind) => kind == "Control" ? "TOM und Controls"
        : PageDefinitions.TryGetValue(kind, out var page) ? page.Title : kind;
    private static bool PrivacyClosed(Entry entry) => entry.Status is "Abgeschlossen" or "Archiviert" or "Beendet";

    private static IEnumerable<PrivacyAppointment> PrivacyAppointments(ModuleRow row)
    {
        if (PrivacyClosed(row.Entry) &&
            !(row.Entry.Kind == PrivacyProcessing.Assessment && row.Entry.Status == PrivacyProcessing.CompletedStatus &&
              row.Fields.GetValueOrDefault("decision") is "Freigegeben" or "Mit Auflagen freigegeben"))
            yield break;
        if (PrivacyCases.Deadline(row) is { } deadline)
            yield return new PrivacyAppointment(row.Entry, deadline.Label, deadline.DueDate, deadline.DueAt);
        if (ReadPrivacyDate(row.Entry.DueDate) is { } day)
            yield return new PrivacyAppointment(row.Entry, "Interne Wiedervorlage", day, null);
        if (row.Entry.Kind == PrivacyProviders.Retention && row.Fields.GetValueOrDefault("hold_status") == "Aufbewahrungssperre aktiv" &&
            ReadPrivacyDate(row.Fields.GetValueOrDefault("hold_review_due")) is { } hold)
            yield return new PrivacyAppointment(row.Entry, "Prüfung der Aufbewahrungssperre", hold, null);
    }

    private static DateOnly? ReadPrivacyDate(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
            ? day : null;

    private async Task OpenPrivacyTemplatesAsync()
    {
        if (!await CanLeaveFormAsync())
            return;
        _page = "Templates";
        _topicId = PrivacyProcessing.Topic;
        _search.Text = _searchValue = _statusFilter = "";
        await Render();
    }

    private async Task ExportPrivacyRegisterAsync(bool excel)
    {
        var format = excel ? "Excel-Export" : "Druckansicht";
        var extension = excel ? "xlsx" : "html";
        if (!await Ui.Confirm(this,
                $"Ausgegeben wird das vollständige Verarbeitungsverzeichnis des Projekts als Klartext ({format}).", "VVT exportieren"))
            return;
        var path = await SavePath($"D3-GRC-Verarbeitungsverzeichnis.{extension}", extension);
        if (path is null)
            return;
        var sheets = await _workspace.PrivacyRegisterSnapshotAsync();
        var bytes = excel ? ExcelExport.Build(sheets) : Encoding.UTF8.GetBytes(ExcelExport.Html(_workspace.Name, sheets));
        await Files.AtomicAsync(path, bytes);
        await _workspace.RecordExportAsync(path, PrivacyProcessing.Topic, "", extension);
        _status.Text = excel ? "Verarbeitungsverzeichnis exportiert." : "Druckansicht des Verarbeitungsverzeichnisses gespeichert.";
        if (!excel)
            Process.Start(new ProcessStartInfo(new Uri(path).AbsoluteUri) { UseShellExecute = true });
    }
}
