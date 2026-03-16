namespace TechTest.Api.DTOs;

public record ProductResponse(Guid Id, string Name, decimal Price, DateTime LastUpdated);