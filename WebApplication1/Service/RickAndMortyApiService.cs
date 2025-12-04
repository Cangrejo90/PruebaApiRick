using System.Net;
using System.Net.Http.Json;
using WebApplication1.Contracts.Interfaces;
using WebApplication1.Contracts.Models;
namespace WebApplication1.Service
{
    public class RickAndMortyApiService : IRickAndMortyService
    {
        private readonly HttpClient _httpClient;

        public RickAndMortyApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private async Task<T?> FetchDataFlexibleAsync<T>(string endpoint,int? id = null,List<string>? parameters = null) where T : class
        {
            string requestUrl = endpoint;

            if (id.HasValue)
            {
                requestUrl = $"{endpoint}/{id.Value}";
            }
            else if (parameters != null && parameters.Count > 0)
            {
                string queryString = "?" + string.Join("&", parameters);
                requestUrl = $"{endpoint}{queryString}";
            }
            
            try
            {
                var apiResponse = await _httpClient.GetFromJsonAsync<T>(requestUrl);
                return apiResponse;
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            catch (HttpRequestException ex)
            {
                throw new ApplicationException($"Error al acceder a la API externa en {requestUrl}.", ex);
            }
        }

        public Task<CharacterApiResponse?> GetCharactersAsync(
            string? name, string? status, string? species, string? type, string? gender, int page)
        {
            var parameters = new List<string> { $"page={page}" };

            if (!string.IsNullOrEmpty(name)) parameters.Add($"name={name}");
            if (!string.IsNullOrEmpty(status)) parameters.Add($"status={status}");
            if (!string.IsNullOrEmpty(species)) parameters.Add($"species={species}");
            if (!string.IsNullOrEmpty(type)) parameters.Add($"type={type}");
            if (!string.IsNullOrEmpty(gender)) parameters.Add($"gender={gender}");

            return FetchDataFlexibleAsync<CharacterApiResponse>("character",null, parameters);
        }

        public Task<CharacterDetail?> GetCharacterAsync(int id)
        {
            return FetchDataFlexibleAsync<CharacterDetail>("character", id);
        }

        public Task<LocationApiResponse?> GetLocationsAsync(
            string? name, string? type, string? dimension, int page)
        {
            var parameters = new List<string> { $"page={page}" };

            if (!string.IsNullOrEmpty(name)) parameters.Add($"name={name}");
            if (!string.IsNullOrEmpty(type)) parameters.Add($"type={type}");
            if (!string.IsNullOrEmpty(dimension)) parameters.Add($"dimension={dimension}");

            return FetchDataFlexibleAsync<LocationApiResponse>("location", null, parameters);
        }

        public Task<EpisodeApiResponse?> GetEpisodesAsync(
            string? name, string? episode, int page)
        {
            var parameters = new List<string> { $"page={page}" };

            if (!string.IsNullOrEmpty(name)) parameters.Add($"name={name}");
            if (!string.IsNullOrEmpty(episode)) parameters.Add($"episode={episode}");

            return FetchDataFlexibleAsync<EpisodeApiResponse>("episode", null, parameters);
        }
    }
}
