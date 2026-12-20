using ModelContextProtocol.Extensions.Skills;

namespace Api;

public sealed class SkillCatalogue
{
    private const string UriRoot = "skill://developkerr";

    private SkillCatalogue(IReadOnlyList<McpServerSkillPackage> packages, IReadOnlyList<CatalogueSkill> skills)
    {
        Packages = packages;
        Skills = skills;
    }

    public IReadOnlyList<McpServerSkillPackage> Packages { get; }

    public IReadOnlyList<CatalogueSkill> Skills { get; }

    public static SkillCatalogue Load(string skillsFolder)
    {
        var packages = new List<McpServerSkillPackage>();
        var skills = new List<CatalogueSkill>();

        var categoryFolders = Directory
            .EnumerateDirectories(skillsFolder)
            .Where(ContainsSkills)
            .Order(StringComparer.Ordinal);

        foreach (var categoryFolder in categoryFolders)
        {
            var categoryPackages = LoadCategory(categoryFolder);
            var categorySkills = categoryPackages.Select(package => CatalogueSkill.FromPackage(package, categoryFolder));

            packages.AddRange(categoryPackages);
            skills.AddRange(categorySkills);
        }

        return new SkillCatalogue(packages, skills);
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
