namespace Api.Mcp;

public sealed record SkillUpdates(
    IReadOnlyList<MissingSkill> Missing,
    IReadOnlyList<ChangedSkill> Changed,
    IReadOnlyList<string> Unrecognised
);

public sealed record MissingSkill(string Name, string Description);

public sealed record ChangedSkill(string Name, IReadOnlyList<string> Files);
