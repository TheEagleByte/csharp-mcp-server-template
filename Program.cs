using McpServer.Template.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add MCP Server services
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly()
    .WithPromptsFromAssembly()
    .WithResourcesFromAssembly();

// Add an HTTP client for external API calls
builder.Services.AddHttpClient();

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck<McpServerHealthCheck>("mcp_server");

var app = builder.Build();

// Configure health check endpoint
app.MapHealthChecks("/health");

// Configure MCP endpoint
app.MapMcp();

app.Run();