using SmartChatAPI;
using Xunit;

namespace SmartChatAPI.Tests;

public sealed class PluginTests
{
    [Fact]
    public void WeatherPlugin_ReturnsExpectedSample_ForTurin()
    {
        var plugin = new WeatherPlugin();
        var result = plugin.GetCurrentWeather("Turin");
        Assert.Contains("9°C", result);
    }

    [Fact]
    public void SearchPlugin_ReturnsMatchingNote_ForPlugins()
    {
        var plugin = new SearchPlugin();
        var result = plugin.SearchNotes("Plugins");
        Assert.Contains("Semantic Kernel Plugins", result);
    }
}
