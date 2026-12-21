using D3.Grc.Core;
using Xunit;

namespace D3.Grc.Tests;

public sealed class PrivacyCasesTests
{
    [Fact]
    public void Request_deadlines_use_calendar_months_and_documented_timely_extension()
    {
        var fields = new Dictionary<string, string> { ["received_on"] = "2028-01-31" };
        Assert.Equal(new DateOnly(2028, 2, 29), PrivacyCases.Deadline(PrivacyCases.Request, fields)?.DueDate);

        fields["extension_notified_on"] = "2028-02-29";
        Assert.Equal(new DateOnly(2028, 2, 29), PrivacyCases.Deadline(PrivacyCases.Request, fields)?.DueDate);

        fields["extension_reason"] = "Mehrere abgegrenzte Systeme werden anhand der Testakte überprüft.";
        var extended = PrivacyCases.Deadline(PrivacyCases.Request, fields);
        Assert.Equal(new DateOnly(2028, 4, 30), extended?.DueDate);
        Assert.Equal(new DateOnly(2028, 2, 29), extended?.InitialDate);

        fields["extension_notified_on"] = "2028-03-01";
        Assert.Equal(new DateOnly(2028, 2, 29), PrivacyCases.Deadline(PrivacyCases.Request, fields)?.DueDate);
        fields["response_on"] = "2028-03-05";
        Assert.Null(PrivacyCases.Deadline(PrivacyCases.Request, fields));
    }

    [Theory]
    [InlineData("2028-02-29T10:00", false)]
    [InlineData("2027-02-29T10:00Z", false)]
    [InlineData("2028-02-29T10:00+01:00", true)]
    [InlineData("2028-02-29T09:00:15Z", true)]
    public void Incident_timestamps_require_valid_date_and_explicit_offset(string value, bool expected) =>
        Assert.Equal(expected, PrivacyCases.TryTimestamp(value, out _));

    [Fact]
    public void Incident_deadlines_measure_elapsed_hours_and_stop_after_filing()
    {
        var fields = new Dictionary<string, string>
        {
            ["role"] = "Verantwortlicher", ["aware_at"] = "2026-03-28T15:00+01:00",
            ["detected_at"] = "2026-03-27T13:00Z", ["breach_assessment"] = "Datenschutzverletzung festgestellt"
        };
        Assert.Equal(new DateTimeOffset(2026, 3, 31, 14, 0, 0, TimeSpan.Zero), PrivacyCases.Deadline(PrivacyCases.Incident, fields)?.DueAt);
        fields["authority_notified_at"] = "2026-03-30T10:00+02:00";
        Assert.Null(PrivacyCases.Deadline(PrivacyCases.Incident, fields));
        fields.Remove("authority_notified_at");
        fields["role"] = "Auftragsverarbeiter";
        Assert.Null(PrivacyCases.Deadline(PrivacyCases.Incident, fields));
    }

    [Fact]
    public void Refused_request_needs_remedies_notice_and_the_actual_response()
    {
        var entry = new Entry { Kind = PrivacyCases.Request, Status = "Abgeschlossen", Owner = "Datenschutzkoordination" };
        var fields = new Dictionary<string, string>
        {
            ["case_reference"] = "BA-TEST", ["right"] = "Auskunft · Art. 15", ["received_on"] = "2026-11-10",
            ["request_scope"] = "Synthetische Prüfung eines Auskunftsbegehrens.", ["decision"] = "Abgelehnt",
            ["decision_reason"] = "Begründung zur Ablehnung befindet sich in der synthetischen Testakte.",
            ["disposition_reference"] = "BA-TEST/Entscheidung"
        };
        Assert.Throws<ArgumentException>(() => Validate(entry, fields));
        fields["response_on"] = "2026-11-21";
        fields["response_channel"] = "Geschützter Testkanal";
        Assert.Throws<ArgumentException>(() => Validate(entry, fields));
        fields["remedies_notice"] = "Erteilt";
        Validate(entry, fields);
    }

    [Fact]
    public void Established_breach_requires_supported_decisions_and_late_report_rationale()
    {
        var sample = PrivacyCases.DemoRows.Single(row => row.Entry.Id == "demo-privacy-incident-encrypted");
        var fields = sample.Fields!;
        fields["risk"] = "Hohes Risiko";
        Assert.Throws<ArgumentException>(() => Validate(sample.Entry, fields));

        fields["authority_decision"] = "Meldung erforderlich";
        fields["detected_at"] = "2026-12-10T11:00Z";
        fields["aware_at"] = "2026-12-10T12:00Z";
        fields["authority_notified_at"] = "2026-12-13T14:00+01:00";
        fields["authority_notice_reference"] = "DV-TEST/Meldung";
        fields["authority_followup"] = "Synthetische Folgemeldung fertig.";
        fields["persons_decision"] = "Direkte Benachrichtigung";
        fields["persons_notified_at"] = "2026-12-13T16:00+01:00";
        fields["persons_notice_reference"] = "DV-TEST/Information";
        Assert.Throws<ArgumentException>(() => Validate(sample.Entry, fields));
        fields["authority_delay_reason"] = "Verzögerungsbegründung der synthetischen Fallakte beigefügt.";
        Validate(sample.Entry, fields);
        fields["authority_notified_at"] = "2026-12-10T11:59Z";
        Assert.Throws<ArgumentException>(() => Validate(sample.Entry, fields));
    }

    [Fact]
    public void Demo_uses_supported_fields_and_typed_relationships()
    {
        var rows = PrivacyCases.DemoRows;
        var cases = rows.Where(row => row.Entry.Kind is PrivacyCases.Request or PrivacyCases.Incident).ToArray();
        Assert.All(cases, row =>
        {
            var spec = PrivacyCases.Specs.Single(spec => spec.Kind == row.Entry.Kind);
            Assert.All(row.Fields!, pair => Assert.Contains(spec.Fields, field => field.Key == pair.Key));
            Validate(row.Entry, row.Fields!);
        });
        var kinds = rows.ToDictionary(row => row.Entry.Id, row => row.Entry.Kind);
        foreach (var id in new[] { "demo-privacy-vvt-service", "demo-privacy-vvt-hr", "demo-privacy-vvt-processor" })
            kinds.Add(id, "PrivacyProcessing");
        Assert.All(PrivacyCases.DemoLinks, link => Assert.Contains(PrivacyCases.Relations,
            relation => relation.Type == link.Type && relation.FromKind == kinds[link.From] && relation.ToKind == kinds[link.To]));
    }

    private static void Validate(Entry entry, IReadOnlyDictionary<string, string> fields) =>
        PrivacyCases.Specs.Single(spec => spec.Kind == entry.Kind).Validate!(entry, fields);
}
