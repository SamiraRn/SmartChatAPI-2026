using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using SmartChatAPI;

var builder = WebApplication.CreateBuilder(args);

const string ollamaEndpoint = "http://localhost:11434/v1";
const string modelId = "llama3.2:3b";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(ollamaEndpoint)
};

var kernelBuilder = Kernel.CreateBuilder();
kernelBuilder.AddOpenAIChatCompletion(
    modelId: modelId,
    apiKey: "ollama-local",
    httpClient: httpClient);

kernelBuilder.Plugins.AddFromType<WeatherPlugin>("Weather");
kernelBuilder.Plugins.AddFromType<SearchPlugin>("Search");

var kernel = kernelBuilder.Build();

builder.Services.AddSingleton(kernel);

var app = builder.Build();

app.MapPost("/api/chat", async (ChatRequest request, Kernel k, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest(new { error = "Message cannot be empty." });
    }

    var chatService = k.GetRequiredService<IChatCompletionService>();

    var history = new ChatHistory();
    history.AddSystemMessage("You are a helpful assistant. Use available plugins when relevant and answer concisely.");
    history.AddUserMessage(request.Message);

    var executionSettings = new OpenAIPromptExecutionSettings
    {
        FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
    };

    var result = await chatService.GetChatMessageContentAsync(
        history,
        executionSettings: executionSettings,
        kernel: k,
        cancellationToken: ct);

    return Results.Ok(new
    {
        reply = result.Content ?? string.Empty
    });
});

app.Run();

public sealed record ChatRequest(string Message);
