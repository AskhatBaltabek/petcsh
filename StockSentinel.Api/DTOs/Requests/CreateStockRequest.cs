namespace StockSentinel.Api.DTOs.Requests;

public record CreateStockRequest(
    string Symbol,
    string Exchange,
    decimal Price,
    string Currency,
    string Description
);