using KortexHub.Application.DTOs.Backup;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Backup;

/// <summary>
/// ADR-11: na primeira ativação, a API gera a chave AES-256 do usuário, guarda cifrada
/// pela chave-mestra e devolve a chave ao app. Se já existir, devolve a mesma chave:
/// gerar outra deixaria os backups antigos impossíveis de abrir.
/// </summary>
public class AtivarBackupUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IChaveBackupRepository _chaveBackupRepository;
    private readonly IChaveBackupProtector _protector;
    private readonly ObterChaveBackupUseCase _obterChaveBackup;
    private readonly TimeProvider _relogio;

    public AtivarBackupUseCase(
        IUsuarioRepository usuarioRepository,
        IChaveBackupRepository chaveBackupRepository,
        IChaveBackupProtector protector,
        ObterChaveBackupUseCase obterChaveBackup,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _chaveBackupRepository = chaveBackupRepository;
        _protector = protector;
        _obterChaveBackup = obterChaveBackup;
        _relogio = relogio;
    }

    public async Task<ChaveBackupDto> ExecutarAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        if (await _chaveBackupRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken) is not null)
        {
            return await _obterChaveBackup.ExecutarAsync(usuarioId, cancellationToken);
        }

        _ = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Sessão inválida.");

        var chave = _protector.GerarChave();
        var registro = ChaveBackup.Criar(
            usuarioId,
            _protector.Proteger(chave, usuarioId),
            _protector.VersaoAtual,
            _relogio.GetUtcNow().UtcDateTime);

        await _chaveBackupRepository.AdicionarAsync(registro, cancellationToken);

        return new ChaveBackupDto(Convert.ToBase64String(chave), registro.CriadoEm, registro.AtualizadoEm);
    }
}
