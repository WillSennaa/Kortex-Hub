using KortexHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Infrastructure.Data;

public class KortexDbContext : DbContext
{
    public KortexDbContext(DbContextOptions<KortexDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<CodigoVerificacao> CodigosVerificacao => Set<CodigoVerificacao>();
    public DbSet<ChaveBackup> ChavesBackup => Set<ChaveBackup>();
    public DbSet<NotificacaoSistema> NotificacoesSistema => Set<NotificacaoSistema>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("kortex");

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuarios");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Sobrenome).HasColumnName("sobrenome").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
            entity.Property(e => e.SenhaHash).HasColumnName("senha_hash").HasMaxLength(255).IsRequired();
            entity.Property(e => e.EmailVerificadoEm).HasColumnName("email_verificado_em");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(e => e.TipoUsuario).HasColumnName("tipo_usuario").HasMaxLength(20).IsRequired();
            entity.Property(e => e.NivelPermissao).HasColumnName("nivel_permissao").HasMaxLength(50);
            entity.Property(e => e.FalhasLogin).HasColumnName("falhas_login").IsRequired();
            entity.Property(e => e.BloqueadoAte).HasColumnName("bloqueado_ate");
            entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
            entity.Property(e => e.AtualizadoEm).HasColumnName("atualizado_em").IsRequired();
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
            entity.Property(e => e.TokenHash).HasColumnName("token_hash").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Dispositivo).HasColumnName("dispositivo").HasMaxLength(100);
            entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
            entity.Property(e => e.ExpiraEm).HasColumnName("expira_em").IsRequired();
            entity.Property(e => e.RevogadoEm).HasColumnName("revogado_em");
            entity.Property(e => e.SubstituidoPor).HasColumnName("substituido_por");
        });

        modelBuilder.Entity<CodigoVerificacao>(entity =>
        {
            entity.ToTable("codigos_verificacao");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
            entity.Property(e => e.Finalidade).HasColumnName("finalidade").HasMaxLength(30).IsRequired();
            entity.Property(e => e.CodigoHash).HasColumnName("codigo_hash").HasMaxLength(255).IsRequired();
            entity.Property(e => e.NovoEmail).HasColumnName("novo_email").HasMaxLength(150);
            entity.Property(e => e.Tentativas).HasColumnName("tentativas").IsRequired();
            entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
            entity.Property(e => e.ExpiraEm).HasColumnName("expira_em").IsRequired();
            entity.Property(e => e.UsadoEm).HasColumnName("usado_em");
        });

        modelBuilder.Entity<ChaveBackup>(entity =>
        {
            entity.ToTable("chaves_backup");
            entity.HasKey(e => e.UsuarioId);
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
            entity.Property(e => e.ChaveCifrada).HasColumnName("chave_cifrada").IsRequired();
            entity.Property(e => e.Versao).HasColumnName("versao").IsRequired();
            entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
            entity.Property(e => e.AtualizadoEm).HasColumnName("atualizado_em").IsRequired();
        });

        modelBuilder.Entity<NotificacaoSistema>(entity =>
        {
            entity.ToTable("notificacoes_sistema");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.Titulo).HasColumnName("titulo").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Conteudo).HasColumnName("conteudo").IsRequired();
            entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
            entity.Property(e => e.ExpiraEm).HasColumnName("expira_em");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.ToTable("feedbacks");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.Tipo).HasColumnName("tipo").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Mensagem).HasColumnName("mensagem").IsRequired();
            entity.Property(e => e.Resposta).HasColumnName("resposta");
            entity.Property(e => e.EnviadoEm).HasColumnName("enviado_em").IsRequired();
            entity.Property(e => e.RespondidoEm).HasColumnName("respondido_em");
        });
    }
}