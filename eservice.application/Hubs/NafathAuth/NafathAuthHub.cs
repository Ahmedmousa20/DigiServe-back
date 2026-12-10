using core.Extensions;
using Microsoft.AspNetCore.SignalR;

namespace services.Hubs.NafathAuth;

public sealed class NafathAuthHub : Hub<INafathAuthHub>
{
    public override async Task OnConnectedAsync()
    {
        Console.WriteLine("User Connected....");
        await base.OnConnectedAsync();
    }

    public static string GetGroupName(string transactionId) => $"nafath-{transactionId}";

    public async Task JoinTransaction(string transactionId)
    {
        if (!transactionId.HasValue())
            return;

        Console.WriteLine($"{transactionId} Joined");
        await Groups.AddToGroupAsync(Context.ConnectionId, GetGroupName(transactionId));
    }

    public async Task LeaveTransaction(string transactionId)
    {
        if (!transactionId.HasValue())
            return;

        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetGroupName(transactionId));
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine("User Disconnected....");
        await base.OnDisconnectedAsync(exception);
    }
}
