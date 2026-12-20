using Shouldly;

namespace Api.Tests;

public class WhenLoadingTheSkillCatalogue
{
    [Fact]
    public void Skills_from_every_category_are_included()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd")
            .WithSkill("writing", "explain");

        // Act
        var catalogue = SkillCatalogue.Load(folder.Path);

        // Assert
        var names = catalogue.Packages.Select(package => package.Skill.ProtocolSkill!.Frontmatter["name"]!.ToString());
        names.ShouldBe(["tdd", "explain"], ignoreOrder: true);
    }

    [Fact]
    public void A_skill_is_addressed_by_its_category_and_name()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd");

        // Act
        var catalogue = SkillCatalogue.Load(folder.Path);

        // Assert
        catalogue.Packages.Single().Skill.Id.ShouldBe("skill://developkerr/engineering/tdd/SKILL.md");
    }

    [Fact]
    public void Folders_without_skills_are_ignored()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd")
            .WithFile("docs/hosting/coolify.md", "# Hosting");

        // Act
        var catalogue = SkillCatalogue.Load(folder.Path);

        // Assert
        catalogue.Packages.Count.ShouldBe(1);
    }

    [Fact]
    public void A_skill_keeps_its_description()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "tdd", "Build behaviour test-first.");

        // Act
        var catalogue = SkillCatalogue.Load(folder.Path);

        // Assert
        var description = catalogue.Packages.Single().Skill.ProtocolSkill!.Frontmatter["description"]!.ToString();
        description.ShouldBe("Build behaviour test-first.");
    }

    [Fact]
    public void Supporting_files_are_served_alongside_their_skill()
    {
        // Arrange
        using var folder = new GivenASkillsFolder()
            .WithSkill("engineering", "ui-design")
            .WithFile("engineering/ui-design/kill-list.md", "# Kill list");

        // Act
        var catalogue = SkillCatalogue.Load(folder.Path);

        // Assert
        var resourceUris = catalogue.Packages.Single().Resources.Select(resource => resource.ProtocolResource!.Uri);
        resourceUris.ShouldContain("skill://developkerr/engineering/ui-design/kill-list.md");
    }
}
