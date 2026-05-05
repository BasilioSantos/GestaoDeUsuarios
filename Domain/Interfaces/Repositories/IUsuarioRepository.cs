using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserApi.Domain.Entities;

namespace UserApi.Domain.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario> AddAsync(Usuario user);
    Task<Usuario?> GetByIdAsync(Guid id);
    Task<IEnumerable<Usuario>> GetAllAsync();
    Task<Usuario?> GetByEmailAsync(string email);
    Task<Usuario> UpdateAsync(Usuario user);
}

