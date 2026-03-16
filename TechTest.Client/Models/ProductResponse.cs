namespace TechTest.Client.Models;

public record ProductResponse(Guid Id, string Name, decimal Price, DateTime LastUpdated);