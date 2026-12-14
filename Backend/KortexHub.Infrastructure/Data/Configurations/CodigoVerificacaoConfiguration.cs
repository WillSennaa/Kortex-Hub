using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KortexHub.Infrastructure.Data.Configurations;

public class CodigoVerificacaoConfiguration : IEntityTypeConfiguration<CodigoVerificacao>
{
    public void Configure(EntityTypeBuilder<CodigoVerificacao> entity)
    {
        entity.ToTable("codigos_verificacao");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
        entity.Property(e => e.Finalidade).HasColumnName("finalidade").HasMaxLength(30).IsRequired()
            .HasConversion(new ConversorCodigoEnum<TipoCodigoVerificacao>());
        entity.Property(e => e.CodigoHash).HasColumnName("codigo_hash").HasMaxLength(255).IsRequired();
        entity.Property(e => e.NovoEmail).HasColumnName("novo_email").HasMaxLength(150);
        entity.Property(e => e.Tentativas).HasColumnName("tentativas").IsRequired();
        entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
        entity.Property(e => e.ExpiraEm).HasColumnName("expira_em").IsRequired();
        entity.Property(e => e.UsadoEm).HasColumnName("usado_em");
    }
}
