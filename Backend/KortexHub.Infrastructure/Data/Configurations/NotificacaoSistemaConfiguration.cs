using KortexHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KortexHub.Infrastructure.Data.Configurations;

public class NotificacaoSistemaConfiguration : IEntityTypeConfiguration<NotificacaoSistema>
{
    public void Configure(EntityTypeBuilder<NotificacaoSistema> entity)
    {
        entity.ToTable("notificacoes_sistema");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.AdminId).HasColumnName("admin_id");
        entity.Property(e => e.Titulo).HasColumnName("titulo").HasMaxLength(100).IsRequired();
        entity.Property(e => e.Conteudo).HasColumnName("conteudo").IsRequired();
        entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
        entity.Property(e => e.ExpiraEm).HasColumnName("expira_em");
    }
}
