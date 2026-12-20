namespace Api.Mcp;

public sealed record SkillList(IReadOnlyList<SkillSummary> Skills);

public sealed record SkillSummary(
    string Name,
    string Category,
    string Description,
    IReadOnlyDictionary<string, string> Files
)
{
    public static SkillSummary FromSkill(CatalogueSkill skill)
    {
        var files = skill.Files.ToDictionary(file => file.Path, file => file.Fingerprint);

        return new SkillSummary(skill.Name, skill.Category, skill.Description, files);
    }
}
