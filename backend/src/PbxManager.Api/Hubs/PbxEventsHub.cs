using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PbxManager.Api.Hubs;

[Authorize]
public sealed class PbxEventsHub : Hub
{
}
