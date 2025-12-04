using WebApplication1.Contracts.Interfaces;
using WebApplication1.Service;

namespace WebApplication1.EndPoints
{
    public static class RickAndMortyEndpoints
    {
        public static void MapRickAndMortyRoutes(this WebApplication app)
        {
            app.MapGet("/character", GetCharacter)
                .WithName("GetCharacterWithPaginationAndFilters")
                .WithOpenApi();

            app.MapGet("/characters", GetCharacters)
                .WithName("GetCharactersWithPaginationAndFilters")
                .WithOpenApi();

            app.MapGet("/locations", GetLocations)
                .WithName("GetLocationsWithPaginationAndFilters")
                .WithOpenApi();

            app.MapGet("/episodes", GetEpisodes)
                .WithName("GetEpisodesWithPaginationAndFilters")
                .WithOpenApi();
        }
        private static async Task<IResult> GetCharacter(int id, IRickAndMortyService service)
        {
            try
            {
                var apiResponse = await service.GetCharacterAsync(id);
                return ServiceResult.HandleServiceCall(apiResponse, 1);
            }
            catch (ApplicationException ex)
            {
                return Results.Json(new { message = ex.Message }, statusCode: 500);
            }
        }

        private static async Task<IResult> GetCharacters(
            string? name, string? status, string? species, string? type, string? gender, int page, IRickAndMortyService service)
        {
            try
            {
                var apiResponse = await service.GetCharactersAsync(name, status, species, type, gender, page);
                return ServiceResult.HandleServiceCall(apiResponse, page);
            }
            catch (ApplicationException ex)
            {
                return Results.Json(new { message = ex.Message }, statusCode: 500);
            }
        }

        private static async Task<IResult> GetLocations(
            string? name, string? type, string? dimension, int page, IRickAndMortyService service)
        {
            try
            {
                var apiResponse = await service.GetLocationsAsync(name, type, dimension, page);
                return ServiceResult.HandleServiceCall(apiResponse, page);
            }
            catch (ApplicationException ex)
            {
                return Results.Json(new { message = ex.Message }, statusCode: 500);
            }
        }

        private static async Task<IResult> GetEpisodes(
            string? name, string? episode, int page, IRickAndMortyService service)
        {
            try
            {
                var apiResponse = await service.GetEpisodesAsync(name, episode, page);
                return ServiceResult.HandleServiceCall(apiResponse, page);
            }
            catch (ApplicationException ex)
            {
                return Results.Json(new { message = ex.Message }, statusCode: 500);
            }
        }
    }
}
