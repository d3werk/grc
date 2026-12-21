using D3.Grc.Core;
using Xunit;

namespace D3.Grc.Tests;

public sealed class PrivacyRegisterExportTests
{
    [Fact]
    public async Task Vvt_export_separates_roles_and_follows_structural_links_across_project_scopes()
    {
        const string password = "Synthetic privacy register export password";
        var directory = Directory.CreateTempSubdirectory("d3-privacy-export-");
        try
        {
            var identity = new LocalIdentity(Path.Combine(directory.FullName, "identity"));
            await identity.RegisterAsync("privacy-export-tester", password);
            Assert.True(await identity.LoginAsync("privacy-export-tester", password));
            using var workspace = new Workspace(identity);
            await workspace.CreateAsync(Path.Combine(directory.FullName, "privacy.d3grc"), "Datenschutzprojekt", password);

            var seeds = PrivacyProcessing.DemoRows;
            var controller = seeds.Single(item => item.Entry.Id == "demo-privacy-vvt-service");
            var processor = seeds.Single(item => item.Entry.Id == "demo-privacy-vvt-processor");
            processor.Entry.Scope = "Auftragsservice";
            var assessment = seeds.Single(item => item.Entry.Id == "demo-privacy-dsfa-service");
            foreach (var seed in new[] { controller, processor, assessment })
                await workspace.SaveEntryAsync(seed.Entry, seed.Topic, "Synthetischer Prüffall", moduleFields: seed.Fields);

            var joint = new Entry { Kind = PrivacyProcessing.Processing, SourceId = "GDPR", Title = "Gemeinsame Stelle" };
            await workspace.SaveEntryAsync(joint, "PRIVACY", "Synthetischer Prüffall",
                moduleFields: new Dictionary<string, string> { ["legal_role"] = PrivacyProcessing.JointControllerRole });
            var draft = new Entry { Kind = PrivacyProcessing.Processing, SourceId = "GDPR", Title = "Rolle klären" };
            await workspace.SaveEntryAsync(draft, "PRIVACY", "Synthetischer Prüffall");

            var control = new Entry { Kind = "Control", Title = "Zugriffsregel", Scope = "Technik" };
            await workspace.SaveEntryAsync(control, "ISMS", "Synthetischer Prüffall");
            await workspace.LinkAsync(controller.Entry.Id, control.Id, "Verarbeitung → Control", "GDPR", "Unterstützend",
                controller.Entry.Scope, "Synthetischer fachlicher Bezug");
            await workspace.LinkAsync(assessment.Entry.Id, controller.Entry.Id, PrivacyProcessing.AssessmentProcessingRelation,
                "GDPR", "Unterstützend", controller.Entry.Scope, "Synthetischer fachlicher Bezug");

            var request = new Entry { Kind = PrivacyCases.Request, SourceId = "GDPR", Title = "Synthetische Fallakte" };
            await workspace.SaveEntryAsync(request, "PRIVACY", "Synthetischer Prüffall");
            await workspace.LinkAsync(request.Id, controller.Entry.Id, "Betroffenenanfrage → Verarbeitung", "GDPR",
                "Unterstützend", controller.Entry.Scope, "Synthetischer Fallbezug");

            var snapshot = await workspace.PrivacyRegisterSnapshotAsync();
            var controllers = Assert.Single(snapshot, sheet => sheet.Name == "VVT Verantwortliche");
            Assert.Equal(2, controllers.Rows.Count);
            Assert.Contains(controllers.Rows, row => row[0] == joint.Id);
            var controllerRow = Assert.Single(controllers.Rows, row => row[0] == controller.Entry.Id);
            Assert.Contains(controller.Fields!["purposes"], controllerRow);
            Assert.DoesNotContain("Verarbeitungskategorien je auftraggebender Stelle", controllers.Headers);

            var processors = Assert.Single(snapshot, sheet => sheet.Name == "VVT Auftragsverarbeitung");
            var processorRow = Assert.Single(processors.Rows);
            Assert.Equal(processor.Entry.Id, processorRow[0]);
            Assert.Equal("Auftragsservice", processorRow[3]);
            Assert.Contains(processor.Fields!["processing_categories"], processorRow);
            Assert.DoesNotContain("Zwecke der Verarbeitung", processors.Headers);
            Assert.Equal(draft.Id, Assert.Single(Assert.Single(snapshot, sheet => sheet.Name == "VVT Rollenklärung").Rows)[0]);

            var links = Assert.Single(snapshot, sheet => sheet.Name == "VVT Fachbezüge").Rows;
            Assert.Equal(2, links.Count);
            Assert.Contains(links, row => row[0] == controller.Entry.Id && row[5] == control.Id && row[8] == "Technik");
            Assert.Contains(links, row => row[0] == controller.Entry.Id && row[5] == assessment.Entry.Id);
            Assert.NotEmpty(ExcelExport.Build(snapshot));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
