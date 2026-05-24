using PbxManager.Domain.Entities;

namespace PbxManager.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateAccessToken(User user, string roleName);
    string CreateRefreshToken();
}
