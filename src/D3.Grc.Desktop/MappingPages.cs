using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using D3.Grc.Core;

namespace D3.Grc.Desktop;

public sealed partial class MainWindow
{
    private string? _requestedMappingEntryId;

    private async Task OpenMappingForAsync(Entry? source)
    {
        if (!await CanLeaveFormAsync())
            return;
        _requestedMappingEntryId = source?.Id;
        _page = "Mappings";
        await Render();
    }

    private async Task<MappingEditor> OpenMappingEditorAsync(List<Entry> origins, Entry? fixedSource = null)
    {
        var topics = await _workspace.MappingEntryTopicsAsync();
        var references = await _workspace.MappingEntrySourcesAsync();
        var nis2PackageRequirements = await _workspace.MappingNis2PackageRequirementsAsync();
        var topicNames = _topics.ToDictionary(topic => topic.Id, topic => topic.Title);
        return new MappingEditor(_workspace, origins, _all, topics, topicNames, references, nis2PackageRequirements,
            _topicId, _mappings, fixedSource);
    }

    private async Task<Control> MappingPage()
    {
        var requested = _all.Find(entry => entry.Id == _requestedMappingEntryId);
        _requestedMappingEntryId = null;
        var context = _entries.Select(entry => entry.Id).ToHashSet();
        if (requested is not null)
            context.Add(requested.Id);
        var records = _all.ToDictionary(entry => entry.Id);
        var sources = _allSources.ToDictionary(source => source.Id, source => source.Title);
        var origins = _all.Where(entry => context.Contains(entry.Id)).ToList();
        var editor = await OpenMappingEditorAsync(origins);
        var suggestions = await _workspace.MappingSuggestionsAsync(_topicId);
        editor.Reset(requested?.Id);

        string Label(string id) => records.TryGetValue(id, out var entry) ? EntryLabel(entry) : "Unbekannter Datensatz";
        string? ContextScope(string id) => records.TryGetValue(id, out var entry) ? MappingScope(entry.Scope) : null;
        bool IsEditable(Mapping link) => records.TryGetValue(link.From, out var from) && records.TryGetValue(link.To, out var to) &&
            !MappingLocked(from) && !MappingLocked(to);

        var list = new ListBox
        {
            ItemTemplate = new FuncDataTemplate<Mapping>((link, _) => link is null ? null : MappingLines(
                $"{Label(link.From)} → {Label(link.To)}", MappingListMetadata(link)))
        };
        AutomationProperties.SetName(list, "Gespeicherte Zuordnungen");
        var kinds = MappingCombo("Alle Beziehungsarten");
        var states = MappingCombo("Alle Freigabestatus");
        var search = Ui.Input("Code, Titel oder Begründung");
        var requestedFilter = new CheckBox
        {
            IsChecked = requested is not null, IsVisible = requested is not null,
            Content = requested is null ? "" : Ui.Text($"Nur Bezüge zu {EntryLabel(requested)}", 13)
        };
        var total = Ui.Secondary("");
        var detail = new ContentControl();
        var edit = new Button { Content = "Zuordnung bearbeiten", MinHeight = 37 };
        var remove = new Button { Content = "Entfernen", MinHeight = 37 };
        edit.Click += async (_, _) => await Run(async () =>
        {
            if (list.SelectedItem is not Mapping link || !IsEditable(link) || !await CanLeaveFormAsync())
                return;
            if (await UpdateMappingAsync(link, Label(link.From), Label(link.To), editor.IsNis2PackageMapping(link)))
                await Refresh();
        });
        remove.Click += async (_, _) => await Run(async () =>
        {
            if (list.SelectedItem is not Mapping link || !IsEditable(link) || !await CanLeaveFormAsync() ||
                !await Ui.Confirm(this, $"Zuordnung von „{Label(link.From)}“ zu „{Label(link.To)}“ entfernen?", "Entfernen"))
                return;
            await _workspace.UnlinkAsync(link.Id);
            await Refresh();
        });

        void ShowDetails()
        {
            var current = list.SelectedItem as Mapping;
            edit.IsEnabled = remove.IsEnabled = current is not null && IsEditable(current);
            if (current is null)
            {
                detail.Content = Ui.Secondary(list.Items.Count == 0 ? "" : "Eine Zuordnung auswählen, um Quelle und Begründung einzusehen.");
                return;
            }
            var originScope = ContextScope(current.From);
            var targetScope = ContextScope(current.To);
            var scope = originScope == targetScope ? originScope : $"{originScope} → {targetScope}";
            var metadata = Ui.Stack(Ui.Text("Fachliche Begründung", 13, true), Ui.Text(current.Reason),
                Ui.Secondary($"Quelle · {sources.GetValueOrDefault(current.SourceId, current.SourceId)}"),
                Ui.Secondary($"Geltungsbereich der Einträge · {scope}"));
            if (current.Scope.Length > 0)
                metadata.Children.Add(Ui.Secondary($"Dokumentierter Geltungsbereich der Zuordnung · {current.Scope}"));
            if (!IsEditable(current))
                metadata.Children.Add(Ui.Secondary("Diese Zuordnung gehört zu einem abgeschlossenen Datensatz."));
            detail.Content = metadata;
        }

        List<Mapping> InContext() => _mappings.Where(link => context.Contains(link.From) || context.Contains(link.To)).ToList();
        void Populate()
        {
            var previousId = (list.SelectedItem as Mapping)?.Id;
            var links = InContext();
            var term = search.Text?.Trim() ?? "";
            var visible = links.Where(link =>
                    (requestedFilter.IsChecked != true || link.From == requested?.Id || link.To == requested?.Id) &&
                    (kinds.SelectedItem is not Choice { Id.Length: > 0 } kind || link.Type == kind.Id) &&
                    (states.SelectedItem is not Choice { Id.Length: > 0 } state || link.Approval == state.Id) &&
                    (term.Length == 0 || Label(link.From).Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                     Label(link.To).Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                     link.Reason.Contains(term, StringComparison.CurrentCultureIgnoreCase)))
                .OrderBy(link => Label(link.From), StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(link => Label(link.To), StringComparer.CurrentCultureIgnoreCase).ToList();
            list.ItemsSource = visible;
            list.SelectedItem = visible.Find(link => link.Id == previousId);
            list.IsVisible = visible.Count > 0;
            total.Text = visible.Count == 0 ? links.Count == 0 ? "Im aktuellen Arbeitsbereich sind keine Zuordnungen gespeichert."
                : "Zu diesen Listenfiltern wurden keine Zuordnungen gefunden." : $"{visible.Count} von {links.Count} Zuordnungen im Arbeitsbereich";
            ShowDetails();
        }

        static void SetFilter(ComboBox combo, IEnumerable<string> values, string anyLabel)
        {
            var current = (combo.SelectedItem as Choice)?.Id;
            var options = new[] { new Choice("", anyLabel) }.Concat(values.Distinct().Order(StringComparer.CurrentCulture)
                .Select(value => new Choice(value, value))).ToArray();
            combo.ItemsSource = options;
            combo.SelectedItem = options.FirstOrDefault(value => value.Id == current) ?? options[0];
        }

        void RebuildFilters()
        {
            var links = InContext();
            SetFilter(kinds, links.Select(link => link.Type), "Alle Beziehungsarten");
            SetFilter(states, links.Select(link => link.Approval), "Alle Freigabestatus");
            Populate();
        }

        async Task Refresh()
        {
            _mappings = await _workspace.MappingsAsync();
            editor.SetLinks(_mappings);
            editor.Reset(requested?.Id);
            RebuildFilters();
            AcceptFormState();
        }

        list.SelectionChanged += (_, _) => ShowDetails();
        kinds.SelectionChanged += (_, _) => Populate();
        states.SelectionChanged += (_, _) => Populate();
        search.TextChanged += (_, _) => Populate();
        requestedFilter.IsCheckedChanged += (_, _) => Populate();
        RebuildFilters();

        var pickSuggestion = Button("Vorbereitete Vorschläge", async () =>
        {
            if (!await CanLeaveFormAsync())
                return;
            var options = MappingSuggestions(suggestions, origins, editor);
            if (options.Count == 0)
            {
                await Ui.Confirm(this, "Im aktuellen Filter sind keine offenen Vorschläge verfügbar. Für einen Vorschlag müssen Anforderung und Control bereits im Projekt angelegt sein.", "Schließen");
                return;
            }
            if (await Ui.Pick(this, "Vorbereitete Zuordnung auswählen", options.Cast<object>()) is MappingSuggestion suggestion)
                editor.LoadSuggestion(suggestion.From, suggestion.To, suggestion.Reason);
        }, glyph: Glyph.Mapping);
        pickSuggestion.IsVisible = suggestions.Count > 0;

        TrackForm(editor.Read, () => CommitFormChangeAsync(editor.SaveAsync), Refresh, editor.Inputs);
        var fields = Ui.Stack(Ui.Heading("Zuordnung erstellen", 21),
            Ui.Secondary("Ausgangsobjekt, Beziehungsart und Ziel auswählen. Anschließend den fachlichen Bezug begründen."),
            pickSuggestion, editor.Build(), Button("Zuordnung speichern", SaveEditorButtonAsync, true, glyph: Glyph.Save));
        var filters = Ui.Stack(Ui.Heading("Gespeicherte Zuordnungen", 21), Ui.Field("Liste durchsuchen", search),
            CompanyColumns(Ui.Field("Beziehungsart", kinds), Ui.Field("Freigabestatus", states)), requestedFilter, total);
        var details = Ui.Scroll(detail);
        details.MaxHeight = 208;
        var left = Ui.Fill(filters, list, Ui.Stack(details, Ui.Row(edit, remove)));
        return Ui.Split(Ui.Card(left), Ui.Card(Ui.Scroll(fields)));
    }

    private static string MappingListMetadata(Mapping link) => link.Type == RequirementControlMapping
        ? $"{link.Type} · {link.Coverage} · {link.Approval}"
        : $"{link.Type} · {link.Approval}";

    private sealed record MappingSuggestion(Entry From, Entry To, string Reason)
    {
        public override string ToString() =>
            $"{EntryLabel(From)} → {EntryLabel(To)}\n{MappingScope(From.Scope)} → {MappingScope(To.Scope)}";
    }

    private List<MappingSuggestion> MappingSuggestions(List<Choice> suggestions, List<Entry> origins, MappingEditor editor)
    {
        var fromTemplates = origins.Where(entry => entry.Kind == "Requirement" && entry.TemplateId is not null).ToLookup(entry => entry.TemplateId);
        var toTemplates = _all.Where(entry => entry.Kind == "Control" && entry.TemplateId is not null).ToLookup(entry => entry.TemplateId);
        var options = new List<MappingSuggestion>();
        foreach (var item in suggestions)
        {
            var parts = item.Id.Split('|', 2);
            if (parts.Length != 2)
                continue;
            var reason = item.Title.Split('\n', 2).Last();
            options.AddRange(from origin in fromTemplates[parts[0]] from target in toTemplates[parts[1]]
                where editor.CanLoadSuggestion(origin, target) select new MappingSuggestion(origin, target, reason));
        }
        return options.OrderBy(option => option.From.Scope != option.To.Scope).ThenBy(option => option.From.Code).ToList();
    }

    private async Task<bool> UpdateMappingAsync(Mapping link, string from, string to, bool isNis2PackageMapping)
    {
        var coverage = MappingCombo("Abdeckung bewerten", MappingCoverage);
        coverage.SelectedItem = link.Coverage;
        var reason = Ui.Input("Fachliche Begründung", true);
        reason.Text = link.Reason;
        var fields = Ui.Stack(Ui.Notice($"{from} → {to}"), Ui.Secondary(MappingListMetadata(link)));
        var coversRequirement = link.Type == RequirementControlMapping;
        var needsNis2Scope = isNis2PackageMapping && link.Approval == "Bestätigt";
        var canEditCoverage = coversRequirement && (!needsNis2Scope ||
            !string.IsNullOrWhiteSpace(link.Scope) && _all.Find(entry => entry.Id == link.From)?.Scope == link.Scope &&
            _all.Find(entry => entry.Id == link.To)?.Scope == link.Scope);
        if (canEditCoverage)
            fields.Children.Add(Ui.Field("Fachliche Abdeckung *", coverage));
        else if (needsNis2Scope)
            fields.Children.Add(Ui.Secondary("Für eine neue Bewertung müssen Anforderung und Control zum dokumentierten NIS2-Geltungsbereich gehören."));
        fields.Children.Add(Ui.Field("Fachliche Begründung *", reason));
        if (!await ShowReviewDialogAsync("Zuordnung bearbeiten", fields, () =>
                string.IsNullOrWhiteSpace(reason.Text) ? "Geben Sie eine fachliche Begründung ein." : null))
            return false;
        await _workspace.UpdateMappingAssessmentAsync(link.Id, reason.Text!,
            canEditCoverage ? coverage.SelectedItem as string : null);
        return true;
    }

    private async Task AddModuleRelationAsync(Entry? entry)
    {
        if (entry is null)
            throw new ArgumentException("Bitte zuerst einen gespeicherten Eintrag auswählen.");
        if (MappingLocked(entry))
            throw new ArgumentException("Das Hinzufügen von Bezügen ist für abgeschlossene Datensätze gesperrt.");
        if (!await CanLeaveFormAsync())
            return;
        var saved = _all.Find(item => item.Id == entry.Id) ?? entry;
        var editor = await OpenMappingEditorAsync([saved], saved);
        if (!await ShowReviewDialogAsync("Fachlichen Bezug anlegen", editor.Build(), editor.Validate))
            return;
        await editor.SaveAsync();
        AcceptFormState();
        await OpenModuleEntryAsync(saved.Kind, saved.Id);
    }
}
