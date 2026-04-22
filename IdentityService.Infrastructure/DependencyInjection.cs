using IdentityService.Application.Interfaces;
using IdentityService.Infrastructure.Features.Authenticate;
using IdentityService.Infrastructure.Persistance;
using IdentityService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityService.Infrastructure;

public static class DependencyInjection
{
    // The 'this' keyword tells C# this method extends IServiceCollection
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 1. Bind the JwtSettings from appsettings.json using the Options Pattern
        // Bind the JwtSettings section to the options instance so properties are populated.
        // Use the Action<TOptions> overload with Bind(...) to avoid requiring extra packages.
        services.Configure<JwtSettings>(options => configuration.GetSection("JwtSettings").Bind(options));

        // 2. Register the Services
        services.AddScoped<IUserRepository, UserRepository>();

        // Bcrypt has no internal state, so Singleton is highly efficient here
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        // JwtTokenGenerator only relies on injected settings, so it can also be Singleton
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        // Note: Your IdentityDbContext registration (services.AddDbContext...) 
        // should also be moved inside this method!
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        // Register Entity Framework Core DbContext
        services.AddDbContext<IdentityDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}