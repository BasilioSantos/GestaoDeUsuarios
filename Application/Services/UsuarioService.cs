using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using UserApi.Application.DTOs;
using UserApi.Application.Interfaces.Services;
using UserApi.Domain.Entities;
using UserApi.Domain.Interfaces.Repositories;

namespace UserApi.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _repo;
    private readonly ILogger<UsuarioService> _logger;

    public UsuarioService(IUsuarioRepository repo, ILogger<UsuarioService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Usuario> CriarAsync(CreateUsuarioDto dto)
    {
        _logger.LogInformation("Criando usuário {Email}", dto.Email);

        var existente = await _repo.GetByEmailAsync(dto.Email);
        if (existente != null)
            throw new Exception("Email já cadastrado");

        var user = new Usuario
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Cargo = dto.Cargo,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha)
        };

        return await _repo.AddAsync(user);
    }

    public async Task<IEnumerable<Usuario>> ListarAsync()
        => await _repo.GetAllAsync();

    public async Task<Usuario?> BuscarAsync(Guid id)
        => await _repo.GetByIdAsync(id);

    public async Task<Usuario> AtualizarAsync(Guid id, UpdateUsuarioDto dto)
    {
        var user = await _repo.GetByIdAsync(id) ?? throw new Exception("Não encontrado");

        user.Nome = dto.Nome ?? user.Nome;
        user.Cargo = dto.Cargo ?? user.Cargo;
        user.AtualizadoEm = DateTime.Now;

        return await _repo.UpdateAsync(user);
    }

    public async Task DesativarAsync(Guid id)
    {
        var user = await _repo.GetByIdAsync(id) ?? throw new Exception("Não encontrado");
        user.Ativo = false;
        await _repo.UpdateAsync(user);
    }
}

