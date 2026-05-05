using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UsuariosApiCompleto02B.Domain.Entities;

namespace UsuariosApiCompleto02B.Domain.Interfaces
{
    public interface IAuditoriaService
    {
        Task RegistrarAsync(AuditoriaLog log);
    }
}