using D3.Grc.Core;
using Xunit;

namespace D3.Grc.Tests;

public sealed class MappingEditorTests
{
    [Fact]
    public async Task Editing_keeps_the_link_source_scope_and_confirmation_and_rejects_duplicate_links()
    {
        var directory = Directory.CreateTempSubdirectory("d3-mapping-edit-").FullName;
        try
        {
            const string password = "Synthetic mapping editor test password";
            var identity = new LocalIdentity(Path.Combine(directory, "identity"));
            await identity.RegisterAsync("tester", password);
            Assert.True(await identity.LoginAsync("tester", password));
            using var workspace = new Workspace(identity);
            await workspace.CreateAsync(Path.Combine(directory, "mapping.d3grc"), "Mapping test", password);
            var requirement = new Entry { Kind = "Requirement", Title = "Auftragsdaten verfügbar halten", Scope = "Kundenservice" };
            var risk = new Entry { Kind = "Risk", Title = "Ausfall des Auftragsportals", Scope = "Kundenservice" };
            var control = new Entry { Kind = "Control", Title = "Wiederherstellung testen", Scope = "IT-Betrieb" };
            await workspace.SaveEntryAsync(requirement, "BCM", "Fachlichen Kontext aufnehmen.");
            await workspace.SaveEntryAsync(risk, "BCM", "Ausfallrisiko aufnehmen.");
            await workspace.SaveEntryAsync(control, "ISMS", "Verantwortung für Wiederherstellung aufnehmen.");
            await workspace.AddTopicAsync(control.Id, "BCM", "Wiederherstellung unterstützt die Business Continuity.");

            var topics = await workspace.MappingEntryTopicsAsync();
            Assert.Contains("BCM", topics[requirement.Id]);
            Assert.True(topics[control.Id].SetEquals(["ISMS", "BCM"]));
            var sources = await workspace.MappingEntrySourcesAsync();
            Assert.Equal(requirement.SourceId, sources[requirement.Id][0].Id);

            await workspace.LinkAsync(requirement.Id, control.Id, "Anforderung → Control", requirement.SourceId,
                "Teilweise", requirement.Scope, "Der Wiederherstellungstest deckt die Kernanwendung ab.");
            var duplicate = await Assert.ThrowsAsync<ArgumentException>(() => workspace.LinkAsync(requirement.Id,
                control.Id, "Anforderung → Control", requirement.SourceId, "Teilweise", requirement.Scope,
                "Ein weiterer Prüfer verweist auf dasselbe Control."));
            Assert.Contains("bereits vorhanden", duplicate.Message);
            var link = Assert.Single(await workspace.MappingsAsync(), mapping => mapping.From == requirement.Id);
            await workspace.UpdateMappingAssessmentAsync(link.Id, "Der neue Prüfumfang umfasst alle Auftragsdaten.", "Vollständig");
            Assert.Equal(link with { Coverage = "Vollständig", Reason = "Der neue Prüfumfang umfasst alle Auftragsdaten." },
                Assert.Single(await workspace.MappingsAsync(), mapping => mapping.From == requirement.Id));

            await workspace.LinkAsync(risk.Id, control.Id, "Risiko → Control", risk.SourceId,
                "Unterstützend", risk.Scope, "Der Wiederherstellungstest begrenzt die Ausfallzeit.");
            var riskLink = Assert.Single(await workspace.MappingsAsync(), mapping => mapping.From == risk.Id);
            await Assert.ThrowsAsync<ArgumentException>(() => workspace.UpdateMappingAssessmentAsync(riskLink.Id,
                "Der Test deckt die Auftragsanwendung ab.", "Vollständig"));
            await workspace.UpdateMappingAssessmentAsync(riskLink.Id, "Der vierteljährliche Test begrenzt die Ausfallzeit.");
            Assert.Equal(riskLink with { Reason = "Der vierteljährliche Test begrenzt die Ausfallzeit." },
                Assert.Single(await workspace.MappingsAsync(), mapping => mapping.From == risk.Id));

            var manualNis2 = new Entry
            {
                Kind = "Requirement", Title = "Vorfallsmeldung vorbereiten", Scope = requirement.Scope,
                SourceId = Nis2Catalog.Source, Locator = Nis2Catalog.Get("23").Reference
            };
            await workspace.SaveEntryAsync(manualNis2, Nis2Catalog.Topic, "Vorfallsmeldung des Bereichs aufnehmen.");
            await workspace.LinkAsync(manualNis2.Id, control.Id, "Anforderung → Control", manualNis2.SourceId,
                "Unterstützend", manualNis2.Scope, "Der IT-Betrieb stellt Ausfallbefunde bereichsübergreifend zur Verfügung.");
            var manualLink = Assert.Single(await workspace.MappingsAsync(), mapping => mapping.From == manualNis2.Id);
            await workspace.UpdateMappingAssessmentAsync(manualLink.Id, "Die Wiederherstellungstests liefern einen Teil der benötigten Befunde.", "Teilweise");

            var package = await workspace.Nis2ApplyRequirementAsync("21a", requirement.Scope);
            var packageId = Assert.IsType<string>(package.State.RequirementId);
            Assert.Equal(new[] { packageId }, await workspace.MappingNis2PackageRequirementsAsync());
            var scopeError = await Assert.ThrowsAsync<ArgumentException>(() => workspace.LinkAsync(packageId, control.Id,
                "Anforderung → Control", Nis2Catalog.Source, "Teilweise", requirement.Scope,
                "Der bereichsfremde Test soll das NIS2-Paket abdecken."));
            Assert.Contains("gemeinsamen Geltungsbereich", scopeError.Message);
            Assert.DoesNotContain(await workspace.MappingsAsync(), mapping => mapping.From == packageId);

            var localControl = new Entry { Kind = "Control", Title = "Risikoanalyse im Kundenservice", Scope = requirement.Scope };
            await workspace.SaveEntryAsync(localControl, "ISMS", "Prüfplan für den Kundenservice aufnehmen.");
            await workspace.LinkAsync(packageId, localControl.Id, "Anforderung → Control", Nis2Catalog.Source,
                "Teilweise", requirement.Scope, "Der Prüfplan deckt die Risikoanalyse in diesem Geltungsbereich ab.");
            var packageLink = Assert.Single(await workspace.MappingsAsync(), mapping => mapping.From == packageId);
            Assert.Equal("Bestätigt", packageLink.Approval);
            Assert.Equal(localControl.Id, packageLink.To);

            await workspace.Nis2ApplyRequirementAsync("23", manualNis2.Scope, reuseRequirementId: manualNis2.Id);
            await Assert.ThrowsAsync<ArgumentException>(() => workspace.UpdateMappingAssessmentAsync(manualLink.Id,
                "Die Abdeckung ist für diesen Geltungsbereich neu zu prüfen.", "Vollständig"));
            const string retainedReason = "Historischer Bereichsbezug. Die fachliche Erweiterung bleibt dokumentiert.";
            await workspace.UpdateMappingAssessmentAsync(manualLink.Id, retainedReason);
            Assert.Equal(manualLink with { Coverage = "Teilweise", Reason = retainedReason },
                Assert.Single(await workspace.MappingsAsync(), mapping => mapping.From == manualNis2.Id));
            Assert.True(await workspace.VerifyAsync());
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}
