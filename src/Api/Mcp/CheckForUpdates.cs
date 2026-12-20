using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Api.Mcp;

[McpServerToolType]
public class CheckForUpdates(SkillCatalogue catalogue)
{
    [McpServerTool(
        Name = "check_for_updates",
        Title = "Check for skill updates",
        ReadOnly = true,
        Idempotent = true,
        OpenWorld = false
    )]
    [Description(
        "Compare the DevelopKerr skills you have on record with the current ones. Send every skill you have, with the fingerprints saved from list_skills or get_skill, or calculated with `sha256sum` on each of its files. A skill sent without fingerprints is reported as changed. If the skills are installed in more than one place, such as in several agents' skill folders, check each copy with its own call, and follow symlinks to the files they point to. Returns missing skills (available but not on your record), changed skills with the files that differ, and unrecognised skills (renamed, removed or from elsewhere). Get the current text with get_skill. Ask the user before installing missing skills or deleting unrecognised ones."
    )]
    public SkillUpdates Execute(
        [Description("Every skill on record. Send an empty list if there are none.")]
            IReadOnlyList<RecordedSkill> skills
    )
    {
        var missing = FindMissing(skills);

        var changed = FindChanged(skills);

        var unrecognised = FindUnrecognised(skills);

        return new SkillUpdates(missing, changed, unrecognised);
    }

    private List<MissingSkill> FindMissing(IReadOnlyList<RecordedSkill> recordedSkills)
    {
        var recordedNames = recordedSkills.Select(skill => skill.Name).ToHashSet();

        return catalogue.Skills
            .Where(skill => !recordedNames.Contains(skill.Name))
            .Select(skill => new MissingSkill(skill.Name, skill.Description))
            .ToList();
    }

    private List<ChangedSkill> FindChanged(IReadOnlyList<RecordedSkill> recordedSkills)
    {
        var changedSkills = new List<ChangedSkill>();

        foreach (var recordedSkill in recordedSkills)
        {
            var skill = catalogue.Skills.SingleOrDefault(skill => skill.Name == recordedSkill.Name);
            if (skill is null)
            {
                continue;
            }

            var changedFiles = FindChangedFiles(skill, recordedSkill);
            if (changedFiles.Count > 0)
            {
                changedSkills.Add(new ChangedSkill(skill.Name, changedFiles));
            }
        }

        return changedSkills;
    }

    private List<string> FindUnrecognised(IReadOnlyList<RecordedSkill> recordedSkills)
    {
        var currentNames = catalogue.Skills.Select(skill => skill.Name).ToHashSet();

        return recordedSkills
            .Select(skill => skill.Name)
            .Where(name => !currentNames.Contains(name))
            .ToList();
    }

    private static List<string> FindChangedFiles(CatalogueSkill skill, RecordedSkill recordedSkill)
    {
        var recordedFiles = recordedSkill.Files ?? new Dictionary<string, string>();
        var currentPaths = skill.Files.Select(file => file.Path).ToHashSet();
        var removedPaths = recordedFiles.Keys.Where(path => !currentPaths.Contains(path));

        return skill.Files
            .Where(file => !file.Matches(recordedFiles.GetValueOrDefault(file.Path)))
            .Select(file => file.Path)
            .Concat(removedPaths)
            .ToList();
    }
}
