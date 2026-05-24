using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PbxManager.Application.Abstractions;
using PbxManager.Application.DTOs;
using PbxManager.Domain.Entities;

namespace PbxManager.Api.Controllers;

[ApiController]
[Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
[Route("api/extensions")]
public sealed class ExtensionsController(IUnitOfWork unitOfWork, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ExtensionDto>>> Get(CancellationToken cancellationToken)
    {
        var extensions = await unitOfWork.Extensions.ListAsync(cancellationToken);
        return Ok(mapper.Map<List<ExtensionDto>>(extensions));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExtensionDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var extension = await unitOfWork.Extensions.GetByIdAsync(id, cancellationToken);
        return extension is null ? NotFound() : Ok(mapper.Map<ExtensionDto>(extension));
    }

    [HttpPost]
    public async Task<ActionResult<ExtensionDto>> Create(CreateExtensionRequest request, CancellationToken cancellationToken)
    {
        if (await unitOfWork.Extensions.FirstOrDefaultAsync(x => x.ExtensionNumber == request.ExtensionNumber, cancellationToken) is not null)
        {
            return Conflict(new { message = "Extension number already exists." });
        }

        var extension = new Extension
        {
            ExtensionNumber = request.ExtensionNumber,
            Password = request.Password,
            DisplayName = request.DisplayName,
            UserId = request.UserId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await unitOfWork.Extensions.AddAsync(extension, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = extension.Id }, mapper.Map<ExtensionDto>(extension));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateExtensionRequest request, CancellationToken cancellationToken)
    {
        var extension = await unitOfWork.Extensions.GetByIdAsync(id, cancellationToken);
        if (extension is null)
        {
            return NotFound();
        }

        extension.Password = request.Password;
        extension.DisplayName = request.DisplayName;
        extension.UserId = request.UserId;
        extension.IsActive = request.IsActive;
        unitOfWork.Extensions.Update(extension);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var extension = await unitOfWork.Extensions.GetByIdAsync(id, cancellationToken);
        if (extension is null)
        {
            return NotFound();
        }

        unitOfWork.Extensions.Remove(extension);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
