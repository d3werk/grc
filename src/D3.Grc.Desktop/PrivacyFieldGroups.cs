using Avalonia;
using Avalonia.Controls;
using D3.Grc.Core;

namespace D3.Grc.Desktop;

internal static class PrivacyFieldGroups
{
    public static Border Section(StackPanel content) => new()
    {
        Background = Ui.Surface,
        BorderBrush = Ui.Line,
        BorderThickness = new Thickness(1),
        CornerRadius = new CornerRadius(8),
        Padding = new Thickness(13),
        Child = content
    };

    public static Border Section(string title, params Control[] fields) =>
        Section(Ui.Stack([Ui.Heading(title, 16, 3), .. fields]));

    public static IReadOnlyDictionary<string, string>? For(string kind) => kind switch
    {
        PrivacyProcessing.Processing => new Dictionary<string, string>
        {
            ["legal_role"] = "Rolle und Kontaktstellen",
            ["purposes"] = "Zwecke, Rechtsgrundlagen und Datenkategorien",
            ["transfer_status"] = "Übermittlungen, Aufbewahrung und Schutzmaßnahmen",
            ["last_review_on"] = "Dokumentierte Überprüfung"
        },
        PrivacyProcessing.Assessment => new Dictionary<string, string>
        {
            ["screening_reason"] = "Prüfanlass und Beschreibung der Verarbeitung",
            ["necessity"] = "Erforderlichkeit und Verhältnismäßigkeit",
            ["risks_to_individuals"] = "Risiken für Betroffene und Schutzmaßnahmen",
            ["dpo_status"] = "Stellungnahmen und Konsultation",
            ["decision"] = "Entscheidung, Auflagen und Wiedervorlage"
        },
        PrivacyCases.Request => new Dictionary<string, string>
        {
            ["case_reference"] = "Eingang und Umfang der Anfrage",
            ["identity"] = "Identitätsprüfung und Bearbeitung",
            ["extension_notified_on"] = "Fristverlängerung",
            ["decision"] = "Entscheidung, Antwort und Nachweis"
        },
        PrivacyCases.Incident => new Dictionary<string, string>
        {
            ["case_reference"] = "Erfassung, Sachverhalt und Zeitpunkte",
            ["risk"] = "Risiko für Betroffene und Sofortmaßnahmen",
            ["controller_notified_at"] = "Mitteilung an den Verantwortlichen",
            ["authority_decision"] = "Meldung an die Aufsichtsbehörde (Art. 33 DSGVO)",
            ["persons_decision"] = "Benachrichtigung Betroffener (Art. 34 DSGVO)",
            ["closure_note"] = "Abschluss und verbleibende Folgen"
        },
        PrivacyProviders.Processor => new Dictionary<string, string>
        {
            ["provider"] = "Dienstleister, Rolle und Verarbeitungsumfang",
            ["agreement_ref"] = "Vertragsgrundlage und Weisungen",
            ["subprocessor_mode"] = "Unterauftragskette, TOM und Prüfrechte",
            ["exit_procedure"] = "Dienstleisterprüfung und Vertragsende"
        },
        PrivacyProviders.Transfer => new Dictionary<string, string>
        {
            ["exporter"] = "Beteiligte, Datenflüsse und Zugriffsorte",
            ["transfer_basis"] = "Übermittlungsgrundlage, Prüfung und Garantien",
            ["approved_by"] = "Freigabe, Nachprüfung und Beendigung"
        },
        PrivacyProviders.Retention => new Dictionary<string, string>
        {
            ["data_set"] = "Datenbestand, Aufbewahrungsgrund und Fristbeginn",
            ["disposal_method"] = "Löschverfahren, Prüfung und Nachweis",
            ["hold_status"] = "Aufbewahrungssperre und Wiedervorlage"
        },
        _ => null
    };
}
