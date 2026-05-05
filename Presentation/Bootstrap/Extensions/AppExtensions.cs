using Serilog;
using UserApi.Infrastructure.Middleware;
using UsuariosApiCompleto02B.Presentation.Middleware;

namespace UserApi.Presentation.Bootstrap.Extensions;

public static class AppExtensions
{
    public static void UseAppMiddlewares(this WebApplication app)
    {
        app.UseMiddleware<ErrorHandlingMiddleware>();
        app.UseMiddleware<ResponseWrapperMiddleware>();
        app.UseSerilogRequestLogging();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseCors("Frontend");

        app.MapControllers();
    }

    public static void UseApplicationStartedLogging(this WebApplication app)
    {
        app.Lifetime.ApplicationStarted.Register(() =>
        {
            var addresses = app.Urls;
            if (addresses.Any())
            {
                Log.Information("API está rodando nos seguintes endereços:");
                foreach (var address in addresses)
                {
                    Log.Information("  -> {Address}", address);
                }
            }
            else
            {
                Log.Warning("Nenhum endereço configurado. A API pode não estar acessível.");
            }
        });
    }
}

