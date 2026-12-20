using Api.Mcp;
using ModelContextProtocol;
using Shouldly;

namespace Api.Tests.Mcp;

public class WhenGettingASkill
{
    [Fact]
    public void Its_files_are_returned_with_their_content_and_fingerprints()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd")
            .WithSkill("engineering", "ui-design")
            .WithFile("engineering/ui-design/kill-list.md", "hello");
        var tool = new GetSkill(SkillCatalogue.Load(folder.Path));
        var expectedFile = new CatalogueFile(
            "kill-list.md",
            "2cf24dba5fb0a30e26e83b2ac5b9e29e1b161e5c1fa7425e73043362938b9824",
            "hello"
        );

        // Act
        var result = tool.Execute("ui-design");

        // Assert
        result.Files.ShouldContain(expectedFile);
    }

    [Fact]
    public void An_unknown_name_is_rejected_with_a_pointer_to_list_skills()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd");
        var tool = new GetSkill(SkillCatalogue.Load(folder.Path));

        // Act
        var exception = Xunit.Record.Exception(() => tool.Execute("unknown"));

        // Assert
        var message = (exception as McpException)?.Message;
        message.ShouldBe("There is no skill named 'unknown'. Call list_skills to see the available names.");
    }
}
