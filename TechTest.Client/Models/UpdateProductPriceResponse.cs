namespace TechTest.Client.Models;

public record UpdateProductPriceResponse(Guid Id, string Name, decimal NewPrice, DateTime LastUpdated);