# SmartChatAPI (.NET 11 + Semantic Kernel)

An ASP.NET Core Minimal Web API built with C#, .NET 11, and Microsoft Semantic Kernel, demonstrating chat orchestration and `[KernelFunction]` plugins (`WeatherPlugin` and `SearchPlugin`) connected to a local Ollama endpoint (`http://localhost:11434/v1` running `llama3.2:3b`), with configuration structured so it can be adapted to Azure OpenAI.

## Architecture

```mermaid
flowchart LR
    Client["Client (HTTP POST /api/chat)"] --> API["ASP.NET Core Web API"]
    API --> SK["Semantic Kernel (FunctionChoiceBehavior.Auto)"]
    SK <--> LLM["Ollama Endpoint (http://localhost:11434/v1 - llama3.2:3b)"]
    SK --> Weather["WeatherPlugin (get_current_weather)"]
    SK --> Search["SearchPlugin (search_notes)"]