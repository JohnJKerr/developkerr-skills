namespace Api.Mcp;

public sealed record SkillContent(string Name, IReadOnlyList<CatalogueFile> Files);
