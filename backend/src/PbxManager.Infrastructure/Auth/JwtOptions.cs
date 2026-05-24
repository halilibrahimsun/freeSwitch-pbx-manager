namespace PbxManager.Infrastructure.Auth;

public sealed class JwtOptions
{
    public string Issuer { get; set; } = "PbxManager";
    public string Audience { get; set; } = "PbxManager";
    public string Secret { get; set; } = "CHANGE_ME_TO_A_32_CHAR_MINIMUM_SECRET";
    public int AccessTokenMinutes { get; set; } = 60;
}
