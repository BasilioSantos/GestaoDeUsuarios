using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserApi.Application.DTOs;
using UserApi.Domain.Entities;

namespace UserApi.Application.Interfaces.Services;

public interface IUsuarioService
{
    Task<Usuario> CriarAsync(CreateUsuarioDto dto);
    Task<IEnumerable<Usuario>> ListarAsync();
    Task<Usuario?> BuscarAsync(Guid id);
    Task<Usuario> AtualizarAsync(Guid id, UpdateUsuarioDto dto);
    Task DesativarAsync(Guid id);
}

