using Microsoft.EntityFrameworkCore;
using Serilog;
using UserApi.Application.Interfaces.Services;
using UserApi.Application.Services;
using UserApi.Domain.Interfaces.Repositories;
using UserApi.Infrastructure.Data;
using UserApi.Infrastructure.Repositories;
using UsuariosApiCompleto02B.Domain.Interfaces;
using UsuariosApiCompleto02B.Infrastructure.Services;
using UsuariosApiCompleto02B.Presentation.Filters;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Text.Json.Serialization;
using UsuariosApiCompleto02B.Presentation.common;

namespace UserApi.Presentation.Bootstrap.Extensions;

public static class BuilderExtensions
{
    public static void AddLoggingConfig(this WebApplicationBuilder builder)
    {
        Log.Logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        builder.Host.UseSerilog();
    }

    public static void AddDatabase(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));
    }

    public static void AddDependencies(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        builder.Services.AddScoped<IUsuarioService, UsuarioService>();
        builder.Services.AddScoped<IAuditoriaService, AuditoriaService>();
        builder.Services.AddScoped<AuditoriaFilter>();
    }

    public static void AddApiConfig(this WebApplicationBuilder builder)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = SnakeCaseNamingPolicy.Instance,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = 
            {
                new DateTimeConverter(),
                new DateTimeNullableConverter()
            }
        };

        builder.Services.AddSingleton<JsonSerializerOptions>(jsonOptions);

        builder.Services.AddControllers(options =>
        {            
            options.Filters.Add<AuditoriaFilter>(); 
        }).AddJsonOptions(opts => {
            opts.JsonSerializerOptions.PropertyNamingPolicy = SnakeCaseNamingPolicy.Instance;
            opts.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            opts.JsonSerializerOptions.Converters.Add(new DateTimeConverter());
            opts.JsonSerializerOptions.Converters.Add(new DateTimeNullableConverter());
        });
    /// <summary>
    /// Configura Controllers, CORS e Swagger.
    /// 
    /// Política CORS "Frontend":
    /// - <b>Restritiva (não AllowAnyOrigin)</b> para segurança: previne CSRF/XSS de origens maliciosas.
    /// - Origens específicas: GitHub Pages (prod) + localhost ports comuns (dev: Angular/Vue/React).
    /// - AllowCredentials(): Suporte a autenticação JWT/cookies entre frontend/backend.
    /// - Headers/Methods configuráveis via appsettings: Flexibilidade sem recompilar.
    /// - Development sobrepõe Production: Ports dev diferentes (ex: 4200 Angular).
    /// </summary>
        builder.Services.AddCors(options =>
        {
            var corsConfig = builder.Configuration.GetSection("Cors");
            options.AddPolicy("Frontend", policy =>
                policy.WithOrigins(corsConfig.GetSection("AllowedOrigins").Get<string[]>()!)
                      .WithHeaders(corsConfig.GetSection("AllowedHeaders").Get<string[]>()!)
                      .WithMethods(corsConfig.GetSection("AllowedMethods").Get<string[]>()!)
                      .AllowCredentials());
        });

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
    }
}
