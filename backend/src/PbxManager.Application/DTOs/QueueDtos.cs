namespace PbxManager.Application.DTOs;

public sealed record QueueDto(int Id, string QueueName, string Strategy, int Timeout, int MaxWaitTime, bool IsActive);
public sealed record CreateQueueRequest(string QueueName, string Strategy, int Timeout, int MaxWaitTime);
