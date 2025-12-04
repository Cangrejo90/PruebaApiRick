using System.Collections;

namespace WebApplication1.Service
{
    public static class ServiceResult
    {
        public static IResult HandleServiceCall<T>(T? apiResponse, int page) where T : class
        {
            if (page < 1)
            {
                return Results.BadRequest(new { message = "El número de página debe ser 1 o superior." });
            }
            var resultsProperty = apiResponse?.GetType().GetProperty("Results");
            var resultsList = resultsProperty?.GetValue(apiResponse) as IList;

            if (apiResponse == null || resultsList?.Count == 0)
            {
                return Results.NotFound(new { message = $"No se encontraron resultados." });
            }

            return Results.Ok(apiResponse);
        }
    }
}
