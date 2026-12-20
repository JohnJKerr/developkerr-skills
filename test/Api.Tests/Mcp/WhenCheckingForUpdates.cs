using Api.Mcp;
using Shouldly;

namespace Api.Tests.Mcp;

public class WhenCheckingForUpdates
{
    [Fact]
    public void Skills_not_on_record_are_missing()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd")
            .WithSkill("writing", "explain", "Explain a concept.");
        var catalogue = SkillCatalogue.Load(folder.Path);
        var tool = new CheckForUpdates(catalogue);
        var recordedSkill = new RecordedSkill("tdd", CurrentFiles(catalogue, "tdd"));

        // Act
        var updates = tool.Execute([recordedSkill]);

        // Assert
        updates.Missing.ShouldBe([new MissingSkill("explain", "Explain a concept.")]);
    }

    private static Dictionary<string, string> CurrentFiles(SkillCatalogue catalogue, string name)
    {
        var skill = catalogue.Skills.Single(skill => skill.Name == name);

        return skill.Files.ToDictionary(file => file.Path, file => file.Fingerprint);
    }
}
