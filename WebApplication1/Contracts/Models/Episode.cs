using System.Text.Json.Serialization;

namespace WebApplication1.Contracts.Models
{
    public record EpisodeApiResponse(ApiInfo Info, List<Episode> Results);
    public record Episode(long Id, string Name, [property: JsonPropertyName("air_date")] string AirDate,
        [property: JsonPropertyName("episode")] string EpisodeCode, List<string> Characters, string Url);
}
