using Microsoft.AspNetCore.Mvc.Testing;
using ModelContextProtocol.Client;
using Shouldly;

namespace Api.IntegrationTests;

public class WhenCallingTheSkillTools(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Listing_skills_succeeds()
    {
        // Arrange
        await using var mcpClient = await ConnectMcpClient();

        // Act
        var result = await mcpClient.CallToolAsync("list_skills");

        // Assert
        result.IsError.ShouldNotBe(true);
    }

    [Fact]
    public async Task Getting_a_skill_succeeds()
    {
        // Arrange
        await using var mcpClient = await ConnectMcpClient();
        var arguments = new Dictionary<string, object?> { ["name"] = "tdd" };

        // Act
        var result = await mcpClient.CallToolAsync("get_skill", arguments);

        // Assert
        result.IsError.ShouldNotBe(true);
    }

    private async Task<McpClient> ConnectMcpClient()
    {
        var httpClient = factory.CreateClient();
        var transportOptions = new HttpClientTransportOptions
        {
            Endpoint = new Uri(factory.ClientOptions.BaseAddress, "/mcp"),
            TransportMode = HttpTransportMode.StreamableHttp,
        };
        var transport = new HttpClientTransport(transportOptions, httpClient);

        return await McpClient.CreateAsync(transport);
    }
}
