namespace StockSentinel.Api.DTOs.Requests;

public record UpdateStockRequest(
    string? Symbol = null,
    string? Exchange = null,
    decimal? Price = null,
    string? Currency = null,
    string? Description = null
);