using KortexHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KortexHub.Infrastructure.Data.Configurations;

public class ChaveBackupConfiguration : IEntityTypeConfiguration<ChaveBackup>
{
    public void Configure(EntityTypeBuilder<ChaveBackup> entity)
    {
        entity.ToTable("chaves_backup");
        entity.HasKey(e => e.UsuarioId);
        entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").ValueGeneratedNever();
        entity.Property(e => e.ChaveCifrada).HasColumnName("chave_cifrada").IsRequired();
        entity.Property(e => e.Versao).HasColumnName("versao").IsRequired();
        entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
        entity.Property(e => e.AtualizadoEm).HasColumnName("atualizado_em").IsRequired();
    }
}
