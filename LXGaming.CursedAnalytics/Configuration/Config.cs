using System.Text.Json.Serialization;
using LXGaming.CursedAnalytics.Configuration.Categories;

namespace LXGaming.CursedAnalytics.Configuration;

public class Config {

    [JsonPropertyName("connectionStrings")]
    public Dictionary<string, string> ConnectionStrings { get; init; } = new() {
        { "StorageContext", "Host=127.0.0.1;Port=5432;Database=curse_analytics;Username=curse_analytics;Password=password;Pooling=true;Minimum Pool Size=1;Maximum Pool Size=2;GSS Encryption Mode=Disable;" }
    };

    [JsonPropertyName("services")]
    public ServiceCategory ServiceCategory { get; init; } = new();

    [JsonPropertyName("quartz")]
    public QuartzCategory QuartzCategory { get; init; } = new();

    [JsonPropertyName("web")]
    public WebCategory WebCategory { get; init; } = new();
}