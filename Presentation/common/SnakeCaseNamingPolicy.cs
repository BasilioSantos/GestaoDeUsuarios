using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace UsuariosApiCompleto02B.Presentation.common;

public class SnakeCaseNamingPolicy : JsonNamingPolicy
{
    public static SnakeCaseNamingPolicy Instance { get; } = new SnakeCaseNamingPolicy();

    public override string ConvertName(string name) 
    {
        return Regex.Replace(
            Regex.Replace(name, @"([a-z0-9])([A-Z])", "$1_$2"),
            @"([A-Z]+)([A-Z][a-z])", "$1_$2"
        ).ToLowerInvariant();
    }
}
