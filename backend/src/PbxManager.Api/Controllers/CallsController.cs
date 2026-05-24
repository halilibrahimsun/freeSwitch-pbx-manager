using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PbxManager.Application.Abstractions;
using PbxManager.Application.DTOs;

namespace PbxManager.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/calls")]
public sealed class CallsController(IUnitOfWork unitOfWork, IMapper mapper, IFreeSwitchCommandService freeSwitch) : ControllerBase
{
    [HttpGet("active")]
    public async Task<ActionResult<IReadOnlyList<ActiveCallDto>>> Active(CancellationToken cancellationToken)
    {
        var calls = await unitOfWork.ActiveCalls.ListAsync(cancellationToken);
        return Ok(mapper.Map<List<ActiveCallDto>>(calls));
    }

    [HttpPost("originate")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> Originate(OriginateCallRequest request, CancellationToken cancellationToken)
    {
        await freeSwitch.OriginateAsync(request.Caller, request.Callee, cancellationToken);
        return Accepted();
    }

    [HttpPost("{uuid}/hangup")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> Hangup(string uuid, CancellationToken cancellationToken)
    {
        await freeSwitch.HangupAsync(uuid, cancellationToken);
        return Accepted();
    }

    [HttpPost("{uuid}/answer")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor,Agent")]
    public async Task<IActionResult> Answer(string uuid, CancellationToken cancellationToken)
    {
        await freeSwitch.AnswerAsync(uuid, cancellationToken);
        return Accepted();
    }

    [HttpPost("{uuid}/transfer")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> Transfer(string uuid, TransferCallRequest request, CancellationToken cancellationToken)
    {
        await freeSwitch.TransferAsync(uuid, request.Destination, cancellationToken);
        return Accepted();
    }
}
