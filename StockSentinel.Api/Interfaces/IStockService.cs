using StockSentinel.Api.DTOs.Requests;
using StockSentinel.Api.Models;

namespace StockSentinel.Api.Interfaces;

public interface IStockService
{
    Task<IEnumerable<Stock>> GetAllStocks();
    Task<Stock?> GetByIdAsync(int id);
    Task<Stock?> GetBySymbolAsync(string symbol);
    Task<Stock?> Update(Stock stock, UpdateStockRequest request);
    Task<Stock> Create(CreateStockRequest request);
    Task<bool> Delete(int id);
}