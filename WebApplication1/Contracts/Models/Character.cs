using System.Text.Json.Serialization;

namespace WebApplication1.Contracts.Models
{
    public record CharacterApiResponse(ApiInfo Info, List<Character> Results);
    public record Character(long Id, string Name, string Status, string Species, string Gender,
        [property: JsonPropertyName("image")] string ImageUrl, CharacterLocation Origin);
    public record CharacterLocation(string Name, string Url);

    public record CharacterDetail(
        long Id,
        string Name,
        string Status,
        string Species,
        string Type,
        string Gender,
        CharacterLocation Origin,
        CharacterLocation Location,
        [property: JsonPropertyName("image")] string ImageUrl,
        string[] Episode,
        string Url,
        DateTime Created
    );
}
