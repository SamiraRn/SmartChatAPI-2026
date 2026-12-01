using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SmartChatAPI;

public sealed class SearchPlugin
{
    private static readonly (string Title, string Summary)[] Docs =
    [
        ("Semantic Kernel Plugins", "Semantic Kernel plugins expose C# methods via [KernelFunction] so chat models can invoke tools."),
        ("REST API Design", "ASP.NET Core minimal APIs provide lightweight JSON endpoints with typed request and response contracts."),
        ("Model Portability", "Abstracting model configuration allows switching between local Ollama endpoints and Azure OpenAI without changing business logic.")
    ];

    [KernelFunction("search_notes")]
    [Description("Searches sample technical notes by keyword and returns matching items.")]
    public string SearchNotes(
        [Description("Keyword to search for in sample notes")] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return "No query provided.";
        }

        var q = query.Trim();
        var matches = Docs
            .Where(d => d.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                     || d.Summary.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(d => $"- {d.Title}: {d.Summary}")
            .ToArray();

        return matches.Length > 0
            ? string.Join("\n", matches)
            : $"No matching notes found for '{q}'.";
    }
}
