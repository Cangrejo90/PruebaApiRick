using System.Text.Json.Serialization;
using System.Net.Http.Json;
using System.Net;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
});

builder.Services.AddHttpClient<IRickAndMortyService, RickAndMortyApiService>(client =>
{
    client.BaseAddress = new Uri("https://rickandmortyapi.com/api/");
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(MyAllowSpecificOrigins);

IResult HandleServiceCall<T>(T? apiResponse, int page, string entityName) where T : class
{
    if (page < 1)
    {
        return Results.BadRequest(new { message = "El número de página debe ser 1 o superior." });
    }

    if (apiResponse == null || (apiResponse.GetType().GetProperty("Results")?.GetValue(apiResponse) as System.Collections.IList)?.Count == 0)
    {
        return Results.NotFound(new { message = $"No se encontraron {entityName} con los filtros y/o página {page} especificados." });
    }

    return Results.Ok(apiResponse);
}


// ENDPOINT 1: /characters
app.MapGet("/characters", async (
        string? name,
        string? status,
        string? species,
        string? type,
        string? gender,
        int page,
        IRickAndMortyService service) =>
{
    try
    {
        var apiResponse = await service.GetCharactersAsync(name, status, species, type, gender, page);
        return HandleServiceCall(apiResponse, page, "personajes");
    }
    catch (ApplicationException ex)
    {
        return Results.Json(new { message = ex.Message }, statusCode: 500);
    }
})
    .WithName("GetCharactersWithPaginationAndFilters")
    .WithOpenApi();

app.MapGet("/locations", async (
        string? name,
        string? type,
        string? dimension,
        int page,
        IRickAndMortyService service) =>
{
    try
    {
        var apiResponse = await service.GetLocationsAsync(name, type, dimension, page);
        return HandleServiceCall(apiResponse, page, "ubicaciones");
    }
    catch (ApplicationException ex)
    {
        return Results.Json(new { message = ex.Message }, statusCode: 500);
    }
})
    .WithName("GetLocationsWithPaginationAndFilters")
    .WithOpenApi();

app.MapGet("/episodes", async (
        string? name,
        string? episode,
        int page,
        IRickAndMortyService service) =>
{
    try
    {
        var apiResponse = await service.GetEpisodesAsync(name, episode, page);
        return HandleServiceCall(apiResponse, page, "episodios");
    }
    catch (ApplicationException ex)
    {
        return Results.Json(new { message = ex.Message }, statusCode: 500);
    }
})
    .WithName("GetEpisodesWithPaginationAndFilters")
    .WithOpenApi();

app.Run();


public interface IRickAndMortyService
{
    Task<CharacterApiResponse?> GetCharactersAsync(
        string? name, string? status, string? species, string? type, string? gender, int page);

    Task<LocationApiResponse?> GetLocationsAsync(
        string? name, string? type, string? dimension, int page);

    Task<EpisodeApiResponse?> GetEpisodesAsync(
        string? name, string? episode, int page);
}

public class RickAndMortyApiService : IRickAndMortyService
{
    private readonly HttpClient _httpClient;

    public RickAndMortyApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private async Task<T?> FetchDataAsync<T>(string endpoint, List<string> parameters) where T : class
    {
        string queryString = "?" + string.Join("&", parameters);
        var requestUrl = $"{endpoint}{queryString}";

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
            throw new ApplicationException($"Error al acceder a la API externa de {endpoint}.", ex);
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

        return FetchDataAsync<CharacterApiResponse>("character", parameters);
    }

    public Task<LocationApiResponse?> GetLocationsAsync(
        string? name, string? type, string? dimension, int page)
    {
        var parameters = new List<string> { $"page={page}" };

        if (!string.IsNullOrEmpty(name)) parameters.Add($"name={name}");
        if (!string.IsNullOrEmpty(type)) parameters.Add($"type={type}");
        if (!string.IsNullOrEmpty(dimension)) parameters.Add($"dimension={dimension}");

        return FetchDataAsync<LocationApiResponse>("location", parameters);
    }

    public Task<EpisodeApiResponse?> GetEpisodesAsync(
        string? name, string? episode, int page)
    {
        var parameters = new List<string> { $"page={page}" };

        if (!string.IsNullOrEmpty(name)) parameters.Add($"name={name}");
        if (!string.IsNullOrEmpty(episode)) parameters.Add($"episode={episode}");

        return FetchDataAsync<EpisodeApiResponse>("episode", parameters);
    }
}

public record ApiInfo(int Count, int Pages, string? Next, string? Prev);

// Personajes
public record CharacterApiResponse(ApiInfo Info, List<Character> Results);
public record Character(long Id, string Name, string Status, string Species, string Gender,
    [property: JsonPropertyName("image")] string ImageUrl, CharacterLocation Origin);
public record CharacterLocation(string Name, string Url);

// Ubicaciones
public record LocationApiResponse(ApiInfo Info, List<Location> Results);
public record Location(long Id, string Name, string Type, string Dimension, List<string> Residents, string Url);

// Episodios
public record EpisodeApiResponse(ApiInfo Info, List<Episode> Results);
public record Episode(long Id, string Name, [property: JsonPropertyName("air_date")] string AirDate,
    [property: JsonPropertyName("episode")] string EpisodeCode, List<string> Characters, string Url);   