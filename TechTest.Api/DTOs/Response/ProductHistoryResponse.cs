namespace TechTest.Api.DTOs.Response;

public record PriceHistoryItemResponse(decimal Price, DateTime Date);
public record ProductHistoryResponse(Guid Id, string Name,decimal CurrentPrice , IEnumerable<PriceHistoryItemResponse> PriceHistory);