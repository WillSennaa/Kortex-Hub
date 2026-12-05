using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class RegistrarUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegistrarUsuarioUseCase(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<UsuarioDto> ExecutarAsync(
        RegistrarUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        var emailNormalizado = request.Email.Trim().ToLowerInvariant();

        if (await _usuarioRepository.ExisteEmailAsync(emailNormalizado, cancellationToken))
        {
            throw new InvalidOperationException("Já existe um usuário cadastrado com este e-mail.");
        }

        var agoraUtc = DateTime.UtcNow;

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome.Trim(),
            Sobrenome = request.Sobrenome.Trim(),
            Email = emailNormalizado,
            SenhaHash = _passwordHasher.GerarHash(request.Senha),
            EmailVerificadoEm = null,
            Status = "ATIVO",
            TipoUsuario = "COMUM",
            NivelPermissao = null,
            FalhasLogin = 0,
            BloqueadoAte = null,
            CriadoEm = agoraUtc,
            AtualizadoEm = agoraUtc
        };

        await _usuarioRepository.AdicionarAsync(usuario, cancellationToken);

        return new UsuarioDto(
            usuario.Id,
            usuario.Nome,
            usuario.Sobrenome,
            usuario.Email,
            usuario.Status,
            usuario.TipoUsuario
        );
    }
}