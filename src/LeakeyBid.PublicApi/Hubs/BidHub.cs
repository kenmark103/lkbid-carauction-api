using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

[Authorize]
public sealed class BidHub : Hub
{
    public Task JoinLot(Guid lotId) => Groups.AddToGroupAsync(Context.ConnectionId, $"lot:{lotId}");
}
