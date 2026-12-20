using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace Api.Mcp;

[McpServerToolType]
public class GetSkill(SkillCatalogue catalogue)
{
    [McpServerTool(
        Name = "get_skill",
        Title = "Get a skill",
        ReadOnly = true,
        Idempotent = true,
        OpenWorld = false
    )]
    [Description(
        "Get a DevelopKerr skill's instructions and supporting files, each with its SHA-256 fingerprint. Follow SKILL.md to use the skill. When it links to another skill, get that skill by its name."
    )]
    public SkillContent Execute(
        [Description("The name of a skill returned by list_skills, such as tdd.")] string name
    )
    {
        var skill = catalogue.Skills.SingleOrDefault(skill => skill.Name == name);
        if (skill is null)
        {
            throw new McpException(
                $"There is no skill named '{name}'. Call list_skills to see the available names."
            );
        }

        return new SkillContent(skill.Name, skill.Files);
    }
}
