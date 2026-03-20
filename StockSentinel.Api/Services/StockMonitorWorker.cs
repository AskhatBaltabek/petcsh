using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using StockSentinel.Api.Data;
using StockSentinel.Api.DTOs.Requests;
using StockSentinel.Api.Hubs;
using StockSentinel.Api.Interfaces;

namespace StockSentinel.Api.Services;

public class StockMonitorWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<StockMonitorWorker> logger,
    IHubContext<StockHub> hubContext
): BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Starting StockMonitorWorker...");

        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("StockMonitorWorker running at: {time}", DateTimeOffset.Now);

            using (var scope = scopeFactory.CreateScope())
            {
                var stockService = scope.ServiceProvider.GetRequiredService<IStockService>();
                var newPrice = (decimal)(180 + Random.Shared.NextDouble() * 20);
                var stockSymbol = "GOGL";
                var stock = await stockService.GetBySymbolAsync(stockSymbol);

                if (stock != null)
                {
                    await stockService.Update(stock, new UpdateStockRequest { Price = newPrice });
                    
                    await hubContext.Clients.Group(stockSymbol).SendAsync("UpdateStockPrice", stock, stoppingToken);
                    
                    logger.LogInformation("{symbol} stock price changed to {price}", stockSymbol, newPrice);
                }
            }
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}