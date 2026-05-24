using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using PbxManager.Application.Abstractions;
using PbxManager.Infrastructure.Auth;
using PbxManager.Infrastructure.FreeSwitch;

namespace PbxManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.Configure<FreeSwitchOptions>(configuration.GetSection("FreeSwitch"));
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IFreeSwitchCommandService, FreeSwitchCommandService>();
        services.AddSingleton<IHostedService>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<FreeSwitchOptions>>().Value;
            return options.Enabled
                ? provider.GetRequiredService<FreeSwitchEslWorker>()
                : new DisabledHostedService();
        });
        services.AddSingleton<FreeSwitchEslWorker>();
        return services;
    }
}
