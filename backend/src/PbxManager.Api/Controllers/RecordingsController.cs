using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PbxManager.Application.Abstractions;
using PbxManager.Application.DTOs;

namespace PbxManager.Api.Controllers;

[ApiController]
[Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
[Route("api/recordings")]
public sealed class RecordingsController(IUnitOfWork unitOfWork, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RecordingDto>>> Get(CancellationToken cancellationToken)
    {
        var recordings = await unitOfWork.Recordings.ListAsync(cancellationToken);
        return Ok(mapper.Map<List<RecordingDto>>(recordings.OrderByDescending(x => x.CreatedAt)));
    }

    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id, CancellationToken cancellationToken)
    {
        var recording = await unitOfWork.Recordings.GetByIdAsync(id, cancellationToken);
        if (recording is null || !System.IO.File.Exists(recording.FilePath))
        {
            return NotFound();
        }

        return PhysicalFile(recording.FilePath, "audio/wav", recording.FileName);
    }
}
