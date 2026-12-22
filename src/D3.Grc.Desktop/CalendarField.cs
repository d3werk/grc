using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using D3.Grc.Core;
using Calendar = Avalonia.Controls.Calendar;

namespace D3.Grc.Desktop;

internal sealed class CalendarField : Button
{
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");
    private const string DateFormat = "yyyy-MM-dd";
    private const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:sszzz";

    public static readonly DirectProperty<CalendarField, string> ValueProperty =
        AvaloniaProperty.RegisterDirect<CalendarField, string>(nameof(Value), field => field.Value, (field, value) => field.Value = value);

    private readonly string _label;
    private readonly bool _withTime;
    private readonly bool _allowClear;
    private string _value = "";
    private bool _dialogOpen;

    protected override Type StyleKeyOverride => typeof(Button);

    public CalendarField(string label, bool withTime = false, bool allowClear = true)
    {
        _label = label;
        _withTime = withTime;
        _allowClear = allowClear;
        Classes.Add("grc-action");
        MinHeight = 38;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        HorizontalContentAlignment = HorizontalAlignment.Left;
        UpdateCaption();
        Click += async (_, _) => await ChooseAsync();
    }

    public string Value
    {
        get => _value;
        set
        {
            if (SetAndRaise(ValueProperty, ref _value, value ?? ""))
                UpdateCaption();
        }
    }

    public DateOnly? Date => DateOnly.TryParseExact(Value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
        ? date
        : null;

    public static string IsoDate(DateOnly date) => date.ToString(DateFormat, CultureInfo.InvariantCulture);

    private string? DisplayValue()
    {
        if (_withTime)
            return PrivacyCases.TryTimestamp(Value, out var timestamp) ? DisplayTimestamp(timestamp) : null;
        return Date?.ToString("dd.MM.yyyy", German);
    }

    private static string DisplayTimestamp(DateTimeOffset timestamp) => timestamp.ToString(
        timestamp.Second == 0 ? "dd.MM.yyyy HH:mm 'UTC'zzz" : "dd.MM.yyyy HH:mm:ss 'UTC'zzz", German);

    private void UpdateCaption()
    {
        var action = _withTime ? "Datum und Uhrzeit auswählen" : "Datum auswählen";
        var caption = Value.Length == 0 ? action : DisplayValue() ?? $"Ungültiges Datum · {Value}";
        Content = Ui.IconLabel(Glyph.Calendar, caption, Value.Length == 0 ? Ui.Muted : Ui.Ink, 14);
        AutomationProperties.SetName(this, Value.Length == 0 ? $"{_label}, {action}" : $"{_label}, {caption}. {action}");
    }

    private async Task ChooseAsync()
    {
        if (_dialogOpen || TopLevel.GetTopLevel(this) is not Window owner)
            return;

        _dialogOpen = true;
        try
        {
            var value = await OpenDialogAsync(owner);
            if (value is not null)
                Value = value;
        }
        finally
        {
            _dialogOpen = false;
        }
    }

    private Task<string?> OpenDialogAsync(Window owner)
    {
        var title = _withTime ? "Datum und Uhrzeit auswählen" : "Datum auswählen";
        var originalTimestamp = _withTime && PrivacyCases.TryTimestamp(Value, out var timestamp) ? timestamp : (DateTimeOffset?)null;
        var originalDate = originalTimestamp?.Date ?? Date?.ToDateTime(TimeOnly.MinValue);
        var calendar = new Calendar
        {
            SelectionMode = CalendarSelectionMode.SingleDate,
            FirstDayOfWeek = DayOfWeek.Monday,
            IsTodayHighlighted = true,
            DisplayDate = originalDate ?? DateTime.Today,
            SelectedDate = originalDate,
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AutomationProperties.SetName(calendar, "Kalender");

        var window = new Window
        {
            Title = title,
            Width = 440,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        var content = Ui.Stack(Ui.Heading(_label), Ui.Secondary("Über die Kalenderüberschrift können Sie Monat und Jahr wechseln."), calendar);
        content.Margin = new Thickness(24);

        TimePicker? time = null;
        TextBox? offset = null;
        if (_withTime)
        {
            time = new TimePicker
            {
                ClockIdentifier = "24HourClock",
                UseSeconds = true,
                SelectedTime = originalTimestamp?.TimeOfDay,
                MinHeight = 38
            };
            offset = Ui.Input("+01:00");
            offset.Width = 108;
            offset.MaxLength = 6;
            content.Children.Add(Ui.Row(Ui.Field("Uhrzeit", time), Ui.Field("UTC-Abweichung", offset)));
        }

        if (Value.Length > 0 && originalDate is null)
            content.Children.Add(Ui.Secondary($"Gespeicherter Wert · {Value}"));

        var selection = Ui.Secondary("");
        AutomationProperties.SetLiveSetting(selection, AutomationLiveSetting.Polite);
        var today = new Button { Content = "Heute", MinHeight = 38 };
        var clear = new Button { Content = "Leeren", MinHeight = 38, IsVisible = _allowClear && Value.Length > 0 };
        var cancel = new Button { Content = "Abbrechen", IsCancel = true, MinHeight = 38 };
        var apply = new Button
        {
            Content = "Übernehmen", IsDefault = true, MinHeight = 38, IsEnabled = false,
            Background = Ui.Green, Foreground = Brushes.White
        };
        content.Children.Add(selection);
        content.Children.Add(Ui.Row(today, clear, cancel, apply));
        window.Content = content;

        string? pending = null;
        var useLocalOffset = originalTimestamp is null;
        var updatingOffset = false;

        void UpdateSelection()
        {
            if (offset is not null && useLocalOffset)
            {
                var local = (calendar.SelectedDate ?? DateTime.Today).Date.Add(time?.SelectedTime ?? TimeOnly.FromDateTime(DateTime.Now).ToTimeSpan());
                var localOffset = TimeZoneInfo.Local.GetUtcOffset(local);
                offset.Text = (localOffset < TimeSpan.Zero ? "-" : "+") + localOffset.Duration().ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            }

            pending = null;
            if (calendar.SelectedDate is not { } date)
                selection.Text = "Wählen Sie einen Tag im Kalender.";
            else if (time is null)
            {
                pending = IsoDate(DateOnly.FromDateTime(date));
                selection.Text = date.ToString("dd.MM.yyyy", German);
            }
            else if (time.SelectedTime is not { } selectedTime)
                selection.Text = "Wählen Sie die Uhrzeit für den ausgewählten Tag.";
            else if (!PrivacyCases.TryTimestamp($"{IsoDate(DateOnly.FromDateTime(date))}T{selectedTime.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture)}{offset?.Text?.Trim()}", out var selectedTimestamp))
                selection.Text = "Geben Sie die UTC-Abweichung im Format +01:00, -05:00 oder Z an.";
            else
            {
                pending = originalTimestamp is { } original && original.EqualsExact(selectedTimestamp)
                    ? Value
                    : selectedTimestamp.ToString(TimestampFormat, CultureInfo.InvariantCulture);
                selection.Text = DisplayTimestamp(selectedTimestamp);
            }
            apply.IsEnabled = pending is not null;
        }

        void RefreshSelection()
        {
            updatingOffset = true;
            try
            {
                UpdateSelection();
            }
            finally
            {
                updatingOffset = false;
            }
        }

        calendar.SelectedDatesChanged += (_, _) => RefreshSelection();
        if (time is not null && offset is not null)
        {
            if (originalTimestamp is { } original)
                offset.Text = original.ToString("zzz", CultureInfo.InvariantCulture);
            time.SelectedTimeChanged += (_, _) => RefreshSelection();
            offset.PropertyChanged += (_, change) =>
            {
                if (change.Property != TextBox.TextProperty || updatingOffset)
                    return;
                useLocalOffset = false;
                UpdateSelection();
            };
        }

        today.Click += (_, _) =>
        {
            calendar.DisplayMode = CalendarMode.Month;
            calendar.DisplayDate = DateTime.Today;
            calendar.SelectedDate = DateTime.Today;
        };
        clear.Click += (_, _) => window.Close("");
        cancel.Click += (_, _) => window.Close(null);
        apply.Click += (_, _) =>
        {
            if (pending is not null)
                window.Close(pending);
        };
        window.Opened += (_, _) => calendar.Focus();
        RefreshSelection();
        return window.ShowDialog<string?>(owner);
    }
}
