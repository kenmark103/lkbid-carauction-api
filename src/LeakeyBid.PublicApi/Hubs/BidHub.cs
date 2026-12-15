using Microsoft.AspNetCore.SignalR;

public sealed class BidHub : Hub
{
    public Task JoinLot(Guid lotId) => Groups.AddToGroupAsync(Context.ConnectionId, $"lot:{lotId}");
}
