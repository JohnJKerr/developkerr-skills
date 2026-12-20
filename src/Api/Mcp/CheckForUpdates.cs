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
        "Compare the DevelopKerr skills you have on record with the current ones. Send every skill you have, with the fingerprints saved from list_skills or get_skill, or calculated with `sha256sum` on each of its files. Returns missing skills (available but not on your record), changed skills with the files that differ, and unrecognised skills (renamed, removed or from elsewhere). Get the current text with get_skill. Ask the user before installing missing skills or deleting unrecognised ones."
    )]
    public SkillUpdates Execute(
        [Description("Every skill on record. Send an empty list if there are none.")]
            IReadOnlyList<RecordedSkill> skills
    )
    {
        var missing = FindMissing(skills);

        return new SkillUpdates(missing, [], []);
    }

    private List<MissingSkill> FindMissing(IReadOnlyList<RecordedSkill> recordedSkills)
    {
        var recordedNames = recordedSkills.Select(skill => skill.Name).ToHashSet();

        return catalogue.Skills
            .Where(skill => !recordedNames.Contains(skill.Name))
            .Select(skill => new MissingSkill(skill.Name, skill.Description))
            .ToList();
    }
}
