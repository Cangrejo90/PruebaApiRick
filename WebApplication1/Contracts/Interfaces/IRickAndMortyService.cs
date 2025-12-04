using WebApplication1.Contracts.Models;

namespace WebApplication1.Contracts.Interfaces
{
    public interface IRickAndMortyService
    {
        Task<CharacterDetail?> GetCharacterAsync(int id);
        Task<CharacterApiResponse?> GetCharactersAsync(
            string? name, string? status, string? species, string? type, string? gender, int page);

        Task<LocationApiResponse?> GetLocationsAsync(
            string? name, string? type, string? dimension, int page);

        Task<EpisodeApiResponse?> GetEpisodesAsync(
            string? name, string? episode, int page);
    }
}
