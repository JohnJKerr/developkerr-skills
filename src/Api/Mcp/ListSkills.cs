using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Api.Mcp;

[McpServerToolType]
public class ListSkills(SkillCatalogue catalogue)
{
    [McpServerTool(
        Name = "list_skills",
        Title = "List skills",
        ReadOnly = true,
        Idempotent = true,
        OpenWorld = false
    )]
    [Description(
        "List every DevelopKerr skill with its category, what it is for, and the SHA-256 fingerprint of each of its files. Call get_skill with a name to read one."
    )]
    public SkillList Execute()
    {
        var skills = catalogue.Skills
            .Select(SkillSummary.FromSkill)
            .ToList();

        return new SkillList(skills);
    }
}
