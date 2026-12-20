namespace Api.Tests;

public sealed class GivenASkillsFolder : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("skills-");

    public string Path => _folder.FullName;

    public GivenASkillsFolder WithSkill(string category, string name, string description = "A skill.")
    {
        var content = $"""
            ---
            name: {name}
            description: {description}
            ---

            # {name}
            """;

        return WithFile($"{category}/{name}/SKILL.md", content);
    }

    public GivenASkillsFolder WithFile(string relativePath, string content)
    {
        var filePath = System.IO.Path.Combine(Path, relativePath);
        var directory = System.IO.Path.GetDirectoryName(filePath)!;

        Directory.CreateDirectory(directory);
        File.WriteAllText(filePath, content);

        return this;
    }

    public void Dispose()
    {
        _folder.Delete(recursive: true);
    }
}
