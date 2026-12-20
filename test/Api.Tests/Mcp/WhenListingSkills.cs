using Api.Mcp;
using Shouldly;

namespace Api.Tests.Mcp;

public class WhenListingSkills
{
    [Fact]
    public void Each_skill_is_listed_with_its_category_and_description()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd", "Build behaviour test-first.")
            .WithSkill("writing", "explain", "Explain a concept.");
        var tool = new ListSkills(SkillCatalogue.Load(folder.Path));

        // Act
        var result = tool.Execute();

        // Assert
        var listed = result.Skills.Select(skill => (skill.Name, skill.Category, skill.Description));
        listed.ShouldBe([
            ("tdd", "engineering", "Build behaviour test-first."),
            ("explain", "writing", "Explain a concept."),
        ]);
    }

    [Fact]
    public void Each_file_is_listed_with_its_fingerprint()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "ui-design")
            .WithFile("engineering/ui-design/kill-list.md", "hello");
        var tool = new ListSkills(SkillCatalogue.Load(folder.Path));

        // Act
        var result = tool.Execute();

        // Assert
        var files = result.Skills.Single().Files;
        files.ShouldContainKeyAndValue(
            "kill-list.md",
            "2cf24dba5fb0a30e26e83b2ac5b9e29e1b161e5c1fa7425e73043362938b9824"
        );
    }
}
