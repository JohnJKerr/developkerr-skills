using ModelContextProtocol.Extensions.Skills;

namespace Api;

public static class SkillCatalogue
{
    private const string UriRoot = "skill://developkerr";

    public static IReadOnlyList<McpServerSkillPackage> Load(string skillsFolder)
    {
        return Directory
            .EnumerateDirectories(skillsFolder)
            .Where(ContainsSkills)
            .Order(StringComparer.Ordinal)
            .SelectMany(LoadCategory)
            .ToList();
    }

    private static bool ContainsSkills(string folder)
    {
        return Directory
            .EnumerateDirectories(folder)
            .Any(skillFolder => File.Exists(Path.Combine(skillFolder, "SKILL.md")));
    }

    private static IReadOnlyList<McpServerSkillPackage> LoadCategory(string categoryFolder)
    {
        var category = Path.GetFileName(categoryFolder);
        var options = new McpServerSkillPackageDiscoveryOptions { UriPrefix = $"{UriRoot}/{category}/" };

        return McpServerSkillPackage.CreateFromSubdirectories(categoryFolder, options);
    }
}
