using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PbxManager.Application.Abstractions;
using PbxManager.Application.DTOs;

namespace PbxManager.Api.Controllers;

[ApiController]
[Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
[Route("api/cdr")]
public sealed class CdrController(IUnitOfWork unitOfWork, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CallRecordDto>>> Get([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? extension, CancellationToken cancellationToken)
    {
        var records = await unitOfWork.CallRecords.ListAsync(x =>
            (!from.HasValue || x.StartTime >= from.Value) &&
            (!to.HasValue || x.StartTime <= to.Value) &&
            (extension == null || x.Caller == extension || x.Callee == extension), cancellationToken);

        return Ok(mapper.Map<List<CallRecordDto>>(records.OrderByDescending(x => x.StartTime)));
    }
}
