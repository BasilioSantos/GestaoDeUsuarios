using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using UsuariosApiCompleto02B.Domain.Entities;
using UsuariosApiCompleto02B.Domain.Interfaces;

namespace UsuariosApiCompleto02B.Infrastructure.Services
{

public class AuditoriaService : IAuditoriaService
{
    private readonly ILogger<AuditoriaService> _logger;

    public AuditoriaService(ILogger<AuditoriaService> logger)
    {
        _logger = logger;
    }

    public Task RegistrarAsync(AuditoriaLog log)
    {
        _logger.LogInformation(
            "Auditoria: Usuario={Usuario} | Acao={Acao} | StatusCode={StatusCode} | Data={DataHora}",
            log.Usuario,
            log.Acao,
            log.StatusCode,
            log.DataHora
        );

        return Task.CompletedTask;
    }
}
}