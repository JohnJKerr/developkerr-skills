using ModelContextProtocol.Extensions.Skills;

namespace Api;

public sealed record CatalogueSkill(
    string Name,
    string Category,
    string Description,
    IReadOnlyList<CatalogueFile> Files
)
{
    private const string Entrypoint = "SKILL.md";

    public static CatalogueSkill FromPackage(McpServerSkillPackage package, string categoryFolder)
    {
        var skill = package.Skill.ProtocolSkill!;
        var skillFolder = Path.Combine(categoryFolder, skill.Name!);
        var skillUri = skill.Uri[..^Entrypoint.Length];

        var files = skill.Resources.Entries!
            .Select(resource => CatalogueFile.FromResource(resource, skillUri, skillFolder))
            .ToList();

        return new CatalogueSkill(skill.Name!, Path.GetFileName(categoryFolder), skill.Description!, files);
    }
}
