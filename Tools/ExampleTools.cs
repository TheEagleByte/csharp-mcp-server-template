using System.ComponentModel;
using System.Text.Json;
using McpServer.Template.Extensions;
using ModelContextProtocol.Server;

namespace McpServer.Template.Tools;

/// <summary>
/// Example MCP tools demonstrating various patterns and capabilities
/// </summary>
[McpServerToolType]
public class ExampleTools
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    
    /// <summary>
    /// Simple echo tool that returns the input message
    /// </summary>
    /// <param name="message">The message to echo back</param>
    /// <returns>The same message that was input</returns>
    [McpServerTool, Description("Echoes the message back to the client.")]
    public static string Echo([Description("The message to echo")] string message) => message;

    /// <summary>
    /// Generates a timestamp with optional formatting
    /// </summary>
    /// <param name="format">Optional date format string (defaults to ISO 8601)</param>
    /// <returns>Current timestamp in the specified format</returns>
    [McpServerTool, Description("Gets the current timestamp in the specified format.")]
    public static string GetTimestamp([Description("Date format string (optional)")] string? format = null)
    {
        var now = DateTime.UtcNow;
        return format is null ? now.ToString("O") : now.ToString(format);
    }

    /// <summary>
    /// Calculates basic mathematical operations
    /// </summary>
    /// <param name="operation">The operation to perform (add, subtract, multiply, divide)</param>
    /// <param name="a">First number</param>
    /// <param name="b">Second number</param>
    /// <returns>Result of the calculation</returns>
    [McpServerTool, Description("Performs basic mathematical calculations.")]
    public static string Calculate(
        [Description("Operation: add, subtract, multiply, divide")] string operation,
        [Description("First number")] double a,
        [Description("Second number")] double b)
    {
        var result = operation.ToLower() switch
        {
            "add" => a + b,
            "subtract" => a - b,
            "multiply" => a * b,
            "divide" => b != 0 ? a / b : throw new ArgumentException("Cannot divide by zero"),
            _ => throw new ArgumentException($"Unknown operation: {operation}")
        };

        return $"{a} {operation} {b} = {result}";
    }

    /// <summary>
    /// Example of an async tool that makes an HTTP request
    /// </summary>
    /// <param name="httpClient">Injected HTTP client</param>
    /// <param name="url">URL to check</param>
    /// <returns>HTTP status information</returns>
    [McpServerTool, Description("Checks the HTTP status of a given URL.")]
    public static async Task<string> CheckHttpStatus(
        HttpClient httpClient,
        [Description("URL to check")] string url)
    {
        try
        {
            var response = await httpClient.GetAsync(url);
            return JsonSerializer.Serialize(new
            {
                Url = url,
                StatusCode = (int)response.StatusCode,
                StatusDescription = response.StatusCode.ToString(),
                IsSuccess = response.IsSuccessStatusCode,
                Headers = response.Headers.ToDictionary(h => h.Key, h => string.Join(", ", h.Value))
            }, JsonOptions);
        }
        catch (Exception ex)
        {
            return JsonSerializer.Serialize(new
            {
                Url = url,
                Error = ex.Message,
                IsSuccess = false
            }, JsonOptions);
        }
    }

    /// <summary>
    /// Generates a UUID
    /// </summary>
    /// <param name="format">UUID format (N, D, B, P, X)</param>
    /// <returns>Generated UUID in a specified format</returns>
    [McpServerTool, Description("Generates a new UUID/GUID.")]
    public static string GenerateUuid([Description("Format: N (no hyphens), D (hyphens), B (braces), P (parentheses), X (hex)")] string format = "D")
    {
        var guid = Guid.NewGuid();
        return format.ToUpper() switch
        {
            "N" => guid.ToString("N"),
            "D" => guid.ToString("D"),
            "B" => guid.ToString("B"),
            "P" => guid.ToString("P"),
            "X" => guid.ToString("X"),
            _ => guid.ToString("D")
        };
    }
}