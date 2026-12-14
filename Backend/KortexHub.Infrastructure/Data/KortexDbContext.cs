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

        // Um arquivo por tabela em Data/Configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KortexDbContext).Assembly);
    }
}
