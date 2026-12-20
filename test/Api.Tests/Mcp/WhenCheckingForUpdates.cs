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

    [Fact]
    public void Files_with_a_different_fingerprint_are_changes_to_their_skill()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd")
            .WithSkill("engineering", "ui-design")
            .WithFile("engineering/ui-design/kill-list.md", "hello");
        var catalogue = SkillCatalogue.Load(folder.Path);
        var tool = new CheckForUpdates(catalogue);
        var outdatedFiles = CurrentFiles(catalogue, "ui-design");
        outdatedFiles["kill-list.md"] = "outdated";
        var currentSkill = new RecordedSkill("tdd", CurrentFiles(catalogue, "tdd"));
        var outdatedSkill = new RecordedSkill("ui-design", outdatedFiles);

        // Act
        var updates = tool.Execute([currentSkill, outdatedSkill]);

        // Assert
        Describe(updates.Changed).ShouldBe(["ui-design: kill-list.md"]);
    }

    [Fact]
    public void Files_no_longer_in_a_skill_are_changes_to_it()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd");
        var catalogue = SkillCatalogue.Load(folder.Path);
        var tool = new CheckForUpdates(catalogue);
        var recordedFiles = CurrentFiles(catalogue, "tdd");
        recordedFiles["examples.md"] = "removed";
        var recordedSkill = new RecordedSkill("tdd", recordedFiles);

        // Act
        var updates = tool.Execute([recordedSkill]);

        // Assert
        Describe(updates.Changed).ShouldBe(["tdd: examples.md"]);
    }

    [Fact]
    public void Recorded_skills_that_are_not_in_the_catalogue_are_unrecognised()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd");
        var catalogue = SkillCatalogue.Load(folder.Path);
        var tool = new CheckForUpdates(catalogue);
        var currentSkill = new RecordedSkill("tdd", CurrentFiles(catalogue, "tdd"));
        var otherSkill = new RecordedSkill("my-old-skill", new Dictionary<string, string>());

        // Act
        var updates = tool.Execute([currentSkill, otherSkill]);

        // Assert
        updates.Unrecognised.ShouldBe(["my-old-skill"]);
    }

    [Fact]
    public void Uppercase_fingerprints_match()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd");
        var catalogue = SkillCatalogue.Load(folder.Path);
        var tool = new CheckForUpdates(catalogue);
        var uppercaseFiles = CurrentFiles(catalogue, "tdd")
            .ToDictionary(file => file.Key, file => file.Value.ToUpperInvariant());
        var recordedSkill = new RecordedSkill("tdd", uppercaseFiles);

        // Act
        var updates = tool.Execute([recordedSkill]);

        // Assert
        updates.Changed.ShouldBeEmpty();
    }

    [Fact]
    public void Copies_with_windows_line_endings_match()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "ui-design")
            .WithFile("engineering/ui-design/kill-list.md", "one\ntwo\n");
        var catalogue = SkillCatalogue.Load(folder.Path);
        var tool = new CheckForUpdates(catalogue);
        var windowsFiles = CurrentFiles(catalogue, "ui-design");
        windowsFiles["kill-list.md"] = "6f4792b265fe72790b344fd3ef5294701d9d087bed9fce815c0f4bbad6d2ed87";
        var recordedSkill = new RecordedSkill("ui-design", windowsFiles);

        // Act
        var updates = tool.Execute([recordedSkill]);

        // Assert
        updates.Changed.ShouldBeEmpty();
    }

    [Fact]
    public void Skills_recorded_without_fingerprints_are_changed()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd");
        var catalogue = SkillCatalogue.Load(folder.Path);
        var tool = new CheckForUpdates(catalogue);
        var recordedSkill = new RecordedSkill("tdd");

        // Act
        var updates = tool.Execute([recordedSkill]);

        // Assert
        Describe(updates.Changed).ShouldBe(["tdd: SKILL.md"]);
    }

    private static IEnumerable<string> Describe(IEnumerable<ChangedSkill> changedSkills)
    {
        return changedSkills.Select(skill => $"{skill.Name}: {string.Join(", ", skill.Files)}");
    }

    private static Dictionary<string, string> CurrentFiles(SkillCatalogue catalogue, string name)
    {
        var skill = catalogue.Skills.Single(skill => skill.Name == name);

        return skill.Files.ToDictionary(file => file.Path, file => file.Fingerprint);
    }
}
