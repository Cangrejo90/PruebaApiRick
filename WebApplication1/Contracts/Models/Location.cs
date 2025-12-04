namespace WebApplication1.Contracts.Models
{
    public record LocationApiResponse(ApiInfo Info, List<Location> Results);
    public record Location(long Id, string Name, string Type, string Dimension, List<string> Residents, string Url);
}
