using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using StockSentinel.Api.Data;
using StockSentinel.Api.DTOs.Requests;
using StockSentinel.Api.Interfaces;
using StockSentinel.Api.Models;
using Mapster;
using Microsoft.Extensions.Caching.Distributed;

namespace StockSentinel.Api.Services;

public class StockService(
    ApplicationDbContext context,
    IDistributedCache cache
) : IStockService
{
    public async Task<IEnumerable<Stock>> GetAllStocks()
        => await context.Stocks.ToListAsync();

    public async Task<Stock?> GetByIdAsync(int id)
        => await context.Stocks.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Stock?> GetBySymbolAsync(string symbol)
    {
        string cacheKey = $"stock_{symbol}";
        var cachedStock = await cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedStock))
        {
            return JsonSerializer.Deserialize<Stock>(cachedStock);
        }
        
        var stock = await context.Stocks.FirstOrDefaultAsync(x => x.Symbol == symbol);
        if (stock != null)
        {
            await cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(stock),  new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });
        }
        
        return stock;
    }

    public async Task<Stock?> Update(Stock stock, UpdateStockRequest request)
    {
        request.Adapt(stock);
        
        await context.SaveChangesAsync();
        
        string cacheKey = $"stock_{stock.Symbol}";
        await cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(stock));
        return stock;
    }

    public async Task<Stock> Create(CreateStockRequest request)
    {
        var stock = new Stock
        {
            Symbol = request.Symbol,
            Exchange = request.Exchange,
            Price = request.Price,
            Currency = request.Currency,
            Description = request.Description,
            UpdatedAt = DateTime.UtcNow
        };
        
        context.Stocks.Add(stock);
        await context.SaveChangesAsync();
        return stock;
    }

    public async Task<bool> Delete(int id)
    {
        return await context.Stocks.Where(x => x.Id == id).ExecuteDeleteAsync() > 0;
    }
}