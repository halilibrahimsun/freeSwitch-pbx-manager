using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PbxManager.Application.Abstractions;
using PbxManager.Application.DTOs;
using Queue = PbxManager.Domain.Entities.Queue;

namespace PbxManager.Api.Controllers;

[ApiController]
[Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
[Route("api/queues")]
public sealed class QueuesController(IUnitOfWork unitOfWork, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<QueueDto>>> Get(CancellationToken cancellationToken)
    {
        var queues = await unitOfWork.Queues.ListAsync(cancellationToken);
        return Ok(mapper.Map<List<QueueDto>>(queues));
    }

    [HttpPost]
    public async Task<ActionResult<QueueDto>> Create(CreateQueueRequest request, CancellationToken cancellationToken)
    {
        var queue = new Queue
        {
            QueueName = request.QueueName,
            Strategy = request.Strategy,
            Timeout = request.Timeout,
            MaxWaitTime = request.MaxWaitTime,
            IsActive = true
        };

        await unitOfWork.Queues.AddAsync(queue, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Ok(mapper.Map<QueueDto>(queue));
    }
}
