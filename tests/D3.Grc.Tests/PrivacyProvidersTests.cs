using System.Globalization;
using D3.Grc.Core;
using Xunit;

namespace D3.Grc.Tests;

public sealed class PrivacyProvidersTests
{
    [Fact]
    public void ActiveProcessorRequiresAgreementVersionAndSubprocessorAuthorization()
    {
        var (entry, fields) = Demo("demo-privacy-provider-hosting");
        var validate = Spec(entry.Kind);
        validate(entry, fields);

        Assert.Throws<ArgumentException>(() => validate(entry, new Dictionary<string, string>(fields) { ["agreement_version"] = "" }));
        Assert.Throws<ArgumentException>(() => validate(entry, new Dictionary<string, string>(fields) { ["subprocessor_mode"] = "Offen" }));
        Assert.Throws<ArgumentException>(() => validate(entry, new Dictionary<string, string>(fields) { ["subprocessor_record"] = "" }));
        Assert.Throws<ArgumentException>(() => validate(entry, new Dictionary<string, string>(fields) { ["role"] = "Eigenständig Verantwortlicher" }));
        Assert.Throws<ArgumentException>(() => validate(entry, new Dictionary<string, string>(fields) { ["effective_on"] = Day(1) }));
    }

    [Fact]
    public void TransferApprovalUsesDifferentChecksForGuaranteesAndAnException()
    {
        var (entry, fields) = Demo("demo-privacy-transfer-support");
        var validate = Spec(entry.Kind);
        validate(entry, fields);
        entry.Status = "Freigegeben";
        fields["approved_on"] = Day(-1);
        fields["approved_by"] = "Fiktive Rollenverantwortung";
        fields["approval_result"] = "Die Freigabe mit begrenzter Zugriffsdauer ist dokumentiert.";
        Assert.Throws<ArgumentException>(() => validate(entry, fields));

        fields["assessment_on"] = Day(-3);
        fields["assessment_result"] = "Zugriffsmöglichkeiten im konkreten Datentransfer beurteilt.";
        fields["supplementary_measures"] = "Tickets vor Zugriff pseudonymisieren und Zugriffe protokollieren.";
        validate(entry, fields);
        fields["assessment_on"] = Day(0);
        Assert.Throws<ArgumentException>(() => validate(entry, fields));

        fields["transfer_basis"] = "Ausnahme für bestimmte Fälle (Art. 49)";
        fields["basis_reference"] = "Fiktive Einzelfallakte zu den Voraussetzungen der Ausnahme.";
        fields.Remove("assessment_on");
        fields.Remove("assessment_result");
        Assert.Throws<ArgumentException>(() => validate(entry, fields));
        fields["derogation_scope"] = "Die fiktive Entscheidung dokumentiert die geprüften Voraussetzungen des bestimmten Einzelfalls.";
        validate(entry, fields);
    }

    [Fact]
    public void RetentionDistinguishesAReviewableHoldFromALoggedDeletionCheck()
    {
        var (entry, fields) = Demo("demo-privacy-retention-hr");
        var validate = Spec(entry.Kind);
        validate(entry, fields);
        Assert.Throws<ArgumentException>(() => validate(entry, new Dictionary<string, string>(fields) { ["hold_review_due"] = "" }));
        Assert.Throws<ArgumentException>(() => validate(entry, new Dictionary<string, string>(fields) { ["verified_on"] = Day(-3) }));
        fields["verified_on"] = Day(-3);
        fields["verification_result"] = "Fiktive Teststichprobe. Die gesperrte Übungsakte wurde von der Löschung ausgenommen.";
        validate(entry, fields);
    }

    private static Action<Entry, IReadOnlyDictionary<string, string>> Spec(string kind) =>
        PrivacyProviders.Specs.Single(spec => spec.Kind == kind).Validate!;

    private static (Entry Entry, Dictionary<string, string> Fields) Demo(string id)
    {
        var seed = PrivacyProviders.DemoRows.Single(row => row.Entry.Id == id);
        return (seed.Entry, seed.Fields!);
    }

    private static string Day(int offset) => DateOnly.FromDateTime(DateTime.Today).AddDays(offset)
        .ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
