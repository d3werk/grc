using System.Globalization;
using static D3.Grc.Core.Database;

namespace D3.Grc.Core;

public sealed partial class Workspace
{
    private static readonly string[] PrivacyRegisterBaseHeaders =
    [
        "VVT-ID", "Code", "Verarbeitungstätigkeit", "Geltungsbereich", "Status",
        "Interne Verantwortung", "Nächste Prüfung", "Version", "Quelle", "Fundstelle", "Beschreibung"
    ];

    private static readonly string[] PrivacyRegisterControllerFields =
    [
        "legal_role", "organisation_contact", "joint_controller_contacts", "representative_contact", "dpo_contact",
        "purposes", "legal_basis", "data_subjects", "personal_data_categories", "recipients", "transfer_status",
        "transfers", "retention", "technical_measures", "last_review_on", "review_result"
    ];

    private static readonly string[] PrivacyRegisterProcessorFields =
    [
        "legal_role", "organisation_contact", "controller_contacts", "representative_contact", "dpo_contact",
        "processing_categories", "transfer_status", "transfers", "technical_measures", "last_review_on", "review_result"
    ];

    public Task<List<ExportSheet>> PrivacyRegisterSnapshotAsync() => Read<List<ExportSheet>>(connection =>
    {
        var processing = Query(connection, null, """
            SELECT r.*, coalesce(m.Data, '{}')
            FROM Records r
            LEFT JOIN DesktopModuleFields m ON m.RecordId=r.Id
            WHERE r.Kind=$p0
            ORDER BY r.Scope,r.Code,r.Title,r.Id
            """, reader => new ModuleRow(ReadEntry(reader), DecodeModuleFields(reader.GetString(14))), PrivacyProcessing.Processing);

        var spec = DesktopModules.Specs[PrivacyProcessing.Processing];
        var labels = spec.Fields.ToDictionary(field => field.Key, field => field.Label);
        var controllers = processing.Where(row => PrivacyRole(row) is PrivacyProcessing.ControllerRole or PrivacyProcessing.JointControllerRole);
        var processors = processing.Where(row => PrivacyRole(row) == PrivacyProcessing.ProcessorRole);
        var unresolved = processing.Where(row => PrivacyRole(row) is not
            (PrivacyProcessing.ControllerRole or PrivacyProcessing.JointControllerRole or PrivacyProcessing.ProcessorRole));

        var links = Query(connection, null, """
            SELECT vvt.Id,vvt.Code,vvt.Title,vvt.Scope,l.Type,
                   related.Id,related.Code,related.Title,related.Scope,related.Status,
                   coalesce(a.Approval,'Entwurf')
            FROM Links l
            JOIN Records origin ON origin.Id=l.SourceRecordId
            JOIN Records target ON target.Id=l.TargetRecordId
            JOIN Records vvt ON vvt.Id=CASE WHEN origin.Kind=$p0 THEN origin.Id ELSE target.Id END
            JOIN Records related ON related.Id=CASE WHEN origin.Kind=$p0 THEN target.Id ELSE origin.Id END
            LEFT JOIN MappingAssessments a ON a.LinkId=l.Id
            WHERE vvt.Kind=$p0
              AND related.Kind IN ('Control','BusinessProcess','Supplier','Risk',$p1,$p2,$p3,$p4)
            ORDER BY vvt.Scope,vvt.Code,vvt.Title,vvt.Id,l.Type,related.Code,related.Title,related.Id
            """, reader => Enumerable.Range(0, 11).Select(reader.GetString).ToArray(),
            PrivacyProcessing.Processing, PrivacyProcessing.Assessment, PrivacyProviders.Processor,
            PrivacyProviders.Transfer, PrivacyProviders.Retention);

        return
        [
            new("VVT Exportkontext", ["Feld", "Wert"],
            [
                ["Projekt", Name],
                ["Geltungsbereich", "Alle Projektbereiche"],
                ["Stichtag UTC", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture)],
                ["Rechtsbezug", "Art. 30 Abs. 1 und 2 DSGVO"],
                ["Registerstand", "Die Statusspalte kennzeichnet aktive, zu prüfende und historische Einträge."],
                ["Rollenklärung", "Verarbeitungen mit offener Zuordnung der datenschutzrechtlichen Rolle stehen im Blatt VVT Rollenklärung."],
                ["Fachbezüge", "Die VVT-ID verbindet die Verarbeitungen mit ihren direkt zugeordneten Objekten und deren aktuellem Status."]
            ]),
            RegisterSheet("VVT Verantwortliche", controllers, PrivacyRegisterControllerFields, labels),
            RegisterSheet("VVT Auftragsverarbeitung", processors, PrivacyRegisterProcessorFields, labels),
            RegisterSheet("VVT Rollenklärung", unresolved, spec.Fields.Select(field => field.Key).ToArray(), labels),
            new("VVT Fachbezüge", ["VVT-ID", "VVT-Code", "Verarbeitungstätigkeit", "Geltungsbereich",
                "Bezugstyp", "Bezugsobjekt-ID", "Bezugsobjekt-Code", "Bezugsobjekt", "Bereich des Bezugsobjekts",
                "Status des Bezugsobjekts", "Freigabestand"], links)
        ];
    });

    private static string PrivacyRole(ModuleRow row) => row.Fields.GetValueOrDefault("legal_role", "");

    private static ExportSheet RegisterSheet(string name, IEnumerable<ModuleRow> rows, string[] fields,
        IReadOnlyDictionary<string, string> labels) =>
        new(name, [.. PrivacyRegisterBaseHeaders, .. fields.Select(field => labels[field])], rows.Select(row =>
        {
            var entry = row.Entry;
            return (string[])
            [
                entry.Id, entry.Code, entry.Title, entry.Scope, entry.Status, entry.Owner, entry.DueDate,
                entry.Version.ToString(CultureInfo.InvariantCulture), entry.SourceId, entry.Locator, RichTextContent.Plain(entry.Body),
                .. fields.Select(field => row.Fields.GetValueOrDefault(field, ""))
            ];
        }).ToList());
}
