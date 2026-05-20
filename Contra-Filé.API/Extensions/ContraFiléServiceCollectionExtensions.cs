using Contra_Filé.Application.Repositories;
using Contra_Filé.Application.Services;
using Contra_Filé.Infrastructure.Persistence;
using Contra_Filé.Infrastructure.Persistence.Repositories;

namespace Contra_Filé.Extensions;

using System.Reflection;
using Contra_Filé.API.Exceptions;
using Contra_Filé.Application.Repositories;
using Contra_Filé.Application.Services;
using Contra_Filé.Infrastructure.Persistence;
using Contra_Filé.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

/// <summary>
/// Extensões de DI para manter o Program.cs enxuto.
/// </summary>
public static class ContraFiléServiceCollectionExtensions
{
    /// <summary>Registra o DbContext com MySQL.</summary>
    public static IServiceCollection AddContraFiléDbContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("ContraFiléMySQL")
            ?? throw new InvalidOperationException(
                "Connection string 'ContraFiléMySQL' não encontrada.");

        services.AddDbContext<ContraFiléContext>(opt =>
            opt.UseMySql(cs, ServerVersion.AutoDetect(cs)));

        return services;
    }

    /// <summary>Repositório genérico + serviços de aplicação.</summary>
    public static IServiceCollection AddContraFiléServices(this IServiceCollection services)
    {
        // Repositório genérico — cobre todas as entidades
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Serviços de aplicação
        services.AddScoped<IPedidoService, PedidoService>();
        services.AddScoped<IMesaService,   MesaService>();
        services.AddScoped<IPratoService,  PratoService>();

        return services;
    }

    /// <summary>Swagger/OpenAPI com XML comments.</summary>
    public static IServiceCollection AddContraFiléSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title       = "Contra-Filé API",
                Version     = "v1",
                Description = "API REST para gerenciamento de restaurante: mesas, pedidos e cardápio.",
                Contact     = new OpenApiContact
                {
                    Name = "Equipe Contra-Filé",
                    Email = "contato@contrafile.example.com"
                }
            });

            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
        });

        return services;
    }
}