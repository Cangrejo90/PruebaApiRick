using System.Text.Json.Serialization;
using System.Net.Http.Json;
using System.Net;
using System.Text;

// =========================================================
// 1. CONFIGURACIÓN DE LA APLICACIÓN (DI y Middleware)
// =========================================================

var builder = WebApplication.CreateBuilder(args);

// Paso 1: Definir el nombre de la política CORS
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// Paso 2: Configurar el servicio CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            // En desarrollo, permitimos solicitudes desde el puerto por defecto de Angular.
            // Para producción, esto debería ser reemplazado por la URL real de tu front-end.
            policy.WithOrigins("http://localhost:4200")
                // Permitir cualquier método (GET, POST, etc.)
                .AllowAnyMethod()
                // Permitir cualquier encabezado (Content-Type, Authorization, etc.)
                .AllowAnyHeader();
            // Si necesitas permitir cualquier origen (NO recomendado para producción), usa .AllowAnyOrigin()
        });
});

// Configuración del Cliente HTTP con Nombre/Tipado para la API de Rick and Morty.
// Esto centraliza la URL base y permite que el servicio la inyecte directamente (SOLID: DIP).
builder.Services.AddHttpClient<IRickAndMortyService, RickAndMortyApiService>(client =>
{
    client.BaseAddress = new Uri("https://rickandmortyapi.com/api/");
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configuración del Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Paso 3: Aplicar el middleware CORS antes de los endpoints
app.UseCors(MyAllowSpecificOrigins);

// =========================================================
// 2. DEFINICIÓN DE ENDPOINTS (Manejo HTTP)
// =========================================================

// Método auxiliar para manejar la lógica repetitiva de los Endpoints
IResult HandleServiceCall<T>(T? apiResponse, int page, string entityName) where T : class
{
    if (page < 1)
    {
        return Results.BadRequest(new { message = "El número de página debe ser 1 o superior." });
    }

    // Si la respuesta es nula (indicando 404 de la API externa) o sin resultados.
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


// ENDPOINT 2: /locations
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


// ENDPOINT 3: /episodes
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


// =========================================================
// 3. INTERFAZ Y SERVICIO (Lógica de Negocio/Acceso a Datos)
// =========================================================

/// <summary>
/// Contrato para acceder a los datos de la API de Rick and Morty (SOLID: DIP).
/// </summary>
public interface IRickAndMortyService
{
    Task<CharacterApiResponse?> GetCharactersAsync(
        string? name, string? status, string? species, string? type, string? gender, int page);

    Task<LocationApiResponse?> GetLocationsAsync(
        string? name, string? type, string? dimension, int page);

    Task<EpisodeApiResponse?> GetEpisodesAsync(
        string? name, string? episode, int page);
}

/// <summary>
/// Implementación del servicio de datos (SOLID: SRP).
/// </summary>
public class RickAndMortyApiService : IRickAndMortyService
{
    private readonly HttpClient _httpClient;

    public RickAndMortyApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Método genérico para construir la URL, realizar la llamada HTTP y manejar errores.
    /// </summary>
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
            return null; // Maneja el 404 de la API externa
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

// =========================================================
// 4. MODELOS DE DATOS (Records/DTOs)
// =========================================================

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