using System.ComponentModel;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace McpServer.Template.Prompts;

/// <summary>
/// Example MCP prompts for various AI tasks
/// </summary>
[McpServerPromptType]
public class ExamplePrompts
{
    /// <summary>
    /// Creates a prompt to summarize content
    /// </summary>
    /// <param name="content">The content to summarize</param>
    /// <param name="maxLength">Maximum length of summary (optional)</param>
    /// <returns>A chat message for summarization</returns>
    [McpServerPrompt, Description("Creates a prompt to summarize the provided content.")]
    public static ChatMessage Summarize(
        [Description("The content to summarize")] string content,
        [Description("Maximum length of summary (optional)")] int? maxLength = null)
    {
        var prompt = maxLength.HasValue
            ? $"Please summarize this content in no more than {maxLength} characters: {content}"
            : $"Please summarize this content into a concise summary: {content}";

        return new ChatMessage(ChatRole.User, prompt);
    }

    /// <summary>
    /// Creates a prompt for code review
    /// </summary>
    /// <param name="code">The code to review</param>
    /// <param name="language">Programming language (optional)</param>
    /// <returns>A chat message for code review</returns>
    [McpServerPrompt, Description("Creates a prompt for reviewing code quality and suggesting improvements.")]
    public static ChatMessage ReviewCode(
        [Description("The code to review")] string code,
        [Description("Programming language (optional)")] string? language = null)
    {
        var languageHint = !string.IsNullOrEmpty(language) ? $" This is {language} code." : "";

        return new ChatMessage(ChatRole.User,
            $"Please review this code for quality, best practices, security issues, and suggest improvements.{languageHint}\n\n```\n{code}\n```");
    }

    /// <summary>
    /// Creates a prompt for explaining code functionality
    /// </summary>
    /// <param name="code">The code to explain</param>
    /// <param name="level">Explanation level (beginner, intermediate, advanced)</param>
    /// <returns>A chat message for code explanation</returns>
    [McpServerPrompt, Description("Creates a prompt to explain what code does and how it works.")]
    public static ChatMessage ExplainCode(
        [Description("The code to explain")] string code,
        [Description("Explanation level: beginner, intermediate, advanced")] string level = "intermediate")
    {
        return new ChatMessage(ChatRole.User,
            $"Please explain what this code does and how it works, targeting a {level} level audience:\n\n```\n{code}\n```");
    }

    /// <summary>
    /// Creates a prompt for generating documentation
    /// </summary>
    /// <param name="content">The content to document</param>
    /// <param name="format">Documentation format (markdown, html, plain)</param>
    /// <returns>A chat message for documentation generation</returns>
    [McpServerPrompt, Description("Creates a prompt to generate documentation for the provided content.")]
    public static ChatMessage GenerateDocumentation(
        [Description("The content to document (code, API, etc.)")] string content,
        [Description("Documentation format: markdown, html, plain")] string format = "markdown")
    {
        return new ChatMessage(ChatRole.User,
            $"Please generate comprehensive documentation in {format} format for the following:\n\n{content}");
    }

    /// <summary>
    /// Creates a prompt for translating text
    /// </summary>
    /// <param name="text">Text to translate</param>
    /// <param name="targetLanguage">Target language</param>
    /// <param name="sourceLanguage">Source language (optional, will auto-detect if not provided)</param>
    /// <returns>A chat message for translation</returns>
    [McpServerPrompt, Description("Creates a prompt to translate text between languages.")]
    public static ChatMessage TranslateText(
        [Description("Text to translate")] string text,
        [Description("Target language")] string targetLanguage,
        [Description("Source language (optional, auto-detect if not provided)")] string? sourceLanguage = null)
    {
        var sourceHint = !string.IsNullOrEmpty(sourceLanguage) ? $" from {sourceLanguage}" : "";

        return new ChatMessage(ChatRole.User,
            $"Please translate the following text{sourceHint} to {targetLanguage}:\n\n{text}");
    }
}