using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SmartChatAPI;

public sealed class WeatherPlugin
{
    [KernelFunction("get_current_weather")]
    [Description("Gets the current sample weather for a given city.")]
    public string GetCurrentWeather(
        [Description("The name of the city, e.g., Turin or Milan")] string city)
    {
        var normalized = city.Trim().ToLowerInvariant();

        return normalized switch
        {
            "turin" or "torino" => "Turin: 9°C, partly cloudy, light wind.",
            "milan" or "milano" => "Milan: 11°C, overcast, chance of light rain.",
            _ => $"{city}: 12°C, clear sky (sample data)."
        };
    }
}
