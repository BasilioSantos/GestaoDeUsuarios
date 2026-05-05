using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using UserApi.Application.DTOs;
using UserApi.Application.Interfaces.Services;

namespace UserApi.Presentation.Controllers;

[ApiController]
[Route("api/v1/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Criar(CreateUsuarioDto dto)
        => Ok(await _service.CriarAsync(dto));

    [HttpGet]
    public async Task<IActionResult> Listar()
        => Ok(await _service.ListarAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Buscar(Guid id)
        => Ok(await _service.BuscarAsync(id));

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(Guid id, UpdateUsuarioDto dto)
        => Ok(await _service.AtualizarAsync(id, dto));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DesativarAsync(id);
        return NoContent();
    }
}

