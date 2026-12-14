using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;

namespace KortexHub.Domain.Entities;

public class Usuario
{
    public const short MaxFalhasLogin = 5;
    public static readonly TimeSpan DuracaoBloqueio = TimeSpan.FromMinutes(15);

    /// <summary>Valor de nivel_permissao dado a quem é promovido a ADM (ck_usuarios_sti exige um valor).</summary>
    public const string NivelPermissaoPadrao = "GERAL";

    private Usuario() { } // EF Core

    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Sobrenome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public DateTime? EmailVerificadoEm { get; private set; }
    public StatusUsuario Status { get; private set; }
    public TipoUsuario TipoUsuario { get; private set; }
    public string? NivelPermissao { get; private set; }
    public short FalhasLogin { get; private set; }
    public DateTime? BloqueadoAte { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime AtualizadoEm { get; private set; }

    public bool EstaAtivo => Status == StatusUsuario.Ativo;
    public bool EhAdmin => TipoUsuario == TipoUsuario.Admin;
    public bool EmailVerificado => EmailVerificadoEm.HasValue;

    /// <summary>Cadastro pelo app: sempre perfil COMUM (RN41).</summary>
    public static Usuario Criar(string nome, string sobrenome, string email, string senhaHash, DateTime agoraUtc)
    {
        ValidarNome(nome, sobrenome);

        if (string.IsNullOrWhiteSpace(senhaHash))
        {
            throw new ValidacaoException("O hash da senha é obrigatório.");
        }

        return new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = nome.Trim(),
            Sobrenome = sobrenome.Trim(),
            Email = NormalizarEmail(email),
            SenhaHash = senhaHash,
            Status = StatusUsuario.Ativo,
            TipoUsuario = TipoUsuario.Comum,
            CriadoEm = agoraUtc,
            AtualizadoEm = agoraUtc
        };
    }

    /// <summary>RF01: atualiza nome e sobrenome (UC04).</summary>
    public void AlterarNome(string nome, string sobrenome, DateTime agoraUtc)
    {
        ValidarNome(nome, sobrenome);

        Nome = nome.Trim();
        Sobrenome = sobrenome.Trim();
        AtualizadoEm = agoraUtc;
    }

    private static void ValidarNome(string nome, string sobrenome)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(sobrenome))
        {
            throw new ValidacaoException("Nome e sobrenome são obrigatórios.");
        }
    }

    /// <summary>E-mail sem espaços e em minúsculas (RN01).</summary>
    public static string NormalizarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidacaoException("O e-mail é obrigatório.");
        }

        return email.Trim().ToLowerInvariant();
    }

    public bool EstaBloqueado(DateTime agoraUtc) => BloqueadoAte.HasValue && BloqueadoAte.Value > agoraUtc;

    /// <summary>RN35: 5 senhas erradas seguidas bloqueiam o login por 15 minutos.</summary>
    public void RegistrarFalhaLogin(DateTime agoraUtc)
    {
        // Um bloqueio vencido não conta mais: recomeça a contagem.
        if (BloqueadoAte.HasValue && BloqueadoAte.Value <= agoraUtc)
        {
            FalhasLogin = 0;
            BloqueadoAte = null;
        }

        if (FalhasLogin < short.MaxValue)
        {
            FalhasLogin++;
        }

        if (FalhasLogin >= MaxFalhasLogin)
        {
            BloqueadoAte = agoraUtc.Add(DuracaoBloqueio);
        }

        AtualizadoEm = agoraUtc;
    }

    /// <summary>
    /// Zera as falhas e, se a conta estava desativada, reativa: a desativação é
    /// reversível (RN34) e entrar com a senha certa é a forma de desfazê-la.
    /// </summary>
    /// <returns>true se algo mudou e precisa ser gravado.</returns>
    public bool RegistrarLoginBemSucedido(DateTime agoraUtc)
    {
        var mudou = FalhasLogin > 0 || BloqueadoAte.HasValue || !EstaAtivo;

        FalhasLogin = 0;
        BloqueadoAte = null;
        Status = StatusUsuario.Ativo;

        if (mudou)
        {
            AtualizadoEm = agoraUtc;
        }

        return mudou;
    }

    /// <summary>Troca o hash da senha e libera um eventual bloqueio de login.</summary>
    public void DefinirSenha(string novoHash, DateTime agoraUtc)
    {
        if (string.IsNullOrWhiteSpace(novoHash))
        {
            throw new ValidacaoException("O hash da senha é obrigatório.");
        }

        SenhaHash = novoHash;
        FalhasLogin = 0;
        BloqueadoAte = null;
        AtualizadoEm = agoraUtc;
    }

    /// <summary>O novo e-mail já foi confirmado pelo código enviado a ele (RN05).</summary>
    public void AlterarEmail(string novoEmail, DateTime agoraUtc)
    {
        Email = NormalizarEmail(novoEmail);
        EmailVerificadoEm = agoraUtc;
        AtualizadoEm = agoraUtc;
    }

    public void ConfirmarEmail(DateTime agoraUtc)
    {
        if (EmailVerificado)
        {
            throw new ConflitoException("O e-mail já está confirmado.");
        }

        EmailVerificadoEm = agoraUtc;
        AtualizadoEm = agoraUtc;
    }

    public void Desativar(DateTime agoraUtc)
    {
        if (!EstaAtivo)
        {
            throw new ConflitoException("A conta já está desativada.");
        }

        Status = StatusUsuario.Inativo;
        AtualizadoEm = agoraUtc;
    }

    public void PromoverAAdmin(DateTime agoraUtc)
    {
        if (EhAdmin)
        {
            throw new ConflitoException("Esta conta já é ADM.");
        }

        if (!EstaAtivo)
        {
            throw new RegraNegocioException("Não é possível promover uma conta desativada.");
        }

        TipoUsuario = TipoUsuario.Admin;
        NivelPermissao = NivelPermissaoPadrao;
        AtualizadoEm = agoraUtc;
    }

    public void RemoverAdmin(DateTime agoraUtc)
    {
        if (!EhAdmin)
        {
            throw new ConflitoException("Esta conta não é ADM.");
        }

        TipoUsuario = TipoUsuario.Comum;
        NivelPermissao = null;
        AtualizadoEm = agoraUtc;
    }
}
