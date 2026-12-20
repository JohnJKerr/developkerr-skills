using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

namespace Api.IntegrationTests;

public class WhenListingSkillsOverMcp(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private const string ListSkills = """
        {
          "jsonrpc": "2.0",
          "id": 1,
          "method": "skills/list",
          "params": {
            "_meta": {
              "io.modelcontextprotocol/protocolVersion": "2026-07-28",
              "io.modelcontextprotocol/clientInfo": { "name": "integration-tests", "version": "1.0.0" },
              "io.modelcontextprotocol/clientCapabilities": {}
            }
          }
        }
        """;

    [Fact]
    public async Task The_request_succeeds()
    {
        // Arrange
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/mcp");
        request.Headers.Add("Accept", "application/json, text/event-stream");
        request.Headers.Add("MCP-Protocol-Version", "2026-07-28");
        request.Headers.Add("Mcp-Method", "skills/list");
        request.Content = new StringContent(ListSkills, Encoding.UTF8, "application/json");

        // Act
        using var response = await client.SendAsync(request);

        // Assert
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
