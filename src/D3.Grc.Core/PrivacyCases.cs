using System.Globalization;

namespace D3.Grc.Core;

public sealed record PrivacyCaseDeadline(string Label, DateOnly? DueDate, DateTimeOffset? DueAt, DateOnly? InitialDate = null);

public static class PrivacyCases
{
    public const string Request = "PrivacyRequest";
    public const string Incident = "PrivacyIncident";
    private const string Topic = "PRIVACY";
    private const string Closed = "Abgeschlossen";
    private const string Controller = "Verantwortlicher";
    private const string Processor = "Auftragsverarbeiter";
    private const string Breach = "Datenschutzverletzung festgestellt";
    private const string NoBreach = "Keine Datenschutzverletzung festgestellt";
    private const string UnlikelyRisk = "Risiko unwahrscheinlich";
    private const string HighRisk = "Hohes Risiko";
    private const string NotifyAuthority = "Meldung erforderlich";
    private const string PrecautionaryNotice = "Vorsorglich gemeldet";
    private const string NoAuthorityNotice = "Keine Meldung erforderlich";
    private const string NotifyPersons = "Direkte Benachrichtigung";
    private const string OrderedNotice = "Behördlich angeordnete Benachrichtigung";
    private const string PublicNotice = "Öffentliche oder gleich wirksame Bekanntmachung";
    private const string NoHighRisk = "Kein hohes Risiko";
    private const string ProtectedData = "Wirksame Schutzvorkehrungen";
    private const string RiskReduced = "Hohes Risiko nachträglich abgewendet";
    private const string Fulfilled = "Erfüllt";
    private const string Partial = "Teilweise erfüllt";
    private const string Refused = "Abgelehnt";
    private const string Withdrawn = "Zurückgenommen";
    private const string Access = "Auskunft · Art. 15";
    private const string Rectification = "Berichtigung · Art. 16";
    private const string Erasure = "Löschung · Art. 17";
    private const string Restriction = "Einschränkung · Art. 18";
    private const string NoExtraIdentity = "Kein zusätzlicher Nachweis erforderlich";
    private const string IdentityVerified = "Identität angemessen geprüft";

    private static readonly string[] TimestampFormats = ["yyyy-MM-dd'T'HH:mmzzz", "yyyy-MM-dd'T'HH:mm:sszzz"];

    public static ModuleSpec[] Specs { get; } =
    [
        new(Request, "Betroffenenanfragen", "Betroffenenanfrage",
            "Anfragen nach Art. 12 und 15–22 DSGVO fristbezogen bearbeiten. Verwenden Sie Aktenzeichen und halten Sie personenbezogene Inhalte in der geschützten Fallakte.", Topic,
            [
                new("case_reference", "Pseudonymisierte Aktenreferenz"),
                new("right", "Vorrangiges Betroffenenrecht", "select", [Access, Rectification, Erasure, Restriction,
                    "Information über Empfänger · Art. 19", "Datenübertragbarkeit · Art. 20", "Widerspruch · Art. 21",
                    "Automatisierte Entscheidung · Art. 22"]),
                new("received_on", "Anfrage eingegangen am", "date"),
                new("intake_channel", "Eingangskanal oder interne Weiterleitung"),
                new("request_scope", "Anliegen, weitere Rechte und betroffene Systeme", "long"),
                new("identity", "Status der Identitätsprüfung", "select", ["Offen", NoExtraIdentity, IdentityVerified, "Zusatzangaben angefragt"]),
                new("identity_note", "Identitätsprüfung oder begründete Rückfrage", "long"),
                new("search_and_actions", "Geprüfte Bestände, Schutz Dritter und ausgeführte Maßnahmen", "long"),
                new("recipient_followup", "Empfängerinformation nach Art. 19 oder Grund für Entfall", "long"),
                new("extension_notified_on", "Fristverlängerung mitgeteilt am", "date"),
                new("extension_reason", "Begründung der Verlängerung und Nachweisreferenz", "long"),
                new("decision", "Bearbeitungsentscheidung", "select", ["Offen", Fulfilled, Partial, Refused, Withdrawn]),
                new("decision_reason", "Entscheidungsgründe, Rechtsgrundlage und etwaige Kostenentscheidung", "long"),
                new("remedies_notice", "Hinweis auf Aufsichtsbeschwerde und gerichtlichen Rechtsbehelf", "select", ["Erteilt", "Offen"]),
                new("response_on", "Antwort übermittelt am", "date"),
                new("response_channel", "Übermittlungsweg und Schutz der Antwort"),
                new("withdrawn_on", "Rücknahme der Anfrage eingegangen am", "date"),
                new("disposition_reference", "Nachweisreferenz zur Antwort oder Rücknahme")
            ],
            ["Entwurf", "Eingegangen", "In Prüfung", "In Umsetzung", Closed], ValidateRequest),
        new(Incident, "Datenschutzverletzungen", "Datenschutzverletzung",
            "Datenschutzvorfälle nach Art. 33 und 34 DSGVO bewerten, Meldeentscheidungen begründen und Belege referenzieren.", Topic,
            [
                new("case_reference", "Pseudonymisierte Aktenreferenz"),
                new("role", "Rolle bei der betroffenen Verarbeitung", "select", [Controller, Processor]),
                new("breach_assessment", "Prüfergebnis zur Datenschutzverletzung", "select", ["Prüfung offen", Breach, NoBreach]),
                new("impact_type", "Art der Beeinträchtigung", "select", ["Vertraulichkeit", "Integrität", "Verfügbarkeit", "Mehrere Schutzdimensionen", "Offen"]),
                new("detected_at", "Erstes Signal mit Zeitzone", "datetime"),
                new("aware_at", "Kenntnis der Datenschutzverletzung mit Zeitzone", "datetime"),
                new("facts", "Sachverhalt, Informationsquelle und Zeitbezug", "long"),
                new("affected_categories", "Betroffenen- und Datenkategorien, ungefähre Umfänge", "long"),
                new("risk", "Risiko für die Rechte und Freiheiten", "select", ["Offen", UnlikelyRisk, "Risiko", HighRisk]),
                new("risk_reason", "Wahrscheinlichkeit, Schwere und voraussichtliche Folgen", "long"),
                new("containment", "Abhilfemaßnahmen und Maßnahmen zur Risikominderung", "long"),
                new("controller_notified_at", "Verantwortlichen informiert mit Zeitzone", "datetime"),
                new("controller_notice_reference", "Nachweisreferenz der Mitteilung an den Verantwortlichen"),
                new("authority_decision", "Entscheidung zur Meldung an die Aufsicht", "select", ["Offen", NotifyAuthority, PrecautionaryNotice, NoAuthorityNotice]),
                new("authority_reason", "Begründung der Meldeentscheidung", "long"),
                new("authority_notified_at", "Aufsicht erstmals informiert mit Zeitzone", "datetime"),
                new("authority_notice_reference", "Aufsicht, Kontaktstelle und Referenz der Erstmeldung", "long"),
                new("authority_delay_reason", "Gegebenenfalls Begründung der verspäteten Meldung", "long"),
                new("authority_followup", "Meldungsinhalte, Folgemeldungen und offene Angaben", "long"),
                new("persons_decision", "Entscheidung zur Benachrichtigung Betroffener", "select", ["Offen", NotifyPersons, OrderedNotice,
                    NoHighRisk, ProtectedData, RiskReduced, PublicNotice]),
                new("persons_reason", "Gründe für Benachrichtigung, Ausnahme oder Bekanntmachung", "long"),
                new("persons_notified_at", "Betroffene benachrichtigt mit Zeitzone", "datetime"),
                new("persons_notice_reference", "Nachweisreferenz zur Benachrichtigung oder Bekanntmachung"),
                new("closure_note", "Abschließende Bewertung und verbleibende Folgen", "long")
            ],
            ["Entwurf", "Erfasst", "In Bewertung", "In Bearbeitung", Closed], ValidateIncident)
    ];

    public static ModuleRelation[] Relations { get; } =
    [
        new("Betroffenenanfrage → Verarbeitung", Request, "PrivacyProcessing"),
        new("Betroffenenanfrage → Control", Request, "Control"),
        new("Betroffenenanfrage → Risiko", Request, "Risk"),
        new("Betroffenenanfrage → Maßnahme", Request, "Measure"),
        new("Datenschutzverletzung → Verarbeitung", Incident, "PrivacyProcessing"),
        new("Datenschutzverletzung → Control", Incident, "Control"),
        new("Datenschutzverletzung → Risiko", Incident, "Risk"),
        new("Datenschutzverletzung → Maßnahme", Incident, "Measure")
    ];

    public static ModuleLink[] DemoLinks { get; } =
    [
        new("demo-privacy-request-access", "demo-privacy-vvt-service", "Betroffenenanfrage → Verarbeitung", "Die fiktive Auskunft bezieht sich auf das Serviceportal."),
        new("demo-privacy-request-erasure", "demo-privacy-vvt-service", "Betroffenenanfrage → Verarbeitung", "Die Fallakte betrifft einen fiktiven Vorgang im Kundenservice."),
        new("demo-privacy-request-correction", "demo-privacy-vvt-hr", "Betroffenenanfrage → Verarbeitung", "Die fiktive Berichtigung betrifft mehrere Personalbestände."),
        new("demo-privacy-incident-disclosure", "demo-privacy-vvt-service", "Datenschutzverletzung → Verarbeitung", "Der fiktive Vorfall betrifft einen fehlerhaft freigegebenen Fallauszug."),
        new("demo-privacy-incident-disclosure", "demo-privacy-case-measure-review", "Datenschutzverletzung → Maßnahme", "Die Maßnahme überprüft die Freigabe und dokumentiert ihren Wiederholungstest."),
        new("demo-privacy-incident-encrypted", "demo-privacy-vvt-hr", "Datenschutzverletzung → Verarbeitung", "Im Beispiel war ein verschlüsseltes Sicherungsmedium für die Verarbeitung nicht mehr verfügbar."),
        new("demo-privacy-incident-processor", "demo-privacy-vvt-processor", "Datenschutzverletzung → Verarbeitung", "Der fiktive Vorfall wurde als Auftragsverarbeiter an den Verantwortlichen übermittelt.")
    ];

    public static ModuleSeed[] DemoRows
    {
        get
        {
            var now = DateTimeOffset.UtcNow;
            var today = DateOnly.FromDateTime(DateTime.Today);
            string Day(int offset) => today.AddDays(offset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string Hour(int offset) => now.AddHours(offset).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
            return
            [
                Seed("demo-privacy-request-access", Request, "BA-01", "Auskunft zu einem Servicevorgang", "Kundenservice", "In Prüfung", new()
                {
                    ["case_reference"] = "DEMO-BA-001", ["right"] = Access, ["received_on"] = Day(-24),
                    ["intake_channel"] = "Fiktiver Kundenservicekanal", ["request_scope"] = "Verarbeitung eines synthetischen Servicevorgangs und Herkunft der gespeicherten Angaben prüfen.",
                    ["identity"] = NoExtraIdentity, ["identity_note"] = "Im fiktiven Fall ging die Anfrage im bereits zugeordneten Servicekanal ein."
                }),
                Seed("demo-privacy-request-erasure", Request, "BA-02", "Löschung eines Servicevorgangs", "Kundenservice", Closed, new()
                {
                    ["case_reference"] = "DEMO-BA-002", ["right"] = Erasure, ["received_on"] = Day(-42),
                    ["request_scope"] = "Löschung eines synthetischen abgeschlossenen Servicevorgangs.", ["identity"] = IdentityVerified,
                    ["search_and_actions"] = "Fiktiven Vorgang im Portal und im Exportbestand gefunden und gelöscht. Nachweis der Systemprüfung liegt in der Demoakte.",
                    ["recipient_followup"] = "Fallbezogene Weitergaben geprüft. Im fiktiven Vorgang gab es keine Empfänger einer Offenlegung.",
                    ["decision"] = Fulfilled, ["decision_reason"] = "Der Zweck war entfallen. Gegenläufige Aufbewahrungspflichten waren im Beispielsachverhalt nicht gegeben.",
                    ["response_on"] = Day(-26), ["response_channel"] = "Fiktiver geschützter Servicekanal", ["disposition_reference"] = "DEMO-BA-002/Antwort"
                }),
                Seed("demo-privacy-request-correction", Request, "BA-03", "Berichtigung in mehreren Personalbeständen", "Personal", "In Umsetzung", new()
                {
                    ["case_reference"] = "DEMO-BA-003", ["right"] = Rectification, ["received_on"] = Day(-42),
                    ["request_scope"] = "Berichtigung in zwei fiktiven Personalbeständen und Abgleich mit übernommenen Altdaten.", ["identity"] = NoExtraIdentity,
                    ["extension_notified_on"] = Day(-18), ["extension_reason"] = "Im Beispiel müssen mehrere abgegrenzte Altsysteme und betroffene Empfänger abgeglichen werden. Mitteilung DEMO-BA-003/Verlängerung.",
                    ["decision"] = "Offen"
                }),
                Seed("demo-privacy-incident-disclosure", Incident, "DV-01", "Fehlerhaft freigegebener Fallauszug", "Kundenservice", "In Bearbeitung", new()
                {
                    ["case_reference"] = "DEMO-DV-001", ["role"] = Controller, ["breach_assessment"] = Breach,
                    ["impact_type"] = "Vertraulichkeit", ["detected_at"] = Hour(-47), ["aware_at"] = Hour(-45),
                    ["facts"] = "In der Übung war ein Fallauszug kurzzeitig für eine unbeabsichtigte interne Gruppe verfügbar.",
                    ["affected_categories"] = "Fiktive Kontaktdaten und Servicezuordnungen. Etwa acht synthetische Datensätze.",
                    ["risk"] = "Risiko", ["risk_reason"] = "Ein Abruf ist möglich. Der Zeitraum der Freigabe war begrenzt und die Angaben betreffen wenige fiktive Fälle.",
                    ["containment"] = "Freigabe entzogen, Zugriffsprotokoll und Berechtigungsprüfung gesichert.",
                    ["authority_decision"] = NotifyAuthority, ["authority_reason"] = "Ein Risiko für Betroffene ist im Übungsszenario plausibel.",
                    ["persons_decision"] = NoHighRisk, ["persons_reason"] = "Die Erstbewertung im Beispielszenario ergibt kein hohes Risiko. Zugriffsauswertung läuft."
                }),
                Seed("demo-privacy-incident-encrypted", Incident, "DV-02", "Unterbrechung im Personalarchiv", "Personal", Closed, new()
                {
                    ["case_reference"] = "DEMO-DV-002", ["role"] = Controller, ["breach_assessment"] = Breach, ["impact_type"] = "Verfügbarkeit",
                    ["detected_at"] = Hour(-125), ["aware_at"] = Hour(-124), ["facts"] = "Nach einem fiktiven Defekt war ein Teilbestand des Personalarchivs vorübergehend nicht abrufbar.",
                    ["affected_categories"] = "Synthetische Altbestände aus der Personalverwaltung, rund 24 Datensätze.", ["risk"] = UnlikelyRisk,
                    ["risk_reason"] = "Geprüfte Ersatzkopie war zeitnah verfügbar. Die verschlüsselten Inhalte blieben geschützt.",
                    ["containment"] = "Defektes Medium gesichert und Ersatzkopie anhand eines Wiederherstellungstests geprüft.",
                    ["authority_decision"] = NoAuthorityNotice, ["authority_reason"] = "Aufgrund der Wiederherstellung und des Schutzes ist im Beispiel ein Risiko für Betroffene unwahrscheinlich.",
                    ["persons_decision"] = NoHighRisk, ["persons_reason"] = "Zeitspanne und Folgen der Störung ergeben im Übungsfall kein hohes Risiko.",
                    ["closure_note"] = "Zeitlinie und Ergebnisse der Wiederherstellung dokumentiert. Prüfakte DEMO-DV-002/Wiederherstellung."
                }),
                Seed("demo-privacy-incident-processor", Incident, "DV-03", "Verzögerter Zugriff auf ein Auftragsportal", "Kundenservice", Closed, new()
                {
                    ["case_reference"] = "DEMO-DV-003", ["role"] = Processor, ["breach_assessment"] = Breach, ["impact_type"] = "Verfügbarkeit",
                    ["detected_at"] = Hour(-81), ["aware_at"] = Hour(-80), ["facts"] = "Im Übungslauf blockierte ein Fehler zeitweise den Zugriff auf einen synthetischen Auftragsbestand.",
                    ["affected_categories"] = "Fiktive Vorgangs- und Kontaktzuordnungen aus einer beauftragten Verarbeitung.",
                    ["containment"] = "Version zurückgesetzt und Verfügbarkeit im synthetischen Bestand erneut geprüft.",
                    ["controller_notified_at"] = Hour(-79), ["controller_notice_reference"] = "DEMO-DV-003/Mitteilung an verantwortliche Stelle",
                    ["closure_note"] = "Fiktive Meldung und Wiederanlaufbestätigung abgelegt. Weitere Bewertung beim Verantwortlichen dokumentiert."
                }),
                Seed("demo-privacy-case-measure-review", "Measure", "M-DV-01", "Freigabe für Fallauszüge prüfen", "Kundenservice", "In Bearbeitung", [],
                    "Den Freigabepfad in einer synthetischen Stichprobe prüfen. Überbreite Berechtigungen erkennen und einen erneuten Test dokumentieren.")
            ];
        }
    }

    private static ModuleSeed Seed(string id, string kind, string code, string title, string scope, string status,
        Dictionary<string, string> fields, string body = "Fiktiver Fall mit synthetischen Angaben.") => new(
        new Entry { Id = id, Kind = kind, Code = code, Title = title, Scope = scope, Status = status, Body = body,
            Owner = "Datenschutzkoordination", SourceId = "GDPR" }, Topic, fields);

    public static PrivacyCaseDeadline? Deadline(ModuleRow row) =>
        row.Entry.Status == Closed ? null : Deadline(row.Entry.Kind, row.Fields);

    public static PrivacyCaseDeadline? Deadline(string kind, IReadOnlyDictionary<string, string> fields)
    {
        if (kind == Request && ParseDate(fields, "received_on") is { } received &&
            ParseDate(fields, "response_on") is null &&
            !(Value(fields, "decision") == Withdrawn && ParseDate(fields, "withdrawn_on") is not null) &&
            AddMonths(received, 1) is { } initial)
        {
            var extended = ParseDate(fields, "extension_notified_on") is { } notified && notified >= received && notified <= initial &&
                Value(fields, "extension_reason").Length > 0 ? AddMonths(received, 3) : null;
            return extended is { } later
                ? new PrivacyCaseDeadline("Voraussichtliche Antwortfrist nach Verlängerung", later, null, initial)
                : new PrivacyCaseDeadline("Voraussichtliche Antwortfrist", initial, null);
        }

        if (kind == Incident && Value(fields, "role") == Controller && Value(fields, "breach_assessment") != NoBreach &&
            ParseTimestamp(fields, "authority_notified_at") is null &&
            !(Value(fields, "authority_decision") == NoAuthorityNotice && Value(fields, "risk") == UnlikelyRisk &&
                Value(fields, "authority_reason").Length > 0) &&
            AuthorityDue(fields) is { } due)
            return new PrivacyCaseDeadline("72-Stunden-Marke für Aufsichtsmeldung", null, due);

        return null;
    }

    public static bool TryTimestamp(string value, out DateTimeOffset timestamp)
    {
        var normalized = value.EndsWith('Z') ? value[..^1] + "+00:00" : value;
        return DateTimeOffset.TryParseExact(normalized, TimestampFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out timestamp);
    }

    private static void ValidateRequest(Entry entry, IReadOnlyDictionary<string, string> fields)
    {
        var received = ParseDate(fields, "received_on");
        var extension = ParseDate(fields, "extension_notified_on");
        var response = ParseDate(fields, "response_on");
        var withdrawal = ParseDate(fields, "withdrawn_on");
        CheckDateOrder(received, extension, "Die Mitteilung der Fristverlängerung darf nicht vor dem Eingang der Anfrage liegen.");
        CheckDateOrder(received, response, "Die Antwort darf nicht vor dem Eingang der Anfrage liegen.");
        CheckDateOrder(received, withdrawal, "Die Rücknahme darf nicht vor dem Eingang der Anfrage liegen.");
        if (extension is not null)
            Require(Request, fields, "received_on", "extension_reason");
        if (entry.Status != Closed)
            return;

        RequireOwner(entry);
        Require(Request, fields, "case_reference", "right", "received_on", "request_scope", "decision_reason", "disposition_reference");
        var decision = Value(fields, "decision");
        if (decision == Withdrawn)
        {
            Require(Request, fields, "withdrawn_on");
            return;
        }
        if (decision is not (Fulfilled or Partial or Refused))
            throw new ArgumentException("Für den Abschluss eine Bearbeitungsentscheidung auswählen.");
        Require(Request, fields, "response_on", "response_channel");
        if (decision is Fulfilled or Partial)
        {
            if (Value(fields, "identity") is not (NoExtraIdentity or IdentityVerified))
                throw new ArgumentException("Vor Abschluss die angemessene Identitätsprüfung oder den Verzicht auf zusätzliche Angaben dokumentieren.");
            Require(Request, fields, "search_and_actions");
            if (Value(fields, "right") is Rectification or Erasure or Restriction)
                Require(Request, fields, "recipient_followup");
        }
        if ((decision is Partial or Refused) && Value(fields, "remedies_notice") != "Erteilt")
            throw new ArgumentException("Für eine vollständige oder teilweise Ablehnung den erteilten Hinweis auf Beschwerde und gerichtlichen Rechtsbehelf dokumentieren.");
    }

    private static void ValidateIncident(Entry entry, IReadOnlyDictionary<string, string> fields)
    {
        foreach (var key in new[] { "detected_at", "aware_at", "controller_notified_at", "authority_notified_at", "persons_notified_at" })
        {
            if (Value(fields, key) is { Length: > 0 } value && !TryTimestamp(value, out _))
                throw new ArgumentException($"{Label(Incident, key)} benötigt Datum, Uhrzeit und Zeitzone, etwa 2026-03-26T14:30+01:00 oder 2026-03-26T13:30Z.");
        }
        var detected = ParseTimestamp(fields, "detected_at");
        var awareness = ParseTimestamp(fields, "aware_at");
        var authorityNotice = ParseTimestamp(fields, "authority_notified_at");
        var personsNotice = ParseTimestamp(fields, "persons_notified_at");
        var controllerNotice = ParseTimestamp(fields, "controller_notified_at");
        if (awareness < detected)
            throw new ArgumentException("Der Kenntniszeitpunkt darf nicht vor der Feststellung des Verdachts liegen.");
        if (authorityNotice < awareness || personsNotice < awareness || controllerNotice < awareness)
            throw new ArgumentException("Eine Meldung oder Benachrichtigung darf nicht vor dem erfassten Kenntniszeitpunkt liegen.");
        if (entry.Status != Closed)
            return;

        RequireOwner(entry);
        Require(Incident, fields, "case_reference", "role", "detected_at", "facts", "closure_note");
        var assessment = Value(fields, "breach_assessment");
        if (assessment == NoBreach)
            return;
        if (assessment != Breach)
            throw new ArgumentException("Für den Abschluss das Prüfergebnis zur Datenschutzverletzung auswählen.");
        Require(Incident, fields, "aware_at", "affected_categories", "containment");
        if (Value(fields, "impact_type") is "" or "Offen")
            throw new ArgumentException("Für den Abschluss die Art der Beeinträchtigung festhalten.");

        if (Value(fields, "role") == Processor)
        {
            Require(Incident, fields, "controller_notified_at", "controller_notice_reference");
            return;
        }

        Require(Incident, fields, "risk_reason", "authority_reason", "persons_reason");
        var risk = Value(fields, "risk");
        if (risk is not (UnlikelyRisk or "Risiko" or HighRisk))
            throw new ArgumentException("Vor Abschluss das Risiko für die betroffenen Personen bewerten.");
        switch (Value(fields, "authority_decision"))
        {
            case NotifyAuthority:
                Require(Incident, fields, "authority_notified_at", "authority_notice_reference", "authority_followup");
                if (authorityNotice > AuthorityDue(fields))
                    Require(Incident, fields, "authority_delay_reason");
                break;
            case PrecautionaryNotice when risk == UnlikelyRisk:
                Require(Incident, fields, "authority_notified_at", "authority_notice_reference", "authority_followup");
                break;
            case NoAuthorityNotice when risk == UnlikelyRisk:
                if (authorityNotice is not null)
                    throw new ArgumentException("Bitte die dokumentierte Aufsichtsmeldung mit der Meldeentscheidung abgleichen.");
                break;
            default:
                throw new ArgumentException("Eine Entscheidung zur Aufsichtsmeldung dokumentieren. Eine Ausnahme setzt voraus, dass ein Risiko unwahrscheinlich ist.");
        }

        switch (Value(fields, "persons_decision"))
        {
            case NotifyPersons or OrderedNotice or PublicNotice:
                Require(Incident, fields, "persons_notified_at", "persons_notice_reference");
                break;
            case ProtectedData or RiskReduced:
            case NoHighRisk when risk != HighRisk:
                if (personsNotice is not null)
                    throw new ArgumentException("Bitte die dokumentierte Benachrichtigung mit der Entscheidung abgleichen.");
                break;
            default:
                throw new ArgumentException("Vor Abschluss die Benachrichtigung oder eine begründete Ausnahme dokumentieren.");
        }
    }

    private static void RequireOwner(Entry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.Owner))
            throw new ArgumentException("Vor Abschluss die verantwortliche Rolle eintragen.");
    }

    private static void Require(string kind, IReadOnlyDictionary<string, string> fields, params string[] keys)
    {
        var missing = keys.Where(key => string.IsNullOrWhiteSpace(Value(fields, key))).Select(key => Label(kind, key)).ToArray();
        if (missing.Length > 0)
            throw new ArgumentException("Bitte ergänzen: " + string.Join(", ", missing) + ".");
    }

    private static void CheckDateOrder(DateOnly? earlier, DateOnly? later, string message)
    {
        if (earlier is { } start && later < start)
            throw new ArgumentException(message);
    }

    private static DateOnly? AddMonths(DateOnly source, int months) =>
        source.Year * 12 + source.Month + months <= DateOnly.MaxValue.Year * 12 + DateOnly.MaxValue.Month
            ? source.AddMonths(months) : null;

    private static DateTimeOffset? AuthorityDue(IReadOnlyDictionary<string, string> fields) =>
        ParseTimestamp(fields, "aware_at")?.ToUniversalTime() is { } known && known <= DateTimeOffset.MaxValue.AddHours(-72)
            ? known.AddHours(72) : null;

    private static string Label(string kind, string key) => Specs.Single(spec => spec.Kind == kind).Fields.Single(field => field.Key == key).Label;
    private static string Value(IReadOnlyDictionary<string, string> fields, string key) => fields.GetValueOrDefault(key, "");
    private static DateOnly? ParseDate(IReadOnlyDictionary<string, string> fields, string key) =>
        DateOnly.TryParseExact(Value(fields, key), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
    private static DateTimeOffset? ParseTimestamp(IReadOnlyDictionary<string, string> fields, string key) =>
        TryTimestamp(Value(fields, key), out var timestamp) ? timestamp : null;
}
