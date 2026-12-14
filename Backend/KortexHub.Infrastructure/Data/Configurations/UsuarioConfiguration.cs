using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KortexHub.Infrastructure.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> entity)
    {
        entity.ToTable("usuarios");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Nome).HasColumnName("nome").HasMaxLength(100).IsRequired();
        entity.Property(e => e.Sobrenome).HasColumnName("sobrenome").HasMaxLength(100).IsRequired();
        entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
        entity.Property(e => e.SenhaHash).HasColumnName("senha_hash").HasMaxLength(255).IsRequired();
        entity.Property(e => e.EmailVerificadoEm).HasColumnName("email_verificado_em");
        entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20).IsRequired()
            .HasConversion(new ConversorCodigoEnum<StatusUsuario>());
        entity.Property(e => e.TipoUsuario).HasColumnName("tipo_usuario").HasMaxLength(20).IsRequired()
            .HasConversion(new ConversorCodigoEnum<TipoUsuario>());
        entity.Property(e => e.NivelPermissao).HasColumnName("nivel_permissao").HasMaxLength(50);
        entity.Property(e => e.FalhasLogin).HasColumnName("falhas_login").IsRequired();
        entity.Property(e => e.BloqueadoAte).HasColumnName("bloqueado_ate");
        entity.Property(e => e.CriadoEm).HasColumnName("criado_em").IsRequired();
        entity.Property(e => e.AtualizadoEm).HasColumnName("atualizado_em").IsRequired();
    }
}
