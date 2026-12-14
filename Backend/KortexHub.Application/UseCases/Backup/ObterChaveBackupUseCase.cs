using KortexHub.Application.DTOs.Backup;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Backup;

/// <summary>
/// Entrega a chave de backup ao app do próprio usuário (ADR-11), por exemplo para
/// restaurar o backup num aparelho novo.
/// </summary>
public class ObterChaveBackupUseCase
{
    private readonly IChaveBackupRepository _chaveBackupRepository;
    private readonly IChaveBackupProtector _protector;
    private readonly TimeProvider _relogio;

    public ObterChaveBackupUseCase(
        IChaveBackupRepository chaveBackupRepository,
        IChaveBackupProtector protector,
        TimeProvider relogio)
    {
        _chaveBackupRepository = chaveBackupRepository;
        _protector = protector;
        _relogio = relogio;
    }

    public async Task<ChaveBackupDto> ExecutarAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var registro = await _chaveBackupRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoEncontradoException("O backup ainda não foi ativado para esta conta.");

        var chave = _protector.Desproteger(registro.ChaveCifrada, registro.Versao, usuarioId);

        // Rotação da chave-mestra: quem ainda estava na versão antiga passa para a atual.
        if (registro.Versao != _protector.VersaoAtual)
        {
            registro.Reenvelopar(_protector.Proteger(chave, usuarioId), _protector.VersaoAtual, _relogio.GetUtcNow().UtcDateTime);
            await _chaveBackupRepository.AtualizarAsync(registro, cancellationToken);
        }

        return new ChaveBackupDto(Convert.ToBase64String(chave), registro.CriadoEm, registro.AtualizadoEm);
    }
}
