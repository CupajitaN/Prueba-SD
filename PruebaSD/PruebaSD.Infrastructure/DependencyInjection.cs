using Microsoft.Extensions.DependencyInjection;
using PruebaSD.Application.Interfaces;
using PruebaSD.Application.Services;
using PruebaSD.Infrastructure.Data;
using PruebaSD.Infrastructure.Data.Abstractions;
using PruebaSD.Infrastructure.Repositories;

namespace PruebaSD.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<IDbConnectionFactory>(_ => new SqlConnectionFactory(connectionString));
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        return services;
    }
}