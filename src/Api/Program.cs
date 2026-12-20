using Api;
using Api.Mcp;
using ModelContextProtocol.Extensions.Skills;

var builder = WebApplication.CreateBuilder(args);

var skillsFolder = Path.Combine(AppContext.BaseDirectory, "skills");
var catalogue = SkillCatalogue.Load(skillsFolder);

builder.Services.AddSingleton(catalogue);

builder.Services
    .AddMcpServer(options => options.ServerInfo = new() { Name = "developkerr", Version = "1.0.0" })
    .WithHttpTransport()
    .WithSkillPackages(catalogue.Packages)
    .WithTools<ListSkills>()
    .WithTools<GetSkill>()
    .WithTools<CheckForUpdates>();

var app = builder.Build();

app.MapMcp("/mcp");

app.Run();

public partial class Program;
