namespace PbxManager.Application.DTOs;

public sealed record ExtensionDto(int Id, string ExtensionNumber, string DisplayName, int? UserId, bool IsActive, DateTime CreatedAt);
public sealed record CreateExtensionRequest(string ExtensionNumber, string Password, string DisplayName, int? UserId);
public sealed record UpdateExtensionRequest(string Password, string DisplayName, int? UserId, bool IsActive);
