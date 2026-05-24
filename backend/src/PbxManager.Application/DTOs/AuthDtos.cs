namespace PbxManager.Application.DTOs;

public sealed record LoginRequest(string Username, string Password);
public sealed record LoginResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, string Username, string Role);
