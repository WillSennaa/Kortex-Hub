using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KortexHub.Infrastructure.Data.Configurations;

public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> entity)
    {
        entity.ToTable("feedbacks");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.UsuarioId).HasColumnName("usuario_id").IsRequired();
        entity.Property(e => e.AdminId).HasColumnName("admin_id");
        entity.Property(e => e.Tipo).HasColumnName("tipo").HasMaxLength(20).IsRequired()
            .HasConversion(new ConversorCodigoEnum<TipoFeedback>());
        entity.Property(e => e.Mensagem).HasColumnName("mensagem").IsRequired();
        entity.Property(e => e.Resposta).HasColumnName("resposta");
        entity.Property(e => e.EnviadoEm).HasColumnName("enviado_em").IsRequired();
        entity.Property(e => e.RespondidoEm).HasColumnName("respondido_em");
    }
}
