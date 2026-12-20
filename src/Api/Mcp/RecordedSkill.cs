using System.ComponentModel;

namespace Api.Mcp;

public sealed record RecordedSkill(
    [property: Description("The skill's name.")] string Name,
    [property: Description(
        "The SHA-256 fingerprint of each of the skill's files, keyed by its path within the skill folder, such as SKILL.md."
    )]
        IReadOnlyDictionary<string, string>? Files = null
);
