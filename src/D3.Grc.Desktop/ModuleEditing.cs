using System.Text.Json;
using Avalonia.Controls;
using D3.Grc.Core;

namespace D3.Grc.Desktop;

internal sealed class NativeModuleForm
{
    private readonly Dictionary<string, Control> _inputs = new(StringComparer.Ordinal);
    public ModuleSpec Spec { get; }
    public Control Content { get; }
    public Control[] Inputs => _inputs.Values.ToArray();

    public NativeModuleForm(ModuleSpec spec, Action changed)
    {
        Spec = spec;
        var fields = Ui.Stack(Ui.Heading(spec.Title, 18), Ui.Secondary(spec.Description));
        var groups = PrivacyFieldGroups.For(spec.Kind);
        var section = fields;
        foreach (var field in spec.Fields)
        {
            if (groups?.TryGetValue(field.Key, out var heading) == true)
            {
                section = Ui.Stack(Ui.Heading(heading, 16, 3));
                fields.Children.Add(PrivacyFieldGroups.Section(section));
            }
            Control input;
            if (field.Type == "select")
            {
                var options = Ui.Combo();
                options.ItemsSource = new[] { "Keine Angabe" }.Concat(field.Options ?? []).ToArray();
                options.SelectedIndex = 0;
                input = options;
            }
            else if (field.Type == "steps")
            {
                var steps = new ProcessStepsEditor();
                steps.ValueChanged += (_, _) => changed();
                input = steps;
            }
            else if (field.Type is "date" or "datetime")
            {
                input = new CalendarField(field.Label, withTime: field.Type == "datetime");
            }
            else
            {
                var text = Ui.Input(field.Type == "number" ? "Zahl" : "", field.Type == "long");
                text.MaxLength = field.Type == "number" ? 30 : 5000;
                input = text;
            }
            _inputs.Add(field.Key, input);
            section.Children.Add(Ui.Field(field.Label, input));
        }
        Content = Ui.Scroll(fields);
    }

    public void Load(IReadOnlyDictionary<string, string>? fields)
    {
        foreach (var (key, input) in _inputs)
        {
            var value = fields?.GetValueOrDefault(key) ?? "";
            switch (input)
            {
                case TextBox text: text.Text = value; break;
                case ComboBox options: options.SelectedItem = value.Length == 0 ? "Keine Angabe" : value; break;
                case ProcessStepsEditor steps: steps.Value = value; break;
                case CalendarField date: date.Value = value; break;
            }
        }
    }

    public Dictionary<string, string> Read() => _inputs.ToDictionary(pair => pair.Key, pair => pair.Value switch
    {
        TextBox text => text.Text ?? "",
        ComboBox { SelectedIndex: > 0, SelectedItem: string option } => option,
        ProcessStepsEditor steps => steps.Value,
        CalendarField date => date.Value,
        _ => ""
    }, StringComparer.Ordinal);

    public string State => JsonSerializer.Serialize(Read());
}

public sealed partial class MainWindow
{
    private string? _requestedModuleEntryId;
    private bool _requestedModuleCreate;

    private async Task OpenModuleEntryAsync(string kind, string? id = null, bool create = false)
    {
        if (!await CanLeaveFormAsync())
            return;
        if (id is not null && _all.FirstOrDefault(entry => entry.Id == id && entry.Kind == kind) is { } entry)
        {
            var topics = await _workspace.RecordTopicsAsync(id);
            if (_topicId != "" && !topics.Any(topic => topic.Id == _topicId))
                _topicId = "";
            if (IsPrivacyRegister(kind) && topics.Any(topic => topic.Id == PrivacyProcessing.Topic))
                _topicId = PrivacyProcessing.Topic;
            if (EffectiveScope != "" && EffectiveScope != entry.Scope)
                _scopeValue = entry.Scope;
            if (!Matches(entry))
                _searchValue = _search.Text = "";
        }
        else if (DesktopModules.Specs.TryGetValue(kind, out var spec) &&
                 (IsPrivacyRegister(kind) || _topicId != "" && _topicId != spec.Topic))
        {
            _topicId = spec.Topic;
        }
        _requestedModuleEntryId = id;
        _requestedModuleCreate = create;
        _statusFilter = "";
        _page = kind;
        await Render();
    }
}
