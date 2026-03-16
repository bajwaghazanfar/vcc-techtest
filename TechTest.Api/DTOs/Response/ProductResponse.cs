namespace TechTest.Api.DTOs.Response;

public record ProductResponse(Guid Id, string Name, decimal Price, DateTime LastUpdated);