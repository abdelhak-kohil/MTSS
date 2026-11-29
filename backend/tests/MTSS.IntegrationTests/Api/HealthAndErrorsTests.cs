using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MTSS.IntegrationTests.Api;

public sealed class HealthAndErrorsTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.WithWebHostBuilder(b =>
        b.UseEnvironment("Development")).CreateClient();

    [Fact]
    public async Task HealthLive_Returns200WithRequestIdHeader()
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "/api/v1/health/live");
        req.Headers.Add("X-Request-ID", "mtss-test-req-001");

        var resp = await _client.SendAsync(req);

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        resp.Headers.GetValues("X-Request-ID").Should().ContainSingle("mtss-test-req-001");
        var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetString().Should().Be("healthy");
    }

    [Fact]
    public async Task PublicSettings_ReturnsClassificationBanner()
    {
        var resp = await _client.GetAsync("/api/v1/settings/public");

        resp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("classificationBanner").GetString().Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task UnknownRoute_Returns404WithProblemDetailsAndRequestId()
    {
        var resp = await _client.GetAsync("/api/v1/does-not-exist");

        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
        resp.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
        var body = await resp.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetInt32().Should().Be(404);
        body.GetProperty("requestId").GetString().Should().NotBeNullOrWhiteSpace();
    }
}
