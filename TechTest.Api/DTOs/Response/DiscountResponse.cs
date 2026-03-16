namespace TechTest.Api.DTOs.Response;

public record DiscountResponse(Guid Id, string Name, decimal OriginalPrice, decimal DiscountedPrice);