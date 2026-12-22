using Avalonia.Controls;
using Avalonia.Controls.Templates;
using D3.Grc.Core;

namespace D3.Grc.Desktop;

public sealed partial class MainWindow
{
    private const string RequirementControlMapping = "Anforderung → Control";
    private const string SupportingMapping = "Unterstützend";
    private static readonly string[] MappingCoverage = ["Teilweise", "Vollständig", SupportingMapping];

    private static bool MappingLocked(Entry entry) =>
        entry.Kind is "Audit" or "Finding" && entry.Status is "Abgeschlossen" or "Geschlossen";

    private static string MappingScope(string scope) => scope.Length == 0 ? "Projektweit" : scope;

    private static string MappingKind(string kind) => DesktopModules.Specs.GetValueOrDefault(kind)?.Singular ?? kind switch
    {
        "Requirement" => "Anforderung",
        "Risk" => "Risiko",
        "Control" => "Control",
        "Measure" => "Maßnahme",
        "OssComponent" => "Open-Source-Komponente",
        _ => Pages.GetValueOrDefault(kind, kind)
    };

    private static ComboBox MappingCombo(string placeholder, IEnumerable<string>? items = null)
    {
        var combo = Ui.Combo();
        combo.PlaceholderText = placeholder;
        combo.ItemsSource = items;
        return combo;
    }

    private static StackPanel MappingLines(string title, string metadata)
    {
        var content = Ui.Stack(Ui.Text(title, 14, true), Ui.Secondary(metadata, 12));
        content.Spacing = 3;
        return content;
    }

    private sealed class MappingEditor
    {
        private readonly Workspace _workspace;
        private readonly List<Entry> _sourceEntries;
        private readonly List<Entry> _targets;
        private readonly Dictionary<string, HashSet<string>> _topics;
        private readonly Dictionary<string, string> _topicNames;
        private readonly Dictionary<string, List<Choice>> _references;
        private readonly HashSet<string> _nis2PackageRequirements;
        private readonly string _activeTopic;
        private readonly Entry? _fixedSource;
        private readonly ComboBox _from;
        private readonly ComboBox _type = MappingCombo("Beziehung auswählen");
        private readonly ComboBox _to;
        private readonly ComboBox _source = MappingCombo("Quelle auswählen");
        private readonly ComboBox _coverage = MappingCombo("Abdeckung bewerten", MappingCoverage);
        private readonly CheckBox _otherTopics = new() { Content = "Ziele aus anderen Themen anzeigen" };
        private readonly CheckBox _otherScopes = new() { Content = "Ziele aus anderen Geltungsbereichen anzeigen" };
        private readonly TextBox _reason = Ui.Input("Warum gilt diese Verbindung für die ausgewählten Einträge?", true);
        private readonly TextBlock _hint = Ui.Secondary("");
        private readonly Control _coverageField;
        private HashSet<(string From, string To, string Type)> _linked = [];
        private Dictionary<string, string> _parents = [];
        private List<Entry> _relationTargets = [];

        public MappingEditor(Workspace workspace, List<Entry> sourceEntries, List<Entry> targets,
            Dictionary<string, HashSet<string>> topics, Dictionary<string, string> topicNames,
            Dictionary<string, List<Choice>> references, HashSet<string> nis2PackageRequirements,
            string activeTopic, IReadOnlyList<Mapping> links, Entry? fixedSource)
        {
            _workspace = workspace;
            _targets = targets;
            _topics = topics;
            _topicNames = topicNames;
            _references = references;
            _nis2PackageRequirements = nis2PackageRequirements;
            _activeTopic = activeTopic;
            _fixedSource = fixedSource;
            _from = EntryPicker("Ausgangsobjekt auswählen");
            _to = EntryPicker("Zielobjekt auswählen");
            _sourceEntries = sourceEntries.Where(entry => !MappingLocked(entry) && Workspace.LinkTypes.Values.Any(type => type.From == entry.Kind))
                .OrderBy(entry => entry.Code).ThenBy(entry => entry.Title).ToList();
            _coverageField = Ui.Field("Fachliche Abdeckung *", _coverage,
                "Vollständig: Das Control deckt die Anforderung im gewählten Geltungsbereich vollständig ab. Teilweise: Es bleiben offene Aspekte. Unterstützend: Das Control trägt indirekt zur Umsetzung bei.");
            _reason.MinHeight = 104;
            _otherTopics.IsCheckedChanged += (_, _) => RefreshTargets();
            _otherScopes.IsCheckedChanged += (_, _) => RefreshTargets();
            _source.SelectionChanged += (_, _) => RefreshRelation();
            _type.SelectionChanged += (_, _) => RefreshRelation();
            _from.SelectionChanged += (_, _) => RefreshSource();
            SetLinks(links);
            Reset();
        }

        public Control[] Inputs => [_from, _type, _to, _source, _coverage, _otherTopics, _otherScopes, _reason];

        public object Read() => ((_from.SelectedItem as Entry)?.Id, _type.SelectedItem,
            (_to.SelectedItem as Entry)?.Id, (_source.SelectedItem as Choice)?.Id, _coverage.SelectedItem,
            _otherTopics.IsChecked, _otherScopes.IsChecked, _reason.Text ?? "");

        private ComboBox EntryPicker(string placeholder)
        {
            var combo = MappingCombo(placeholder);
            combo.ItemTemplate = new FuncDataTemplate<Entry>((entry, _) => entry is null ? null :
                MappingLines(EntryLabel(entry), EntryContext(entry)));
            return combo;
        }

        private string EntryContext(Entry entry)
        {
            var context = $"{MappingKind(entry.Kind)} · {MappingScope(entry.Scope)}";
            if (!_topics.TryGetValue(entry.Id, out var topics))
                return context;
            return $"{context}\n{string.Join(", ", topics.Select(topic => _topicNames.GetValueOrDefault(topic, topic)).Order(StringComparer.CurrentCulture))}";
        }

        public Control Build()
        {
            Control fromField = _fixedSource is null
                ? Ui.Field("Ausgangsobjekt *", _from, "Berücksichtigt Thema, Geltungsbereich und Suche des Arbeitsbereichs.")
                : Ui.Notice($"Ausgangsobjekt · {EntryLabel(_fixedSource)}\n{EntryContext(_fixedSource)}");
            return Ui.Stack(fromField, Ui.Field("Beziehungsart *", _type, "Zeigt fachlich zulässige Beziehungen für das Ausgangsobjekt."),
                Ui.Field("Quelle am Ausgangsobjekt *", _source, "Auswahl aus den am Ausgangsobjekt hinterlegten Quellen."),
                Ui.Help(_otherTopics, "Erweitert die Zielauswahl über das Thema des Ausgangsobjekts hinaus."),
                Ui.Help(_otherScopes, "Erweitert die Zielauswahl über den Geltungsbereich des Ausgangsobjekts hinaus."),
                _hint, Ui.Field("Zielobjekt *", _to), _coverageField,
                Ui.Field("Fachliche Begründung *", _reason, "Den Beitrag des Ziels, bestehende Grenzen und gegebenenfalls den Themen- oder Bereichswechsel erläutern."));
        }

        public void SetLinks(IReadOnlyList<Mapping> links)
        {
            _linked = links.Select(link => (link.From, link.To, link.Type)).ToHashSet();
            _parents = links.Where(link => link.Type == ProcessModule.ParentType).GroupBy(link => link.From)
                .ToDictionary(group => group.Key, group => group.First().To);
            RefreshSource();
        }

        public void Reset(string? sourceId = null)
        {
            _otherTopics.IsChecked = false;
            _otherScopes.IsChecked = false;
            _reason.Text = "";
            _coverage.SelectedItem = null;
            _type.SelectedItem = null;
            _to.SelectedItem = null;
            _source.SelectedItem = null;
            _from.ItemsSource = _sourceEntries;
            _from.SelectedItem = _fixedSource ?? _sourceEntries.Find(entry => entry.Id == sourceId);
            RefreshSource();
        }

        private bool TopicFits(Entry from, Entry to)
        {
            var fromTopics = _topics.GetValueOrDefault(from.Id);
            var toTopics = _topics.GetValueOrDefault(to.Id);
            if (_activeTopic.Length > 0 && fromTopics?.Contains(_activeTopic) == true)
                return toTopics?.Contains(_activeTopic) == true;
            if (fromTopics is null || toTopics is null)
                return fromTopics is null && toTopics is null;
            return fromTopics.Overlaps(toTopics);
        }

        private bool CanSetParent(Entry from, Entry to)
        {
            if (from.Scope != to.Scope || _parents.ContainsKey(from.Id))
                return false;
            var visited = new HashSet<string> { from.Id };
            for (var id = to.Id; id is not null; id = _parents.GetValueOrDefault(id))
                if (!visited.Add(id))
                    return false;
            return true;
        }

        private bool Available(Entry from, Entry to, string type, string targetKind) =>
            to.Kind == targetKind && to.Id != from.Id && !MappingLocked(to) && !_linked.Contains((from.Id, to.Id, type)) &&
            (type != ProcessModule.ParentType || CanSetParent(from, to));

        private bool RequiresNis2Scope(string originId, string? relation, string? sourceId) =>
            relation == RequirementControlMapping && sourceId == Nis2Catalog.Source && _nis2PackageRequirements.Contains(originId);

        public bool IsNis2PackageMapping(Mapping link) => RequiresNis2Scope(link.From, link.Type, link.SourceId);

        private static bool SameConcreteScope(Entry from, Entry to) =>
            !string.IsNullOrWhiteSpace(from.Scope) && from.Scope == to.Scope;

        private void RefreshSource()
        {
            var from = _from.SelectedItem as Entry;
            var previousType = _type.SelectedItem as string;
            var options = from is null ? [] : Workspace.LinkTypes
                .Where(type => type.Value.From == from.Kind && _targets.Any(target => Available(from, target, type.Key, type.Value.To)))
                .Select(type => type.Key).Order(StringComparer.CurrentCulture).ToArray();
            var previousSource = (_source.SelectedItem as Choice)?.Id;
            var sources = from is null ? [] : _references.GetValueOrDefault(from.Id) ?? [];
            _source.ItemsSource = sources;
            _source.SelectedItem = sources.Find(item => item.Id == previousSource) ?? sources.FirstOrDefault();
            _source.IsEnabled = sources.Count > 0;
            _type.ItemsSource = options;
            _type.SelectedItem = previousType is not null && options.Contains(previousType)
                ? previousType : options.Length == 1 ? options[0] : null;
            _type.IsEnabled = options.Length > 0;
            RefreshRelation();
        }

        private void RefreshRelation()
        {
            var from = _from.SelectedItem as Entry;
            var type = _type.SelectedItem as string;
            _coverageField.IsVisible = type == RequirementControlMapping;
            if (!_coverageField.IsVisible)
                _coverage.SelectedItem = null;
            var requiresNis2Scope = from is not null && RequiresNis2Scope(from.Id, type, (_source.SelectedItem as Choice)?.Id);
            _relationTargets = from is null || type is null ? [] : _targets
                .Where(target => Available(from, target, type, Workspace.LinkTypes[type].To) &&
                    (!requiresNis2Scope || SameConcreteScope(from, target))).ToList();
            _otherTopics.IsVisible = from is not null && _relationTargets.Any(target => !TopicFits(from, target));
            _otherScopes.IsVisible = from is not null && _relationTargets.Any(target => target.Scope != from.Scope);
            if (!_otherTopics.IsVisible)
                _otherTopics.IsChecked = false;
            if (!_otherScopes.IsVisible)
                _otherScopes.IsChecked = false;
            RefreshTargets();
        }

        private void RefreshTargets()
        {
            var from = _from.SelectedItem as Entry;
            var previous = _to.SelectedItem as Entry;
            var available = from is null ? [] : _relationTargets
                .Where(target => (_otherTopics.IsChecked == true || TopicFits(from, target)) &&
                                 (_otherScopes.IsChecked == true || target.Scope == from.Scope))
                .OrderBy(target => target.Code).ThenBy(target => target.Title).ToList();
            _to.ItemsSource = available;
            _to.SelectedItem = previous is not null && available.Contains(previous) ? previous : null;
            _to.IsEnabled = available.Count > 0;
            var targetCount = available.Count == 1 ? "passendes Ziel" : "passende Ziele";
            var targetContext = _otherTopics.IsChecked == true || _otherScopes.IsChecked == true
                ? "bei erweiterter Auswahl" : "im selben Kontext";
            if (from is not null && RequiresNis2Scope(from.Id, _type.SelectedItem as string, (_source.SelectedItem as Choice)?.Id))
            {
                _hint.Text = available.Count == 0
                    ? "Für diese NIS2-Paketzuordnung benötigen Anforderung und Control denselben konkreten Geltungsbereich. Prüfen Sie den Bereich der Anforderung und die Themenauswahl."
                    : $"{available.Count} {targetCount} im gemeinsamen NIS2-Geltungsbereich „{from.Scope}“.";
                return;
            }
            _hint.Text = from is null
                ? _sourceEntries.Count == 0 ? "Im aktuellen Filter sind keine Ausgangsobjekte vorhanden." : "Wählen Sie zuerst ein Ausgangsobjekt."
                : !_type.IsEnabled ? "Für diesen Eintrag ist kein weiteres zulässiges Ziel im Projekt vorhanden."
                : _type.SelectedItem is null ? "Wählen Sie die fachliche Beziehungsart."
                : available.Count == 0 ? "Für dieses Thema und diesen Geltungsbereich gibt es kein verfügbares Ziel. Sie können die Auswahl oben erweitern."
                : $"{available.Count} {targetCount} {targetContext}";
        }

        public bool CanLoadSuggestion(Entry from, Entry to) => _sourceEntries.Contains(from) &&
            Available(from, to, RequirementControlMapping, "Control") &&
            (!RequiresNis2Scope(from.Id, RequirementControlMapping, from.SourceId) || SameConcreteScope(from, to));

        public void LoadSuggestion(Entry from, Entry to, string reason)
        {
            Reset(from.Id);
            _type.SelectedItem = RequirementControlMapping;
            _otherTopics.IsChecked = !TopicFits(from, to);
            _otherScopes.IsChecked = from.Scope != to.Scope;
            _to.SelectedItem = to;
            _reason.Text = reason;
        }

        public string? Validate()
        {
            if (_from.SelectedItem is not Entry || _type.SelectedItem is not string || _to.SelectedItem is not Entry)
                return "Wählen Sie Ausgangsobjekt, Beziehungsart und Zielobjekt aus.";
            if (_source.SelectedItem is not Choice)
                return "Hinterlegen Sie zuerst eine Quelle am Ausgangsobjekt.";
            if (_coverageField.IsVisible && _coverage.SelectedItem is not string)
                return "Bewerten Sie die fachliche Abdeckung der Anforderung.";
            if (string.IsNullOrWhiteSpace(_reason.Text))
                return "Geben Sie eine fachliche Begründung ein.";
            return null;
        }

        public Task SaveAsync()
        {
            if (Validate() is { } error)
                throw new ArgumentException(error);
            var from = (Entry)_from.SelectedItem!;
            var to = (Entry)_to.SelectedItem!;
            var type = (string)_type.SelectedItem!;
            return _workspace.LinkAsync(from.Id, to.Id, type, ((Choice)_source.SelectedItem!).Id,
                (string?)_coverage.SelectedItem ?? SupportingMapping, from.Scope, _reason.Text!.Trim());
        }
    }
}
