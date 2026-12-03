using KortexHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Infrastructure.Data;

public class KortexDbContext : DbContext
{
    public KortexDbContext(DbContextOptions<KortexDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<CodigoVerificacao> CodigosVerificacao => Set<CodigoVerificacao>();
    public DbSet<ChaveBackup> ChavesBackup => Set<ChaveBackup>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();
    public DbSet<NotificacaoSistema> NotificacoesSistema => Set<NotificacaoSistema>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("kortex");

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuarios");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.SenhaHash).HasColumnName("senha_hash").HasMaxLength(255).IsRequired();
            entity.Property(e => e.DataCadastro).HasColumnName("data_cadastro");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(e => e.TipoUsuario).HasColumnName("tipo_usuario").HasMaxLength(20).IsRequired();
            entity.Property(e => e.DataNascimento).HasColumnName("data_nascimento");
            entity.Property(e => e.NivelPermissao).HasColumnName("nivel_permissao").HasMaxLength(50);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
            entity.Property(e => e.TokenHash).HasColumnName("token_hash").IsRequired();
            entity.Property(e => e.DataExpiracao).HasColumnName("data_expiracao");
            entity.Property(e => e.DataCriacao).HasColumnName("data_criacao");
            entity.Property(e => e.DataRevogacao).HasColumnName("data_revogacao");
            entity.Property(e => e.Dispositivo).HasColumnName("dispositivo");

            entity.HasOne(e => e.Usuario)
                  .WithMany(u => u.RefreshTokens)
                  .HasForeignKey(e => e.UsuarioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CodigoVerificacao>(entity =>
        {
            entity.ToTable("codigos_verificacao");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
            entity.Property(e => e.CodigoHash).HasColumnName("codigo_hash").IsRequired();
            entity.Property(e => e.Tipo).HasColumnName("tipo").IsRequired();
            entity.Property(e => e.DataExpiracao).HasColumnName("data_expiracao");
            entity.Property(e => e.DataUso).HasColumnName("data_uso");
            entity.Property(e => e.DataCriacao).HasColumnName("data_criacao");

            entity.HasOne(e => e.Usuario)
                  .WithMany(u => u.CodigosVerificacao)
                  .HasForeignKey(e => e.UsuarioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ChaveBackup>(entity =>
        {
            entity.ToTable("chaves_backup");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
            entity.Property(e => e.IdentificadorArquivoDrive).HasColumnName("identificador_arquivo_drive");
            entity.Property(e => e.ResumoHash).HasColumnName("resumo_hash");
            entity.Property(e => e.UltimoBackupEm).HasColumnName("ultimo_backup_em");
            entity.Property(e => e.DataCriacao).HasColumnName("data_criacao");

            entity.HasOne(e => e.Usuario)
                  .WithMany(u => u.ChavesBackup)
                  .HasForeignKey(e => e.UsuarioId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.ToTable("feedbacks");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UsuarioId).HasColumnName("usuario_id");
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.Tipo).HasColumnName("tipo").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Mensagem).HasColumnName("mensagem").IsRequired();
            entity.Property(e => e.DataEnvio).HasColumnName("data_envio");
            entity.Property(e => e.Respondido).HasColumnName("respondido");

            entity.HasOne(e => e.Usuario)
                  .WithMany(u => u.FeedbacksEnviados)
                  .HasForeignKey(e => e.UsuarioId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Admin)
                  .WithMany(u => u.FeedbacksRespondidos)
                  .HasForeignKey(e => e.AdminId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<NotificacaoSistema>(entity =>
        {
            entity.ToTable("notificacoes_sistema");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.Titulo).HasColumnName("titulo").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Conteudo).HasColumnName("conteudo").IsRequired();
            entity.Property(e => e.DataCriacao).HasColumnName("data_criacao");
            entity.Property(e => e.DataExpiracao).HasColumnName("data_expiracao");

            entity.HasOne(e => e.Admin)
                  .WithMany(u => u.NotificacoesCriadas)
                  .HasForeignKey(e => e.AdminId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}