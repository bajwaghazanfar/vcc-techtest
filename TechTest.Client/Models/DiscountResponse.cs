namespace TechTest.Client.Models;

public record DiscountResponse(Guid Id, string Name, decimal OriginalPrice, decimal DiscountedPrice);