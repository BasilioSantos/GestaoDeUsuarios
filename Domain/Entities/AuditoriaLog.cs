using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UsuariosApiCompleto02B.Domain.Entities
{
public class AuditoriaLog
{
    public string? Usuario { get; set; }
    public string? Acao { get; set; }
    public DateTime DataHora { get; set; }
    public int StatusCode { get; set; }
}
}