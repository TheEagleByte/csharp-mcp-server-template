using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace McpServer.Template.Resources;

/// <summary>
/// Example MCP resources demonstrating different resource types and patterns
/// </summary>
[McpServerResourceType]
public class ExampleResources
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    
    /// <summary>
    /// Simple text resource
    /// </summary>
    /// <returns>Hello world text</returns>
    [McpServerResource(UriTemplate = "hello://world", Name = "Hello World"),
     Description("A simple hello world text resource.")]
    public static string GetHelloWorld() => "Hello, World! This is a simple MCP resource.";

    /// <summary>
    /// JSON file resource
    /// </summary>
    /// <returns>Sample JSON file contents</returns>
    [McpServerResource(UriTemplate = "resource://json", Name = "Sample JSON File"),
     Description("A sample resource that returns a JSON file.")]
    public static ResourceContents GetJsonFileResource() => new BlobResourceContents
    {
        Blob = File.ReadAllText("SampleJson.json"),
        MimeType = "application/json",
        Uri = "resource://json"
    };

    /// <summary>
    /// Dynamic configuration resource
    /// </summary>
    /// <returns>Current server configuration as JSON</returns>
    [McpServerResource(UriTemplate = "config://server", Name = "Server Configuration"),
     Description("Returns the current server configuration and environment information.")]
    public static ResourceContents GetServerConfig()
    {
        var config = new
        {
            ServerName = "McpServer.Template",
            Version = "1.0.0",
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
            Environment.MachineName,
            Environment.ProcessorCount,
            Environment.WorkingSet,
            OSVersion = Environment.OSVersion.ToString(),
            CLRVersion = Environment.Version.ToString(),
            Timestamp = DateTime.UtcNow.ToString("O")
        };

        return new BlobResourceContents
        {
            Blob = JsonSerializer.Serialize(config, JsonOptions),
            MimeType = "application/json",
            Uri = "config://server"
        };
    }

    /// <summary>
    /// System status resource
    /// </summary>
    /// <returns>System status information</returns>
    [McpServerResource(UriTemplate = "status://system", Name = "System Status"),
     Description("Returns current system status and health information.")]
    public static ResourceContents GetSystemStatus()
    {
        var status = new
        {
            Status = "Healthy",
            Uptime = DateTime.UtcNow - Process.GetCurrentProcess().StartTime.ToUniversalTime(),
            MemoryUsage = new
            {
                Environment.WorkingSet,
                GCTotalMemory = GC.GetTotalMemory(false),
                Gen0Collections = GC.CollectionCount(0),
                Gen1Collections = GC.CollectionCount(1),
                Gen2Collections = GC.CollectionCount(2)
            },
            ThreadCount = Process.GetCurrentProcess().Threads.Count,
            Timestamp = DateTime.UtcNow.ToString("O")
        };

        return new BlobResourceContents
        {
            Blob = JsonSerializer.Serialize(status, JsonOptions),
            MimeType = "application/json",
            Uri = "status://system"
        };
    }

    /// <summary>
    /// API documentation resource
    /// </summary>
    /// <returns>API documentation with markdown format</returns>
    [McpServerResource(UriTemplate = "docs://api", Name = "API Documentation"),
     Description("Returns API documentation for this MCP server.")]
    public static ResourceContents GetApiDocumentation()
    {
        const string docs = """
                            # MCP Server API Documentation

                            ## Overview
                            This is a Model Context Protocol (MCP) server that provides tools, prompts, and resources for AI assistants.

                            ## Available Tools
                            - **Echo**: Echoes back the provided message
                            - **GetTimestamp**: Returns the current timestamp
                            - **Calculate**: Performs basic mathematical operations
                            - **CheckHttpStatus**: Checks the HTTP status of a URL
                            - **GenerateUuid**: Generates a new UUID

                            ## Available Prompts
                            - **Summarize**: Creates prompts for content summarization
                            - **ReviewCode**: Creates prompts for code review
                            - **ExplainCode**: Creates prompts for code explanation
                            - **GenerateDocumentation**: Creates prompts for documentation generation
                            - **TranslateText**: Creates prompts for text translation

                            ## Available Resources
                            - **Hello World**: Simple text resource
                            - **Sample JSON File**: Example JSON file
                            - **Server Configuration**: Current server configuration
                            - **System Status**: Current system health status
                            - **API Documentation**: This documentation

                            ## Usage
                            Connect your MCP client to this server and explore the available tools, prompts, and resources.

                            """;

        return new BlobResourceContents
        {
            Blob = docs,
            MimeType = "text/markdown",
            Uri = "docs://api"
        };
    }
}