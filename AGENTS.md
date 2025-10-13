# AGENTS.md

This file provides guidance to AI Agents when working with code in this repository.

## Project Overview

This is a comprehensive .NET template for creating MCP (Model Context Protocol) servers using .NET 8 and ASP.NET Core. The template provides a robust foundation with extensive examples, Docker support, comprehensive documentation, and automated CI/CD workflows.

## Template Structure

### Core Files
- **Program.cs**: Entry point with MCP server configuration, HTTP transport, and service registration
- **McpServer.Template.csproj**: Project file with package references and metadata
- **McpServer.Template.sln**: Solution file
- **Dockerfile**: Multi-stage Docker build with ASP.NET Core runtime
- **README.md**: Comprehensive documentation with examples and guides

### Template Configuration
- **.template.config/template.json**: Defines template parameters and behavior for `dotnet new`
- **Parameters**: Port, ServerName, Framework with automatic namespace replacement

### Source Directories
- **Tools/**: MCP tool implementations with comprehensive examples
- **Prompts/**: MCP prompt implementations for AI interactions
- **Resources/**: MCP resource implementations for data access
- **Extensions/**: Utility classes including HTTP client helpers

### CI/CD and Automation
- **.github/workflows/**: Comprehensive GitHub Actions workflows
- **.github/dependabot.yml**: Automated dependency management
- **.github/ISSUE_TEMPLATE/**: Structured issue reporting
- **.github/PULL_REQUEST_TEMPLATE.md**: PR template with checklists

## Common Commands

### Template Usage
```bash
# Install the template
dotnet new install ./

# Create a new MCP server with default settings
dotnet new mcp-server -n MyMcpServer

# Create with custom parameters
dotnet new mcp-server -n MyCompany.McpServer --ServerName "My Custom Server" --Port 8080

# Uninstall template
dotnet new uninstall ./
```

### Development
```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the server (listens on port from appsettings.json)
dotnet run

# Run with development environment
ASPNETCORE_ENVIRONMENT=Development dotnet run
```

### Docker
```bash
# Build Docker image
docker build -t mcp-server-template .

# Run in Docker (exposes port 5000)
docker run -p 5000:5000 mcp-server-template

# Run with environment variables
docker run -p 5000:5000 -e ASPNETCORE_ENVIRONMENT=Development mcp-server-template
```

### Testing
```bash
# Test template generation locally
cd /tmp
dotnet new mcp-server -n TestServer
cd TestServer
dotnet build
dotnet run

# Clean up
rm -rf /tmp/TestServer
```

## Architecture

### Project Structure
```
├── .template.config/           # Template configuration for dotnet new
│   └── template.json
├── .github/                    # CI/CD workflows and templates
│   ├── workflows/
│   ├── ISSUE_TEMPLATE/
│   └── dependabot.yml
├── Extensions/                 # Utility classes
│   └── HttpClientExtensions.cs
├── Tools/                      # MCP tools implementation
│   └── ExampleTools.cs
├── Prompts/                    # MCP prompts implementation
│   └── ExamplePrompts.cs
├── Resources/                  # MCP resources implementation
│   └── ExampleResources.cs
├── Program.cs                  # Application entry point
├── Dockerfile                 # Multi-stage Docker build
├── appsettings.json           # Server configuration
└── README.md                  # Comprehensive documentation
```

### MCP Server Configuration
The server uses ModelContextProtocol.AspNetCore for ASP.NET Core integration:
- **Service Registration**: `AddMcpServer()` with auto-discovery
- **Transport**: HTTP transport via `WithHttpTransport()`
- **Auto-Discovery**: Tools, prompts, and resources via `WithToolsFromAssembly()`, `WithPromptsFromAssembly()`, `WithResourcesFromAssembly()`
- **Dependency Injection**: HttpClient and other services pre-configured

### Implementation Patterns

#### Tools (Functions AI assistants can call)
```csharp
[McpServerToolType]
public class ExampleTools
{
    [McpServerTool, Description("Tool description")]
    public static string ToolMethod([Description("Parameter description")] string param) => result;

    // Async tools with dependency injection
    [McpServerTool, Description("Async tool with HTTP client")]
    public static async Task<string> AsyncTool(HttpClient httpClient, string url) => await result;
}
```

#### Prompts (Reusable AI prompt templates)
```csharp
[McpServerPromptType]
public class ExamplePrompts
{
    [McpServerPrompt, Description("Prompt description")]
    public static ChatMessage PromptMethod([Description("Content to process")] string content) =>
        new(ChatRole.User, $"Process this: {content}");
}
```

#### Resources (Read-only data access)
```csharp
[McpServerResourceType]
public class ExampleResources
{
    [McpServerResource(UriTemplate = "scheme://path", Name = "Resource Name"),
     Description("Resource description")]
    public static ResourceContents GetResource() => new BlobResourceContents
    {
        Blob = "content",
        MimeType = "text/plain",
        Uri = "scheme://path"
    };
}
```

### Dependencies
- **ModelContextProtocol** (v0.3.0-preview.4): Core MCP functionality
- **ModelContextProtocol.AspNetCore** (v0.3.0-preview.4): ASP.NET Core integration
- **Microsoft.Extensions.Hosting** (v9.0.9): Host builder and dependency injection

### Example Implementations

#### Tools (5 comprehensive examples)
- **Echo**: Simple text processing with parameter descriptions
- **GetTimestamp**: Date/time utilities with optional formatting
- **Calculate**: Mathematical operations with error handling
- **CheckHttpStatus**: Async HTTP monitoring with dependency injection and JSON serialization
- **GenerateUuid**: UUID generation with multiple format options

#### Prompts (5 AI task examples)
- **Summarize**: Content summarization with length controls
- **ReviewCode**: Code review assistance with language hints
- **ExplainCode**: Code explanation with difficulty levels
- **GenerateDocumentation**: Documentation generation with format options
- **TranslateText**: Language translation with auto-detection

#### Resources (5 different resource types)
- **Hello World**: Simple text resource
- **Sample JSON File**: File-based resource reading
- **Server Configuration**: Dynamic configuration data with environment info
- **System Status**: Runtime health and performance metrics
- **API Documentation**: Embedded markdown documentation

## CI/CD Automation

### GitHub Actions Workflows
- **Template Validation**: Multi-scenario testing on push/PR
- **Release Management**: Automated packaging and distribution
- **Health Check**: Daily monitoring with failure alerts
- **Dependency Updates**: Weekly package monitoring and testing

### Automated Quality Assurance
- **Template Generation Testing**: Multiple parameter combinations
- **Build Verification**: Ensures generated projects compile
- **Docker Integration**: Container build and startup testing
- **Security Scanning**: Basic vulnerability and secret detection
- **Documentation Validation**: README completeness checks

### Dependency Management
- **Dependabot**: Automated NuGet, Docker, and GitHub Actions updates
- **Intelligent Grouping**: Related packages updated together
- **Testing Integration**: Updates tested before merging

## Development Guidelines

### When Working with This Template

1. **Testing Changes**: Always test template generation locally
2. **Documentation**: Update README.md for user-facing changes
3. **Examples**: Maintain comprehensive, working examples
4. **CI/CD**: Ensure workflows pass before merging

### Template Parameter Guidelines
- **Port**: Use template parameter for server port configuration
- **Namespace**: Automatic replacement via `sourceName` in template.json
- **ServerName**: Display name for MCP server identification

### Code Patterns to Follow
- **Dependency Injection**: Use constructor injection for services
- **Async/Await**: Use for I/O operations (HTTP calls, file access)
- **Error Handling**: Comprehensive try-catch with meaningful messages
- **JSON Serialization**: Use consistent JsonSerializerOptions
- **Documentation**: XML comments for all public APIs

### Security Considerations
- **Input Validation**: Validate all tool parameters
- **Error Messages**: Don't expose sensitive information
- **Dependencies**: Keep packages updated via Dependabot
- **Docker**: Use non-root user and minimal base images

## Testing Strategy

### Local Testing
```bash
# Test template installation and generation
dotnet new install ./
cd /tmp && dotnet new mcp-server -n TestServer
cd TestServer && dotnet build && dotnet run

# Test with custom parameters
dotnet new mcp-server -n CustomTest --Port 8080 --ServerName "Test Server"
```

### Automated Testing
- **Matrix Testing**: Multiple scenarios and parameters
- **Integration Testing**: Full build and run cycle
- **Container Testing**: Docker build and startup
- **Template Validation**: Structure and configuration verification

### Quality Gates
- ✅ Template generates successfully
- ✅ Generated project builds without errors
- ✅ Generated project runs and serves MCP endpoints
- ✅ Docker container builds and runs
- ✅ All workflows pass
- ✅ Documentation is complete and accurate