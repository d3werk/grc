using System.Globalization;

namespace D3.Grc.Core;

public static class PrivacyProviders
{
    public const string Processor = "PrivacyProcessor";
    public const string Transfer = "PrivacyTransfer";
    public const string Retention = "PrivacyRetention";

    private const string Topic = "PRIVACY";
    private const string Processing = "PrivacyProcessing";
    private const string InReview = "In Prüfung";
    private const string Active = "Aktiv";
    private const string Approved = "Freigegeben";
    private const string Ended = "Beendet";
    private const string Suspended = "Ausgesetzt";
    private const string NotApplicable = "Keine Auftragsverarbeitung";
    private const string Controller = "Eigenständig Verantwortlicher";
    private const string JointController = "Gemeinsam Verantwortlicher";
    private const string ProcessorRole = "Auftragsverarbeiter";
    private const string SubprocessorRole = "Unterauftragsverarbeiter";
    private const string Pending = "Offen";
    private const string NoSubprocessors = "Keine Unterauftragsverarbeiter vorgesehen";
    private const string SpecificApproval = "Spezifische Genehmigung";
    private const string GeneralApproval = "Allgemeine Genehmigung";
    private const string Adequacy = "Angemessenheitsbeschluss (Art. 45)";
    private const string Safeguards = "Geeignete Garantien (Art. 46)";
    private const string BindingRules = "Verbindliche interne Datenschutzvorschriften (Art. 47)";
    private const string Derogation = "Ausnahme für bestimmte Fälle (Art. 49)";
    private const string NoHold = "Keine aktive Aufbewahrungssperre";
    private const string Hold = "Aufbewahrungssperre aktiv";

    public static ModuleSpec[] Specs { get; } =
    [
        new(Processor, "Auftragsverarbeitung", "Auftragsverarbeitung",
            "Rollen, Weisungen und Verträge nach Art. 28 DSGVO prüfen und Nachprüfungen dokumentieren.", Topic,
            [
                new("provider", "Dienstleister oder Unterauftragsverarbeiter"),
                new("role", "Geprüfte Rolle des Dienstleisters", "select",
                    [Pending, ProcessorRole, SubprocessorRole, Controller, JointController]),
                new("role_rationale", "Begründung der Rollenzuordnung", "long"),
                new("processing_scope", "Gegenstand, Dauer, Art und Zweck der Verarbeitung", "long"),
                new("data_scope", "Datenarten und Kategorien betroffener Personen", "long"),
                new("agreement_ref", "Fundstelle des AV-Vertrags oder anderen bindenden Rechtsinstruments"),
                new("agreement_version", "AV-Vertragsfassung oder Stand"),
                new("effective_on", "Wirksam ab", "date"),
                new("instructions", "Weisungen, Rechte und Pflichten sowie Vertraulichkeit", "long"),
                new("assistance", "Unterstützung bei Betroffenenrechten, Vorfällen und weiteren Pflichten", "long"),
                new("subprocessor_mode", "Umgang mit Unterauftragsverarbeitern", "select",
                    [Pending, NoSubprocessors, SpecificApproval, GeneralApproval]),
                new("subprocessor_record", "Unterauftragskette, Genehmigung und Änderungsverfahren", "long"),
                new("toms", "Technische und organisatorische Maßnahmen mit Fundstellen", "long"),
                new("audit_rights", "Informationszugang, Prüf- und Auditrechte", "long"),
                new("exit_procedure", "Rückgabe und Löschung bei Vertragsende", "long"),
                new("review_on", "Letzte Vertrags- und Dienstleisterprüfung", "date"),
                new("review_result", "Prüfergebnis, Abweichungen und nächste Schritte", "long"),
                new("ended_on", "Beendigung am", "date"),
                new("exit_result", "Nachweis der Rückgabe, Löschung oder begründeten weiteren Aufbewahrung", "long")
            ],
            ["Entwurf", InReview, Active, NotApplicable, Ended], ValidateProcessor),
        new(Transfer, "Drittlandtransfers", "Drittlandtransfer",
            "Übermittlungen und Zugriffe aus Drittländern erfassen und die geprüften Garantien sowie Entscheidungen nachvollziehen.", Topic,
            [
                new("exporter", "Datenexporteur und Rolle"),
                new("importer", "Datenimporteur und Rolle"),
                new("destination", "Drittland oder internationale Organisation"),
                new("transfer_scope", "Zweck, Häufigkeit, Datenkategorien und betroffene Personen", "long"),
                new("onward_transfers", "Zugriffsorte, Fernzugriffe und Weiterübermittlungen", "long"),
                new("transfer_basis", "Dokumentierte Grundlage der Übermittlung", "select",
                    [Pending, Adequacy, Safeguards, BindingRules, Derogation]),
                new("basis_reference", "Fundstelle, Geltungsumfang und Voraussetzungen der Grundlage", "long"),
                new("assessment_on", "Datum der Transferprüfung (TIA, soweit einschlägig)", "date"),
                new("assessment_result", "Bewertung des Drittlandkontexts, der Risiken und der Wirksamkeit der Garantien", "long"),
                new("supplementary_measures", "Ergänzende Maßnahmen oder begründete Einschätzung dazu", "long"),
                new("derogation_scope", "Begründung der Ausnahme und Begrenzung auf den Einzelfall", "long"),
                new("approved_by", "Freigabe durch"),
                new("approved_on", "Freigabedatum", "date"),
                new("approval_result", "Freigabebegründung und gegebenenfalls Auflagen", "long"),
                new("review_on", "Letzte Nachprüfung", "date"),
                new("review_result", "Ergebnis und Änderungen seit der letzten Prüfung", "long"),
                new("stop_reason", "Begründung und Vorkehrungen bei Aussetzung oder Beendigung", "long")
            ],
            ["Entwurf", InReview, Approved, Suspended, Ended], ValidateTransfer),
        new(Retention, "Lösch- und Aufbewahrungsregeln", "Lösch- und Aufbewahrungsregel",
            "Aufbewahrungsgründe, Fristen, Löschwege, Sperren und geprüfte Löschläufe für einen Datenbestand festhalten.", Topic,
            [
                new("data_set", "Datenbestand und Datenkategorien", "long"),
                new("retention_basis", "Aufbewahrungsgrund und maßgebliche Fundstellen", "long"),
                new("period", "Aufbewahrungsdauer"),
                new("start_event", "Auslösendes Ereignis für den Fristbeginn", "long"),
                new("storage", "Systeme, Kopien, Archive und Datensicherungen", "long"),
                new("disposal_method", "Lösch- oder Anonymisierungsverfahren und Zuständigkeit", "long"),
                new("verification_method", "Methode zur Prüfung und Beleg des Löschlaufs", "long"),
                new("verified_on", "Letzte Prüfung eines Löschlaufs", "date"),
                new("verification_result", "Prüfergebnis, Restbestände und Nachweisfundstelle", "long"),
                new("hold_status", "Status einer Aufbewahrungssperre", "select", [NoHold, Hold]),
                new("hold_record", "Sperrgrund, betroffener Umfang und zuständige Freigabe", "long"),
                new("hold_review_due", "Nächste Prüfung der Aufbewahrungssperre", "date")
            ],
            ["Entwurf", InReview, Active, Suspended, "Archiviert"], ValidateRetention)
    ];

    public static ModuleRelation[] Relations { get; } =
    [
        new("Auftragsverarbeitung → VVT", Processor, Processing),
        new("Auftragsverarbeitung → Lieferant", Processor, "Supplier"),
        new("Auftragsverarbeitung → Vertrag", Processor, ContractModule.Kind),
        new("Auftragsverarbeitung → Control", Processor, "Control"),
        new("Auftragsverarbeitung → Maßnahme", Processor, "Measure"),
        new("Drittlandtransfer → VVT", Transfer, Processing),
        new("Drittlandtransfer → Auftragsverarbeitung", Transfer, Processor),
        new("Drittlandtransfer → Lieferant", Transfer, "Supplier"),
        new("Drittlandtransfer → Vertrag", Transfer, ContractModule.Kind),
        new("Drittlandtransfer → Risiko", Transfer, "Risk"),
        new("Drittlandtransfer → Control", Transfer, "Control"),
        new("Drittlandtransfer → Maßnahme", Transfer, "Measure"),
        new("Löschregel → VVT", Retention, Processing),
        new("Löschregel → Auftragsverarbeitung", Retention, Processor),
        new("Löschregel → Control", Retention, "Control"),
        new("Löschregel → Maßnahme", Retention, "Measure")
    ];

    private static void ValidateProcessor(Entry entry, IReadOnlyDictionary<string, string> fields)
    {
        var role = fields.GetValueOrDefault("role");
        var mode = fields.GetValueOrDefault("subprocessor_mode");
        var review = CompletedRecord(fields, "review_on", "review_result", "Vertrags- und Dienstleisterprüfung");
        var ended = CompletedRecord(fields, "ended_on", "exit_result", "abgeschlossenen Auftragsverarbeitung");
        var effective = Date(fields.GetValueOrDefault("effective_on"));

        if (entry.Status is InReview or Active or NotApplicable)
            Need(entry, fields, "Für die Rollenprüfung sind Verantwortung, Dienstleister und Verarbeitungsgegenstand erforderlich.",
                "provider", "processing_scope");
        if (entry.Status == NotApplicable && ((role is not (Controller or JointController)) || !Has(fields, "role_rationale")))
            throw new ArgumentException("Für die Abgrenzung zur Auftragsverarbeitung die verantwortliche Rolle und ihre Begründung dokumentieren.");
        if (entry.Status == Active)
        {
                Need(entry, fields, "Für aktive Auftragsverarbeitung Rollenbegründung, Datenumfang, Vertragsfassung, Weisungen, Unterstützung, TOM, Auditrechte und Beendigungsverfahren dokumentieren.",
                "role_rationale", "data_scope", "agreement_ref", "agreement_version", "effective_on", "instructions", "assistance",
                "toms", "audit_rights", "exit_procedure");
            if (role is not (ProcessorRole or SubprocessorRole) || string.IsNullOrWhiteSpace(entry.DueDate))
                throw new ArgumentException("Für aktive Auftragsverarbeitung geprüfte Auftragsverarbeiterrolle und nächsten Prüftermin erfassen.");
            if (effective > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Das Rechtsinstrument muss für aktive Auftragsverarbeitung bereits wirksam sein.");
            if (mode is not (NoSubprocessors or SpecificApproval or GeneralApproval))
                throw new ArgumentException("Für aktive Auftragsverarbeitung das Verfahren für Unterauftragsverarbeitung dokumentieren.");
        }
        if ((mode is SpecificApproval or GeneralApproval) && !Has(fields, "subprocessor_record"))
            throw new ArgumentException("Unterauftragskette, Genehmigungsnachweis und Änderungsverfahren dokumentieren.");
        if (entry.Status == Ended && ended is null)
            throw new ArgumentException("Für die Beendigung Datum und Nachweis zur Rückgabe, Löschung oder rechtlich begründeten weiteren Aufbewahrung erfassen.");
        if (ended < effective)
            throw new ArgumentException("Das Beendigungsdatum darf nicht vor dem Wirksamkeitsdatum liegen.");
        CheckReviewDate(entry, review);
    }

    private static void ValidateTransfer(Entry entry, IReadOnlyDictionary<string, string> fields)
    {
        var basis = fields.GetValueOrDefault("transfer_basis");
        var assessment = CompletedRecord(fields, "assessment_on", "assessment_result", "Transferprüfung");
        var approval = CompletedRecord(fields, "approved_on", "approval_result", "Freigabe");
        var review = CompletedRecord(fields, "review_on", "review_result", "Nachprüfung");
        if (entry.Status is InReview or Approved)
            Need(entry, fields, "Für die Transferprüfung sind Verantwortung, Exporteur, Importeur, Zielland und Übermittlungsgegenstand erforderlich.",
                "exporter", "importer", "destination", "transfer_scope");
        if (approval is not null && !Has(fields, "approved_by"))
            throw new ArgumentException("Für den Freigabevermerk die freigebende Stelle erfassen.");
        if (entry.Status == Approved)
        {
            if (basis is null or "" or Pending || approval is null || string.IsNullOrWhiteSpace(entry.DueDate))
                throw new ArgumentException("Für die Transferfreigabe sind dokumentierte Grundlage, Freigabevermerk und nächster Prüftermin erforderlich.");
            Need(entry, fields, "Fundstelle der Transfergrundlage, Zugriffsorte und etwaige Weiterübermittlungen dokumentieren.",
                "basis_reference", "onward_transfers");
            if ((basis is Safeguards or BindingRules) && (assessment is null || !Has(fields, "supplementary_measures")))
                throw new ArgumentException("Bei geeigneten Garantien die Transferprüfung und erforderliche ergänzende Maßnahmen oder die Begründung dazu dokumentieren.");
            if (basis == Derogation && !Has(fields, "derogation_scope"))
                throw new ArgumentException("Die Voraussetzungen der Ausnahme und ihre Begrenzung auf den bestimmten Fall dokumentieren.");
            if ((basis is Safeguards or BindingRules) && assessment > approval)
                throw new ArgumentException("Die dokumentierte Transferprüfung muss spätestens am Tag der Freigabe erfolgt sein.");
        }
        if ((entry.Status is Suspended or Ended) && !Has(fields, "stop_reason"))
            throw new ArgumentException("Vorkehrungen und Grund für Aussetzung oder Beendigung des Transfers dokumentieren.");
        CheckReviewDate(entry, review, approval);
    }

    private static void ValidateRetention(Entry entry, IReadOnlyDictionary<string, string> fields)
    {
        var verification = CompletedRecord(fields, "verified_on", "verification_result", "Löschprüfung");
        if (entry.Status is InReview or Active)
            Need(entry, fields, "Für die Prüfung der Löschregel sind Verantwortung, Datenbestand, Aufbewahrungsgrund und Fristbeginn erforderlich.",
                "data_set", "retention_basis", "start_event");
        if (entry.Status == Active)
        {
            Need(entry, fields, "Für eine aktive Löschregel Dauer, Ablagen, Verfahren, Löschprüfung und Sperrstatus erfassen.",
                "period", "storage", "disposal_method", "verification_method", "hold_status");
            if (string.IsNullOrWhiteSpace(entry.DueDate))
                throw new ArgumentException("Für eine aktive Löschregel den nächsten Prüftermin erfassen.");
        }
        if (fields.GetValueOrDefault("hold_status") == Hold)
            Need(entry, fields, "Für eine aktive Aufbewahrungssperre Grund, Umfang, zuständige Freigabe und nächsten Sperrprüftermin dokumentieren.",
                "hold_record", "hold_review_due");
        CheckReviewDate(entry, verification);
    }

    private static bool Has(IReadOnlyDictionary<string, string> fields, string key) =>
        fields.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(RichTextContent.Plain(value));

    private static void Need(Entry entry, IReadOnlyDictionary<string, string> fields, string message, params string[] keys)
    {
        if (string.IsNullOrWhiteSpace(entry.Owner) || keys.Any(key => !Has(fields, key)))
            throw new ArgumentException(message);
    }

    private static DateOnly? CompletedRecord(IReadOnlyDictionary<string, string> fields, string dateKey, string resultKey, string label)
    {
        var date = Date(fields.GetValueOrDefault(dateKey));
        if (date.HasValue != Has(fields, resultKey))
            throw new ArgumentException($"Datum und Ergebnis zur {label} gemeinsam dokumentieren.");
        if (date > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException($"Das erfasste Datum zur {label} darf nicht in der Zukunft liegen.");
        return date;
    }

    private static void CheckReviewDate(Entry entry, params DateOnly?[] milestones)
    {
        var next = Date(entry.DueDate);
        if (milestones.Any(milestone => next < milestone))
            throw new ArgumentException("Der nächste Prüftermin darf nicht vor der letzten dokumentierten Prüfung oder Freigabe liegen.");
    }

    private static DateOnly? Date(string? value) => DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
        DateTimeStyles.None, out var date) ? date : null;

    public static ModuleSeed[] DemoRows
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            string Day(int offset) => today.AddDays(offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            return
            [
                Seed("demo-privacy-avv-contract", ContractModule.Kind, "DS-V-01", "AV-Vertrag für das Kundenportal", Active,
                    "Kundenservice", "Vertragsmanagement (Demo)", Day(90), "Synthetische Vertragsakte zur fiktiven Hosting-Leistung.", new()
                    {
                        ["contract_type"] = "Auftragsverarbeitung", ["internal_party"] = "D3 Demo GmbH",
                        ["counterparty"] = "Beispiel Hosting KG", ["signed_on"] = Day(-120), ["starts_on"] = Day(-110),
                        ["renewal_mode"] = "Unbefristet", ["review_due"] = Day(90),
                        ["document_reference"] = "Demo-Akte AVV-Hosting Fassung 2.0"
                    }),
                Seed("demo-privacy-provider-hosting", Processor, "DS-AV-01", "Hosting des Kundenportals", Active,
                    "Kundenservice", "Datenschutzkoordination (Demo)", Day(64), "Synthetische Auftragsverarbeitung mit geprüfter Vertragsakte.", new()
                    {
                        ["provider"] = "Beispiel Hosting KG", ["role"] = ProcessorRole,
                        ["role_rationale"] = "Der Partner betreibt das Portal nach Weisung der fiktiven Auftraggeberin.",
                        ["processing_scope"] = "Hosting und Betriebsunterstützung des Portals während der Vertragslaufzeit.",
                        ["data_scope"] = "Konto- und Ticketdaten von Portalnutzern, Betriebsprotokolle der Administrationsrollen.",
                        ["agreement_ref"] = "Synthetische Vertragsakte DS-V-01, Anlagen A–D", ["agreement_version"] = "2.0",
                        ["effective_on"] = Day(-110), ["instructions"] = "Zugriffe nur für freigegebene Betriebsaufgaben nach Ticket und Vertraulichkeitsverpflichtung.",
                        ["assistance"] = "Auskunft und Löschung im Portal unterstützen, Vorfälle über den vereinbarten Bereitschaftskanal melden.",
                        ["subprocessor_mode"] = SpecificApproval,
                        ["subprocessor_record"] = "Im fiktiven Umfang ist ein Rechenzentrum genehmigt. Weitere Dienste erst nach gesonderter Freigabe anbinden.",
                        ["toms"] = "Simulierte TOM-Anlage mit Rollenprüfung, Protokollierung und getrennten Datensicherungen.",
                        ["audit_rights"] = "Prüfbericht anfordern und bei Anlass ergänzende Prüfung vereinbaren.",
                        ["exit_procedure"] = "Daten im vereinbarten Format zurückgeben. Kopien nach Freigabe entfernen und Ergebnis bestätigen.",
                        ["review_on"] = Day(-30), ["review_result"] = "Synthetische Stichprobe zu Zugangsrollen und Vertragsanhängen dokumentiert."
                    }),
                Seed("demo-privacy-transfer-support", Transfer, "DS-DT-01", "Vorgesehener Drittlandzugriff im Support", InReview,
                    "Kundenservice", "Datenschutzkoordination (Demo)", Day(12), "Fiktiver Prüffall für einen vorgeschlagenen Fernzugriff.", new()
                    {
                        ["exporter"] = "D3 Demo GmbH, Verantwortliche", ["importer"] = "Fiktiver Supportdienst, Auftragsverarbeiter",
                        ["destination"] = "USA (synthetische Fallannahme)",
                        ["transfer_scope"] = "Geplanter sporadischer Fernzugriff auf technische Tickets von Portalnutzern.",
                        ["onward_transfers"] = "Geplante Zugriffsorte und Weiterübermittlungen im Prüftermin bestätigen.",
                        ["transfer_basis"] = Safeguards,
                        ["basis_reference"] = "Fiktive Prüffassung einer Vertragsanlage. Modul und Geltungsumfang werden beurteilt."
                    }),
                Seed("demo-privacy-retention-support", Retention, "DS-L-01", "Löschregel für Portaltickets", Active,
                    "Kundenservice", "Portalbetrieb (Demo)", Day(55), "Synthetische Löschregel mit dokumentierter Stichprobe.", new()
                    {
                        ["data_set"] = "Bearbeitete Portaltickets und zugehörige Anhänge.",
                        ["retention_basis"] = "Interne Demo-Verfahrensregel zur Nachbearbeitung abgeschlossener Tickets.",
                        ["period"] = "6 Monate nach Fallabschluss (Demo)", ["start_event"] = "Sachlicher Abschluss im Ticketsystem.",
                        ["storage"] = "Portal, Suchindex und rollierende Datensicherungen.",
                        ["disposal_method"] = "Automatisiert löschen, Index aktualisieren und Rücksicherungen gemäß Wiederanlaufverfahren prüfen.",
                        ["verification_method"] = "Löschprotokoll mit ausgewählten Einträgen und Suchindex abgleichen.",
                        ["verified_on"] = Day(-17), ["verification_result"] = "Demo-Prüflauf: fünf simulierte ausgewählte Einträge im Portal und Index entfernt.",
                        ["hold_status"] = NoHold
                    }),
                Seed("demo-privacy-retention-hr", Retention, "DS-L-02", "Löschregel für fiktive Personaltestdaten", Active,
                    "Personal", "Personalorganisation (Demo)", Day(31), "Synthetisches Beispiel einer befristeten Aufbewahrungssperre.", new()
                    {
                        ["data_set"] = "Synthetische Vorgänge zur Schulung des Umgangs mit Personaldaten.",
                        ["retention_basis"] = "Interne Schulungsregel mit befristetem Nachprüfungsbedarf in einem Übungsfall.",
                        ["period"] = "30 Tage ab Ende der Schulung (Demo)", ["start_event"] = "Freigabe des Schulungsabschlusses.",
                        ["storage"] = "Getrennte Schulungsdatenbank und zugehöriges Testarchiv.",
                        ["disposal_method"] = "Schulungsfälle und Archivkopien unter Berücksichtigung der fallbezogenen Sperre bereinigen.",
                        ["verification_method"] = "Prüfliste der freigegebenen Datensätze mit dem Systemprotokoll abgleichen.",
                        ["hold_status"] = Hold, ["hold_record"] = "Demo-Sperre für Übungsakte T-17 bis zur internen Freigabe des Nachprüfungsprotokolls.",
                        ["hold_review_due"] = Day(9)
                    })
            ];
        }
    }

    public static ModuleLink[] DemoLinks { get; } =
    [
        new("demo-privacy-provider-hosting", "demo-privacy-vvt-service", "Auftragsverarbeitung → VVT", "Der Dienstleister betreibt die Plattform für den beschriebenen Serviceprozess."),
        new("demo-privacy-provider-hosting", "demo-supplier-01", "Auftragsverarbeitung → Lieferant", "Dieser Lieferant erbringt die fiktive Hosting-Leistung."),
        new("demo-privacy-provider-hosting", "demo-privacy-avv-contract", "Auftragsverarbeitung → Vertrag", "Die geprüfte Vertragsfassung liegt in dieser synthetischen Vertragsakte."),
        new("demo-privacy-provider-hosting", "demo-control-01", "Auftragsverarbeitung → Control", "Das Control stützt die Prüfung der Support-Zugänge."),
        new("demo-privacy-transfer-support", "demo-privacy-vvt-service", "Drittlandtransfer → VVT", "Der geplante Fernzugriff betrifft die Verarbeitung der Supportanfragen."),
        new("demo-privacy-transfer-support", "demo-risk-01", "Drittlandtransfer → Risiko", "Bei zusätzlichem Fernzugriff werden die vorhandenen Zugriffsbeschränkungen überprüft."),
        new("demo-privacy-retention-support", "demo-privacy-vvt-service", "Löschregel → VVT", "Die Regel steuert die Aufbewahrung der zugehörigen Portaltickets."),
        new("demo-privacy-retention-support", "demo-privacy-provider-hosting", "Löschregel → Auftragsverarbeitung", "Der Hostingpartner unterstützt die protokollierte Entfernung der Ticketkopien."),
        new("demo-privacy-retention-hr", "demo-privacy-vvt-hr", "Löschregel → VVT", "Die Aufbewahrungsregel wird dem fiktiven Personalbereich zugeordnet."),
        new("demo-privacy-retention-hr", "demo-privacy-02", "Löschregel → Control", "Das Control dokumentiert den Löschvorgang in der getrennten Schulungsumgebung.")
    ];

    private static ModuleSeed Seed(string id, string kind, string code, string title, string status, string scope, string owner,
        string due, string body, Dictionary<string, string> fields) => new(new Entry
        {
            Id = id, Kind = kind, Code = code, Title = title, Status = status, Scope = scope, Owner = owner,
            DueDate = due, Body = body
        }, Topic, fields);
}
