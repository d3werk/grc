using D3.Grc.Core;
using Xunit;

namespace D3.Grc.Tests;

public sealed class PrivacyProcessingTests
{
    [Fact]
    public void Vvt_activation_checks_the_actual_organisation_role()
    {
        var validate = PrivacyProcessing.Specs.Single(spec => spec.Kind == PrivacyProcessing.Processing).Validate!;
        var controller = PrivacyProcessing.DemoRows.Single(item => item.Entry.Id == "demo-privacy-vvt-service");
        var processor = PrivacyProcessing.DemoRows.Single(item => item.Entry.Id == "demo-privacy-vvt-processor");
        validate(controller.Entry, controller.Fields!);
        validate(processor.Entry, processor.Fields!);

        var controllerFields = new Dictionary<string, string>(controller.Fields!)
        {
            ["legal_role"] = PrivacyProcessing.JointControllerRole
        };
        Assert.Contains("gemeinsam", Assert.Throws<ArgumentException>(() => validate(controller.Entry, controllerFields)).Message);
        controllerFields["joint_controller_contacts"] = "Gemeinsame Koordinationsstelle der fiktiven Partner";
        validate(controller.Entry, controllerFields);

        var processorFields = new Dictionary<string, string>(processor.Fields!);
        processorFields.Remove("processing_categories");
        Assert.Contains("Auftraggeber", Assert.Throws<ArgumentException>(() => validate(processor.Entry, processorFields)).Message);
        processor.Entry.Status = "Entwurf";
        validate(processor.Entry, processorFields);
    }

    [Fact]
    public void Vvt_transfer_status_requires_specific_documentation()
    {
        var validate = PrivacyProcessing.Specs.Single(spec => spec.Kind == PrivacyProcessing.Processing).Validate!;
        var entry = PrivacyProcessing.DemoRows.Single(item => item.Entry.Id == "demo-privacy-vvt-service");
        var fields = new Dictionary<string, string>(entry.Fields!) { ["transfer_status"] = "Drittlandübermittlung vorgesehen" };
        Assert.Throws<ArgumentException>(() => validate(entry.Entry, fields));
        fields["transfers"] = "Fiktiver Auslandsdienst und in der Beispielakte dokumentierte Übermittlungsgrundlage.";
        validate(entry.Entry, fields);
    }

    [Fact]
    public void Dsfa_does_not_record_an_approval_at_high_residual_risk_without_completed_consultation()
    {
        var validate = PrivacyProcessing.Specs.Single(spec => spec.Kind == PrivacyProcessing.Assessment).Validate!;
        var entry = PrivacyProcessing.DemoRows.Single(item => item.Entry.Id == "demo-privacy-dsfa-service");
        var fields = new Dictionary<string, string>(entry.Fields!)
        {
            ["residual_risk_level"] = "Hoch",
            ["residual_risk"] = "Einzelne schutzbedürftige Angaben bleiben im Beispielszenario identifizierbar."
        };
        Assert.Contains("Konsultation", Assert.Throws<ArgumentException>(() => validate(entry.Entry, fields)).Message);

        fields["decision"] = "Zurückgestellt";
        fields["consultation_status"] = "Erforderlich";
        validate(entry.Entry, fields);

        fields["decision"] = "Mit Auflagen freigegeben";
        fields["consultation_status"] = "Abgeschlossen";
        fields.Remove("consultation_record");
        Assert.Throws<ArgumentException>(() => validate(entry.Entry, fields));
        fields["consultation_record"] = "Synthetisches Konsultationsprotokoll mit Ergebnis und Bedingungen.";
        validate(entry.Entry, fields);
    }

    [Fact]
    public void Dsfa_drafts_can_be_saved_but_closure_requires_a_documented_evaluation()
    {
        var validate = PrivacyProcessing.Specs.Single(spec => spec.Kind == PrivacyProcessing.Assessment).Validate!;
        var review = PrivacyProcessing.DemoRows.Single(item => item.Entry.Id == "demo-privacy-dsfa-hr");
        validate(review.Entry, review.Fields!);
        review.Entry.Status = PrivacyProcessing.CompletedStatus;
        Assert.Throws<ArgumentException>(() => validate(review.Entry, review.Fields!));
    }
}
