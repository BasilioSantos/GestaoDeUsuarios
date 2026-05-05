using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;
using UsuariosApiCompleto02B.Domain.Entities;
using UsuariosApiCompleto02B.Domain.Interfaces;

namespace UsuariosApiCompleto02B.Presentation.Filters
{
public class AuditoriaFilter : IAsyncActionFilter
{
    private readonly IAuditoriaService _auditoriaService;

    public AuditoriaFilter(IAuditoriaService auditoriaService)
    {
        _auditoriaService = auditoriaService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        //futura implementção de autenticação JWT, por enquanto, o usuário é "anonimo"
        var usuario = context.HttpContext.User?.Identity?.Name ?? "anonimo"; 

        var request = context.HttpContext.Request;
        var acao = $"{request.Method} {request.Path}";

        var executedContext = await next();

        var statusCode = context.HttpContext.Response.StatusCode;

        var log = new AuditoriaLog
        {
            Usuario = usuario,
            Acao = acao,
            DataHora = DateTime.UtcNow,
            StatusCode = statusCode
        };

        await _auditoriaService.RegistrarAsync(log);
    }
}
}