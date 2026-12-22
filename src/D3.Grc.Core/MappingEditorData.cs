using System.Text.Json;
using Microsoft.Data.Sqlite;
using static D3.Grc.Core.Database;

namespace D3.Grc.Core;

public sealed partial class Workspace
{
    private static bool HasNis2MappingScope(Entry requirement, Entry control, string scope) =>
        !string.IsNullOrWhiteSpace(scope) && scope == requirement.Scope && scope == control.Scope;

    private static bool IsNis2PackageRequirement(SqliteConnection connection, SqliteTransaction transaction, string id) =>
        Scalar(connection, transaction, "SELECT RecordId FROM Nis2Materializations WHERE ItemKey=$p0 AND RecordId=$p1 LIMIT 1",
            RequirementItem, id) != "";

    public Task<HashSet<string>> MappingNis2PackageRequirementsAsync() => Read(connection =>
        Query(connection, null, "SELECT DISTINCT RecordId FROM Nis2Materializations WHERE ItemKey=$p0",
            reader => reader.GetString(0), RequirementItem).ToHashSet(StringComparer.Ordinal));

    public Task<Dictionary<string, HashSet<string>>> MappingEntryTopicsAsync() => Read(connection =>
        Query(connection, null, "SELECT RecordId, TopicId FROM RecordTopics",
                row => (RecordId: row.GetString(0), TopicId: row.GetString(1)))
            .GroupBy(row => row.RecordId)
            .ToDictionary(group => group.Key, group => group.Select(row => row.TopicId).ToHashSet()));

    public Task<Dictionary<string, List<Choice>>> MappingEntrySourcesAsync() => Read(connection =>
        Query(connection, null, """
                SELECT refs.RecordId, s.Id, s.Title, CASE WHEN s.Id=r.SourceId THEN 0 ELSE 1 END AS Position
                FROM (SELECT RecordId, SourceId FROM RecordSources UNION SELECT Id, SourceId FROM Records) refs
                JOIN Sources s ON s.Id=refs.SourceId JOIN Records r ON r.Id=refs.RecordId
                ORDER BY Position, s.Title
                """, row => (RecordId: row.GetString(0), Source: new Choice(row.GetString(1), row.GetString(2))))
            .GroupBy(row => row.RecordId)
            .ToDictionary(group => group.Key, group => group.Select(row => row.Source).ToList()));

    public Task UpdateMappingAssessmentAsync(string id, string reason, string? coverage = null)
    {
        Reason(reason);
        return Change("MappingAssessmentUpdated", id, JsonSerializer.Serialize(new { reason, coverage }), (connection, transaction) =>
        {
            var link = Query(connection, transaction, """
                SELECT l.SourceRecordId,l.TargetRecordId,l.Type,l.SourceId,
                       COALESCE(a.Coverage,'Teilweise'),COALESCE(a.Scope,''),COALESCE(a.Approval,'Entwurf')
                FROM Links l LEFT JOIN MappingAssessments a ON a.LinkId=l.Id WHERE l.Id=$p0
                """, row => (From: row.GetString(0), To: row.GetString(1), Type: row.GetString(2),
                    Source: row.GetString(3), Coverage: row.GetString(4), Scope: row.GetString(5),
                    Approval: row.GetString(6)), id).SingleOrDefault();
            if (link.From is null)
                throw new ArgumentException("Diese Zuordnung ist nicht mehr vorhanden.");
            var from = Get(connection, transaction, link.From);
            var to = Get(connection, transaction, link.To);
            if (IsWorkflowLocked(from) || IsWorkflowLocked(to))
                throw new ArgumentException("Abgeschlossene Zuordnung gesperrt.");
            if (coverage is not null &&
                (link.Type != Nis2Mapping.LinkType || coverage is not ("Teilweise" or "Vollständig" or "Unterstützend")))
                throw new ArgumentException("Diese Beziehungsart unterstützt keine Bewertung der Abdeckung.");
            if (coverage is not null && coverage != link.Coverage && link.Source == Nis2Mapping.Directive &&
                link.Approval == "Bestätigt" && !HasNis2MappingScope(from, to, link.Scope) &&
                IsNis2PackageRequirement(connection, transaction, from.Id))
                throw new ArgumentException("Für eine neue NIS2-Bewertung müssen Anforderung und Control zum dokumentierten Geltungsbereich gehören.");

            Exec(connection, transaction, "UPDATE Links SET Reason=$p0 WHERE Id=$p1", reason.Trim(), id);
            if (coverage is not null && coverage != link.Coverage)
                Exec(connection, transaction, """
                    INSERT INTO MappingAssessments(LinkId,Coverage,Scope,Approval) VALUES($p0,$p1,$p2,$p3)
                    ON CONFLICT(LinkId) DO UPDATE SET Coverage=excluded.Coverage
                    """, id, coverage, link.Scope, link.Approval);
            return true;
        });
    }
}
