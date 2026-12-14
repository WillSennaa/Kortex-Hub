using KortexHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KortexHub.Infrastructure.Data.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> entity)
    {
        entity.ToTable("refresh_tokens");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
        entity.Property(e => e.TokenHash).HasColumnName("token_hash").HasMaxLength(255).IsRequired();
        entity.Property(e => e.Dispositivo).HasColumnName("dispositivo").HasMaxLength(RefreshToken.TamanhoMaxDispositivo);
        entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
        entity.Property(e => e.ExpiraEm).HasColumnName("expira_em").IsRequired();
        entity.Property(e => e.RevogadoEm).HasColumnName("revogado_em");
        entity.Property(e => e.SubstituidoPor).HasColumnName("substituido_por");
    }
}
