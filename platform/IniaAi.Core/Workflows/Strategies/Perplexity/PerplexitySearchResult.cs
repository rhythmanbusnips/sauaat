// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Newtonsoft.Json;

namespace IniaAi.Core.Workflows.Strategies.Perplexity;

internal class PerplexitySearchResult
{
    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("snippet")]
    public string? Snippet { get; set; }

    [JsonProperty("date")]
    public string? Date { get; set; }
}
