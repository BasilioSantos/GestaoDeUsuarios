using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UsuariosApiCompleto02B.Presentation.Middleware
{
using System.Diagnostics;
using System.Text;
using System.Text.Json;
  using UsuariosApiCompleto02B.Presentation.common;

public class ResponseWrapperMiddleware
{
    private readonly RequestDelegate _next;
    private readonly JsonSerializerOptions _options;

public ResponseWrapperMiddleware(RequestDelegate next, JsonSerializerOptions options)
    {
        _next = next;
        _options = options;
    }

    public async Task Invoke(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/favicon") ||
            context.Request.Path.StartsWithSegments("/index.html"))
        {
            await _next(context);
            return;
        }
        var stopwatch = Stopwatch.StartNew();

        var originalBodyStream = context.Response.Body;

        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        stopwatch.Stop();

        responseBody.Seek(0, SeekOrigin.Begin);
        var responseText = await new StreamReader(responseBody).ReadToEndAsync();

        if (!context.Response.ContentType?.Contains("application/json") ?? true)
        {
            context.Response.Body = originalBodyStream;
            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
            return;
        }

        object? originalData;

        try
        {
        originalData = JsonSerializer.Deserialize<object>(responseText, _options);
        }
        catch
        {
            originalData = responseText;
        }

        var response = new ApiResponse<object>
        {
            Dados_Resposta = originalData,
            Timestamp_Resposta = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
            Tempo_Da_Resposta = $"{stopwatch.ElapsedMilliseconds} ms"
        };

        var jsonResponse = JsonSerializer.Serialize(response, _options);

        context.Response.Body = originalBodyStream;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(jsonResponse);
    }
}
}