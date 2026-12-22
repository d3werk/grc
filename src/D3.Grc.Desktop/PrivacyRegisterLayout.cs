using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using D3.Grc.Core;

namespace D3.Grc.Desktop;

public sealed partial class MainWindow
{
    private Control PrivacyRegisterLayout(string kind, Control registerHeader, ListBox list, Control detailHeader,
        Control tabs, Control actions)
    {
        ScrollViewer.SetHorizontalScrollBarVisibility(list, ScrollBarVisibility.Disabled);
        var register = Ui.Card(Ui.Fill(registerHeader, list));
        var details = Ui.Card(Ui.Fill(detailHeader, tabs, actions));
        var content = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions
            {
                new(1, GridUnitType.Star) { MinWidth = 210, MaxWidth = 390 },
                new(2, GridUnitType.Star) { MinWidth = 380 }
            },
            ColumnSpacing = 14,
            Children = { register, details }
        };
        Grid.SetColumn(details, 1);
        return Ui.Fill(PrivacyNavigation(kind), content);
    }

    private static Control PrivacyListItem(Entry entry)
    {
        var status = new Border
        {
            Background = Ui.SoftGreen,
            CornerRadius = new CornerRadius(5),
            Padding = new Thickness(7, 3),
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = Ui.Text(entry.Status, 12, true)
        };
        var content = Ui.Stack(Ui.Text(entry.Title, 14, true), Ui.Secondary(PrivacyEntryMetadata(entry, includeStatus: false)), status);
        content.Spacing = 5;
        content.Margin = new Thickness(0, 4);
        return content;
    }

    private static string PrivacyEntryMetadata(Entry entry, bool includeStatus = true)
    {
        var dueDate = DateOnly.TryParseExact(entry.DueDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date) ? date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : entry.DueDate;
        return string.Join(" · ", new[]
        {
            entry.Code, includeStatus ? entry.Status : "", entry.Scope == "" ? "Ohne Bereichszuordnung" : entry.Scope,
            dueDate == "" ? "" : $"Wiedervorlage {dueDate}"
        }.Where(value => value != ""));
    }
}
