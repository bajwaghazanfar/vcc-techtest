namespace TechTest.Api.DTOs.Response
{
    public record UpdateProductPriceResponse(Guid Id, string Name, decimal NewPrice, DateTime LastUpdated);
}