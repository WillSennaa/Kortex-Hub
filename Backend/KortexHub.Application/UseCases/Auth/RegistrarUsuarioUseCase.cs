using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class RegistrarUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly TimeProvider _relogio;

    public RegistrarUsuarioUseCase(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _relogio = relogio;
    }

    public async Task<UsuarioDto> ExecutarAsync(
        RegistrarUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = Usuario.NormalizarEmail(request.Email);

        // RN01. Se dois cadastros iguais chegarem juntos, o índice único do banco
        // barra o segundo e o handler global responde 409.
        if (await _usuarioRepository.ExisteEmailAsync(email, cancellationToken))
        {
            throw new ConflitoException("Já existe um usuário cadastrado com este e-mail.");
        }

        var usuario = Usuario.Criar(
            request.Nome,
            request.Sobrenome,
            email,
            _passwordHasher.GerarHash(request.Senha),
            _relogio.GetUtcNow().UtcDateTime);

        await _usuarioRepository.AdicionarAsync(usuario, cancellationToken);
        return UsuarioDto.De(usuario);
    }
}
