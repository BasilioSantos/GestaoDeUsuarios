using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UsuariosApiCompleto02B.Presentation.common
{
public class ApiResponse<T>
{
    public T? Dados_Resposta { get; set; }
    public string? Timestamp_Resposta { get; set; }
    public string? Tempo_Da_Resposta { get; set; }
}
}