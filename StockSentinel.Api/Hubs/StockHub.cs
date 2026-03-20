using Microsoft.AspNetCore.SignalR;

namespace StockSentinel.Api.Hubs;

public class StockHub: Hub
{
    public async Task JoinStockGroup(string symbol)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, symbol);
        await Clients.Caller.SendAsync("ReceiveMessage", $"You have subscribed to update stock {symbol}");
    }

    public async Task LeaveStockGroup(string symbol)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, symbol);
    }
}