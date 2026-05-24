using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PbxManager.Application.Abstractions;

namespace PbxManager.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/dashboard")]
public sealed class DashboardController(IUnitOfWork unitOfWork) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var activeCalls = await unitOfWork.ActiveCalls.ListAsync(cancellationToken);
        var todayCalls = await unitOfWork.CallRecords.ListAsync(x => x.StartTime >= today, cancellationToken);
        var queues = await unitOfWork.Queues.ListAsync(x => x.IsActive, cancellationToken);

        return Ok(new
        {
            activeCalls = activeCalls.Count,
            dailyCalls = todayCalls.Count,
            successfulCalls = todayCalls.Count(x => x.CallStatus == "Completed"),
            failedCalls = todayCalls.Count(x => x.HangupCause != null && x.HangupCause != "NORMAL_CLEARING"),
            systemStatus = "Online",
            activeQueues = queues.Count
        });
    }
}
