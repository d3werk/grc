using System.Globalization;

namespace D3.Grc.Core;

public static class PrivacyProcessing
{
    public const string Topic = "PRIVACY";
    public const string Processing = "PrivacyProcessing";
    public const string Assessment = "PrivacyAssessment";
    public const string ControllerRole = "Verantwortlicher";
    public const string JointControllerRole = "Gemeinsam Verantwortlicher";
    public const string ProcessorRole = "Auftragsverarbeiter";
    public const string ActiveStatus = "Aktiv";
    public const string ReviewStatus = "In Prüfung";
    public const string CompletedStatus = "Abgeschlossen";
    public const string AssessmentProcessingRelation = "DSFA → Verarbeitung";

    private const string TransferPending = "Noch zu prüfen";
    private const string NoTransfer = "Keine Drittlandübermittlung";
    private const string TransferPresent = "Drittlandübermittlung vorgesehen";
    private const string DpoPending = "Einbindung offen";
    private const string DpoOpinion = "Stellungnahme dokumentiert";
    private const string NoDpo = "Keine DSB-Benennung";
    private const string ConsultationPending = "Noch zu prüfen";
    private const string ConsultationUnneeded = "Nicht erforderlich";
    private const string ConsultationRequired = "Erforderlich";
    private const string ConsultationInProgress = "Läuft";
    private const string ConsultationCompleted = "Abgeschlossen";
    private const string OpenDecision = "Offen";
    private const string Approved = "Freigegeben";
    private const string Conditional = "Mit Auflagen freigegeben";
    private const string Deferred = "Zurückgestellt";
    private const string Rejected = "Abgelehnt";
    private const string HighRisk = "Hoch";

    public static ModuleSpec[] Specs { get; } =
    [
        new(Processing, "Verzeichnis der Verarbeitungstätigkeiten", "Verarbeitungstätigkeit",
            "Verarbeitungen nach Art. 30 DSGVO für Verantwortliche und Auftragsverarbeiter dokumentieren.", Topic,
            [
                new("legal_role", "Datenschutzrechtliche Rolle", "select", [ControllerRole, JointControllerRole, ProcessorRole]),
                new("organisation_contact", "Name und Kontaktdaten der eigenen Organisation", "long"),
                new("controller_contacts", "Auftraggebende Verantwortliche und jeweilige Kontaktdaten", "long"),
                new("joint_controller_contacts", "Gemeinsam Verantwortliche und Kontaktdaten", "long"),
                new("representative_contact", "Vertretung und Kontaktdaten, soweit zutreffend", "long"),
                new("dpo_contact", "Datenschutzbeauftragte und Kontaktdaten, soweit zutreffend", "long"),
                new("purposes", "Zwecke der Verarbeitung", "long"),
                new("legal_basis", "Rechtsgrundlagen und Begründung der Zuordnung", "long"),
                new("data_subjects", "Kategorien betroffener Personen", "long"),
                new("personal_data_categories", "Kategorien personenbezogener Daten", "long"),
                new("processing_categories", "Verarbeitungskategorien je auftraggebender Stelle", "long"),
                new("recipients", "Empfänger oder Empfängerkategorien", "long"),
                new("transfer_status", "Übermittlung an Drittländer oder internationale Organisationen", "select",
                    [TransferPending, NoTransfer, TransferPresent]),
                new("transfers", "Drittländer, internationale Organisationen und einschlägige Garantien", "long"),
                new("retention", "Löschfristen je Datenkategorie, soweit möglich", "long"),
                new("technical_measures", "Allgemeine Beschreibung der technischen und organisatorischen Maßnahmen", "long"),
                new("last_review_on", "Datum der letzten Überprüfung", "date"),
                new("review_result", "Prüfvermerk und Anlass zur erneuten Überprüfung", "long")
            ], ["Entwurf", ReviewStatus, ActiveStatus, "Beendet", "Archiviert"], ValidateProcessing),
        new(Assessment, "Datenschutz-Folgenabschätzungen", "Datenschutz-Folgenabschätzung",
            "Anlass, Erforderlichkeit, Risiken für betroffene Personen, Schutzmaßnahmen und Entscheidung nachhalten.", Topic,
            [
                new("screening_reason", "Anlass und Begründung des Prüferfordernisses", "long"),
                new("processing_description", "Geplante Verarbeitung, Zwecke, Datenflüsse und beteiligte Stellen", "long"),
                new("necessity", "Erforderlichkeit der Verarbeitung und geprüfte Alternativen", "long"),
                new("proportionality", "Verhältnismäßigkeit im Verhältnis zum Zweck", "long"),
                new("risks_to_individuals", "Risiken für Rechte und Freiheiten betroffener Personen", "long"),
                new("safeguards", "Schutzmaßnahmen, Nachweise und geplante Wirksamkeitsprüfung", "long"),
                new("residual_risk_level", "Höchstes verbleibendes Risiko für betroffene Personen", "select",
                    ["Gering", "Mittel", HighRisk]),
                new("residual_risk", "Begründung des verbleibenden Risikos", "long"),
                new("dpo_status", "Einbindung der Datenschutzbeauftragten", "select", [DpoPending, DpoOpinion, NoDpo]),
                new("dpo_opinion", "Rat der Datenschutzbeauftragten und Umgang mit der Stellungnahme", "long"),
                new("persons_views", "Sicht betroffener Personen oder Begründung zur Einholung, soweit angezeigt", "long"),
                new("consultation_status", "Vorherige Konsultation der Aufsichtsbehörde", "select",
                    [ConsultationPending, ConsultationUnneeded, ConsultationRequired, ConsultationInProgress, ConsultationCompleted]),
                new("consultation_record", "Begründung, Aktenzeichen, Datum und Ergebnis der Konsultation", "long"),
                new("decision", "Entscheidung über die Verarbeitung", "select", [OpenDecision, Approved, Conditional, Deferred, Rejected]),
                new("decision_conditions", "Begründung der Entscheidung, Auflagen und Wiedervorlage", "long"),
                new("decision_by", "Entscheidung verantwortet durch"),
                new("decision_on", "Datum der Entscheidung", "date")
            ], ["Entwurf", ReviewStatus, CompletedStatus, "Archiviert"], ValidateAssessment)
    ];

    public static ModuleRelation[] Relations { get; } =
    [
        new("Verarbeitung → Control", Processing, "Control"),
        new("Verarbeitung → Geschäftsprozess", Processing, "BusinessProcess"),
        new("Verarbeitung → Lieferant", Processing, "Supplier"),
        new("Verarbeitung → Risiko", Processing, "Risk"),
        new(AssessmentProcessingRelation, Assessment, Processing),
        new("DSFA → Risiko", Assessment, "Risk"),
        new("DSFA → Control", Assessment, "Control"),
        new("DSFA → Maßnahme", Assessment, "Measure")
    ];

    private static void ValidateProcessing(Entry entry, IReadOnlyDictionary<string, string> fields)
    {
        string Field(string key) => fields.GetValueOrDefault(key, "").Trim();

        var date = ReadPastDate(Field("last_review_on"), "Datum der letzten VVT-Überprüfung");
        if (date.HasValue != (Field("review_result").Length > 0))
            throw new ArgumentException("Für eine abgeschlossene VVT-Überprüfung Datum und Prüfvermerk gemeinsam erfassen.");
        if (date.HasValue && ReadDate(entry.DueDate) < date)
            throw new ArgumentException("Der nächste Prüftermin darf nicht vor der letzten VVT-Überprüfung liegen.");
        if (Field("transfer_status") == TransferPresent && Field("transfers").Length == 0)
            throw new ArgumentException("Erfassen Sie bei der Drittlandübermittlung die betroffenen Länder oder Organisationen und die einschlägigen Garantien.");

        if (entry.Status != ActiveStatus)
            return;

        if (string.IsNullOrWhiteSpace(entry.Owner) || ReadDate(entry.DueDate) is null || Field("organisation_contact").Length == 0)
            throw new ArgumentException("Für einen aktiven VVT-Eintrag sind Organisationskontakt, interne Verantwortung und nächster Prüftermin erforderlich.");
        if (Field("transfer_status") is "" or TransferPending)
            throw new ArgumentException("Klärung zu Drittlandübermittlungen vor der Aktivierung dokumentieren.");

        var role = Field("legal_role");
        if (role == ProcessorRole)
        {
            if (Field("controller_contacts").Length == 0 || Field("processing_categories").Length == 0)
                throw new ArgumentException("Für die Auftragsverarbeitung die verantwortlichen Auftraggeber und die Verarbeitungskategorien je Auftraggeber erfassen.");
            return;
        }

        if (role is not (ControllerRole or JointControllerRole))
            throw new ArgumentException("Für einen aktiven VVT-Eintrag die datenschutzrechtliche Rolle auswählen.");
        if (role == JointControllerRole && Field("joint_controller_contacts").Length == 0)
            throw new ArgumentException("Namen und Kontakt der gemeinsam Verantwortlichen ergänzen.");
        if (Field("purposes").Length == 0 || Field("data_subjects").Length == 0 ||
            Field("personal_data_categories").Length == 0 || Field("recipients").Length == 0)
            throw new ArgumentException("Für die verantwortliche Stelle Zwecke, betroffene Personen, Datenkategorien und Empfänger dokumentieren.");
    }

    private static void ValidateAssessment(Entry entry, IReadOnlyDictionary<string, string> fields)
    {
        string Field(string key) => fields.GetValueOrDefault(key, "").Trim();

        var decision = Field("decision");
        var consultation = Field("consultation_status");
        var risk = Field("residual_risk_level");
        var dpo = Field("dpo_status");
        var approved = decision is Approved or Conditional;
        var complete = entry.Status == CompletedStatus;
        var decisionDate = ReadPastDate(Field("decision_on"), "DSFA-Entscheidungsdatum");

        if (entry.Status is ReviewStatus or CompletedStatus || approved)
        {
            if (string.IsNullOrWhiteSpace(entry.Owner) || Field("screening_reason").Length == 0 || Field("processing_description").Length == 0)
                throw new ArgumentException("Für die DSFA-Prüfung Verantwortung, Prüfanlass und Beschreibung der geplanten Verarbeitung erfassen.");
        }
        if (dpo == DpoOpinion && Field("dpo_opinion").Length == 0)
            throw new ArgumentException("Halten Sie den Rat der Datenschutzbeauftragten und den Umgang damit fest.");
        if (risk.Length > 0 && Field("residual_risk").Length == 0)
            throw new ArgumentException("Bewertung des verbleibenden Risikos begründen.");
        if (consultation is ConsultationInProgress or ConsultationCompleted && Field("consultation_record").Length == 0)
            throw new ArgumentException("Verlauf oder Ergebnis der vorherigen Konsultation mit einer Nachweisreferenz dokumentieren.");
        if (decision is not ("" or OpenDecision) &&
            (!decisionDate.HasValue || Field("decision_by").Length == 0 || Field("decision_conditions").Length == 0))
            throw new ArgumentException("Für die DSFA-Entscheidung zuständige Stelle, Datum und Begründung einschließlich etwaiger Auflagen erfassen.");
        if (decisionDate.HasValue && ReadDate(entry.DueDate) < decisionDate)
            throw new ArgumentException("Der nächste Prüftermin darf nicht vor der DSFA-Entscheidung liegen.");

        if (!(complete || approved))
            return;

        if (Field("necessity").Length == 0 || Field("proportionality").Length == 0 ||
            Field("risks_to_individuals").Length == 0 || Field("safeguards").Length == 0 || risk.Length == 0)
            throw new ArgumentException("Zum DSFA-Abschluss Erforderlichkeit, Verhältnismäßigkeit, Risiken für Betroffene, Schutzmaßnahmen und Restrisiko bewerten.");
        if (dpo is "" or DpoPending || consultation is "" or ConsultationPending)
            throw new ArgumentException("Für den DSFA-Abschluss die Einbindung der Datenschutzbeauftragten und die Entscheidung zur vorherigen Konsultation dokumentieren.");
        if (decision is "" or OpenDecision)
            throw new ArgumentException("Für den DSFA-Abschluss eine begründete Verarbeitungsentscheidung erfassen.");
        if (approved && ReadDate(entry.DueDate) is null)
            throw new ArgumentException("Für den freigegebenen Einsatz den nächsten DSFA-Prüftermin erfassen.");
        if (approved && (risk == HighRisk || consultation is ConsultationRequired or ConsultationInProgress) && consultation != ConsultationCompleted)
            throw new ArgumentException("Die Verarbeitung kann erst nach Abschluss der erforderlichen vorherigen Konsultation als freigegeben geführt werden.");
    }

    private static DateOnly? ReadDate(string value) => DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture,
        DateTimeStyles.None, out var date) && date != DateOnly.MinValue ? date : null;

    private static DateOnly? ReadPastDate(string value, string label)
    {
        if (value.Length == 0)
            return null;
        var date = ReadDate(value);
        if (date is null || date > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException($"{label} als tatsächliches Datum bis einschließlich heute erfassen.");
        return date;
    }

    public static ModuleSeed[] DemoRows
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            string DateText(int days) => today.AddDays(days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            return
            [
                Demo("demo-privacy-vvt-service", Processing, "VVT-01", "Serviceanfragen bearbeiten", "Kundenservice",
                    "Serviceleitung (Demo)", ActiveStatus, DateText(85),
                    "Synthetisches Beispiel für eine Verarbeitung in eigener Verantwortung. Die Angaben dienen zum Durchspielen des Registers.", new()
                    {
                        ["legal_role"] = ControllerRole,
                        ["organisation_contact"] = "Musterbetrieb (Demo), Datenschutzkontakt im fiktiven Organisationsverzeichnis.",
                        ["dpo_contact"] = "Rolle Datenschutzbeauftragte, Kontakt im Demo-Organisationsverzeichnis.",
                        ["purposes"] = "Anfragen annehmen, dem zuständigen Team zuordnen und ihre Bearbeitung nachhalten.",
                        ["legal_basis"] = "Im Beispielsachverhalt Bearbeitung einer vertraglichen Anfrage. Andere Anliegen separat einordnen.",
                        ["data_subjects"] = "Anfragende Kunden und deren Kontaktpersonen.",
                        ["personal_data_categories"] = "Kontaktangaben, Ticketkennung, Anliegen, Korrespondenz und Bearbeitungsstatus.",
                        ["recipients"] = "Zuständige Serviceteams und fiktiver Hostingdienstleister nach Weisung.",
                        ["transfer_status"] = NoTransfer,
                        ["retention"] = "Demo-Regel für den Ticketbestand: sechs Monate nach Abschluss. Vertragliche Aufbewahrung und Sperrgründe je Fall prüfen.",
                        ["technical_measures"] = "Rollenbasierter Zugang, Mehrfaktorauthentifizierung, Protokollierung der Rechteänderungen und Löschstichprobe.",
                        ["last_review_on"] = DateText(-5),
                        ["review_result"] = "Demo-Prüfung von Berechtigungsrollen und Ticketkategorien. Erneute Prüfung bei Austausch des Portals."
                    }),
                Demo("demo-privacy-vvt-hr", Processing, "VVT-02", "Bewerbungen bearbeiten", "Personal",
                    "Personalmanagement (Demo)", ActiveStatus, DateText(70),
                    "Synthetisches Beispiel für einen Personalprozess. Bewerbungen werden manuell gesichtet. Eine mögliche Erweiterung wird separat bewertet.", new()
                    {
                        ["legal_role"] = ControllerRole,
                        ["organisation_contact"] = "Musterbetrieb (Demo), Personalmanagement und Datenschutzkontakt im fiktiven Organisationsverzeichnis.",
                        ["purposes"] = "Bewerbungen entgegennehmen, Rückfragen beantworten und die Auswahlentscheidung dokumentieren.",
                        ["legal_basis"] = "Für tatsächliche Stellenbesetzungen Erforderlichkeit und Rechtsgrundlage je Verfahrensschritt durch die Fachstelle bewerten.",
                        ["data_subjects"] = "Bewerbende und benannte Ansprechpersonen.",
                        ["personal_data_categories"] = "Kontaktinformationen, Lebenslauf, Qualifikationsbelege und Auswahlvermerke.",
                        ["recipients"] = "Berechtigte Personalrollen und zuständige verantwortliche Personen des Auswahlverfahrens.",
                        ["transfer_status"] = NoTransfer,
                        ["retention"] = "Im Demo-Register Abschluss der Bewerbung als Löschtrigger. Produktive Fristen legt die zuständige Fachstelle fest.",
                        ["technical_measures"] = "Eingeschränkte Personalrollen, geschützter Dokumentenzugriff und protokollierte Löschstichproben."
                    }),
                Demo("demo-privacy-vvt-processor", Processing, "VVT-03", "Supporttickets nach Weisung bearbeiten", "Kundenservice",
                    "Supportkoordination (Demo)", ActiveStatus, DateText(100),
                    "Synthetisches Beispiel für das Verzeichnis nach Art. 30 Abs. 2 DSGVO für Auftragsverarbeiter.", new()
                    {
                        ["legal_role"] = ProcessorRole,
                        ["organisation_contact"] = "Musterbetrieb (Demo), Supportkoordination im fiktiven Organisationsverzeichnis.",
                        ["controller_contacts"] = "Fiktiver Auftraggeber Servicepartner, Kontaktstelle im Demo-Auftrag dokumentiert.",
                        ["processing_categories"] = "Für den Servicepartner Tickets entgegennehmen, Kategorien zuweisen und nach Weisung an dessen Team übergeben.",
                        ["transfer_status"] = NoTransfer,
                        ["technical_measures"] = "Getrennte Mandantenzugänge, weisungsbezogene Freigaben und befristete Projektrollen."
                    }),
                Demo("demo-privacy-dsfa-service", Assessment, "DSFA-01", "Stichwortauswertung im Serviceportal", "Kundenservice",
                    "Serviceleitung (Demo)", CompletedStatus, DateText(55),
                    "Synthetische Folgenabschätzung zur aggregierten Auswertung von Serviceanfragen.", new()
                    {
                        ["screening_reason"] = "Vor dem Pilotbetrieb wurde geprüft, welche Auswirkungen die Auswertung von Meldungen auf betroffene Personen hat.",
                        ["processing_description"] = "Kategoriekennzahlen je Woche berechnen. Freitext und Referenzen auf einzelne Tickets bleiben im Ursprungssystem.",
                        ["necessity"] = "Die Wochenwerte dienen der Einsatzplanung. Für diesen Zweck reichen Ticketkategorien und keine personenbezogenen Freitexte aus.",
                        ["proportionality"] = "Kleine Gruppen ausblenden und keine Auswertung einzelner Personen veröffentlichen.",
                        ["risks_to_individuals"] = "Ableitung eines Anliegens aus seltenen Kategorien oder Kombinationen mit bekannten Ereignissen.",
                        ["safeguards"] = "Mindestgruppengröße, keine Drill-down-Funktion und Stichprobe vor Veröffentlichung.",
                        ["residual_risk_level"] = "Gering",
                        ["residual_risk"] = "Bei den geprüften Demo-Daten lassen sich einzelne Anliegen aus der freigegebenen Ansicht kaum ableiten.",
                        ["dpo_status"] = DpoOpinion,
                        ["dpo_opinion"] = "Demo-Stellungnahme befürwortet aggregierte Werte unter der Voraussetzung, dass kleine Gruppen ausgeblendet bleiben.",
                        ["consultation_status"] = ConsultationUnneeded,
                        ["consultation_record"] = "Im simulierten Entscheidungssachverhalt verbleibt nach den beschriebenen Maßnahmen kein hohes Risiko.",
                        ["decision"] = Conditional,
                        ["decision_conditions"] = "Pilot unter den geprüften Ausblendungsregeln. Freitextauswertungen benötigen eine neue Prüfung.",
                        ["decision_by"] = "Fiktive Serviceleitung",
                        ["decision_on"] = DateText(-8)
                    }),
                Demo("demo-privacy-dsfa-hr", Assessment, "DSFA-02", "Digitale Vorsortierung von Bewerbungen", "Personal",
                    "Personalmanagement (Demo)", ReviewStatus, DateText(12),
                    "Synthetische Prüfung eines geplanten Piloten mit möglichen Folgen für den Zugang zu Beschäftigung.", new()
                    {
                        ["screening_reason"] = "Eine geplante automatisierte Vorsortierung könnte die Beurteilung von Bewerbenden beeinflussen.",
                        ["processing_description"] = "Im Pilot sollen ausgewählte Qualifikationsmerkmale sortiert werden. Der Pilot verwendet synthetische Bewerbungsmuster.",
                        ["necessity"] = "Vergleich mit manueller Bearbeitung und regelbasierter Checkliste wird vorbereitet.",
                        ["risks_to_individuals"] = "Fehleinstufung mit Ausschluss oder verzögerter Sichtung. Benachteiligung durch intransparente Merkmale.",
                        ["safeguards"] = "Alle Pilotfälle zusätzlich manuell prüfen und Entscheidungen auf fachliche Kriterien zurückführen.",
                        ["dpo_status"] = DpoPending,
                        ["consultation_status"] = ConsultationPending,
                        ["decision"] = OpenDecision
                    })
            ];
        }
    }

    public static ModuleLink[] DemoLinks { get; } =
    [
        new("demo-privacy-vvt-service", "demo-process-case", "Verarbeitung → Geschäftsprozess", "Serviceanfragen werden in diesem Prozess bearbeitet."),
        new("demo-privacy-vvt-service", "demo-supplier-01", "Verarbeitung → Lieferant", "Der fiktive Hostingdienstleister betreibt die Ablage für das Serviceportal."),
        new("demo-privacy-vvt-service", "demo-control-01", "Verarbeitung → Control", "Die Rezertifizierung prüft die betrieblich benötigten Zugriffsbefugnisse."),
        new("demo-privacy-vvt-service", "demo-risk-01", "Verarbeitung → Risiko", "Das Risiko betrifft den Zugriff auf Serviceanfragen."),
        new("demo-privacy-vvt-hr", "demo-privacy-02", "Verarbeitung → Control", "Der Prüffall bewertet den Löschvorgang im Personalbereich."),
        new("demo-privacy-dsfa-service", "demo-privacy-vvt-service", AssessmentProcessingRelation, "Die Stichwortauswertung betrifft das Verfahren zum Bearbeiten von Serviceanfragen."),
        new("demo-privacy-dsfa-hr", "demo-privacy-vvt-hr", AssessmentProcessingRelation, "Die geplante Vorsortierung erweitert den bestehenden Bewerbungsprozess.")
    ];

    private static ModuleSeed Demo(string id, string kind, string code, string title, string scope, string owner,
        string status, string due, string body, Dictionary<string, string> fields) => new(new Entry
        {
            Id = id, Kind = kind, Code = code, Title = title, Scope = scope, Owner = owner,
            Status = status, DueDate = due, Body = body, SourceId = "GDPR"
        }, Topic, fields);
}
