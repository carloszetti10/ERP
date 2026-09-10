using ERP.Domain.Model.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations
{
    public class SessaoConfig : IEntityTypeConfiguration<SessaoModel>
    {
        public void Configure(EntityTypeBuilder<SessaoModel> builder)
        {
            builder.ToTable("Sessoes");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.Property(e => e.MotivoRevogacao).HasMaxLength(64);
            builder.Property(e => e.IpCriacao).HasMaxLength(45);
            builder.Property(e => e.UserAgent).HasMaxLength(255);

            // Sessão é artefato de segurança do usuário: se o usuário for removido, some junto.
            builder.HasOne(e => e.Usuario)
                   .WithMany()
                   .HasForeignKey(e => e.UsuarioId)
                   .OnDelete(DeleteBehavior.Cascade);

            
            builder.HasOne(e => e.Funcionario)
                   .WithMany()
                   .HasForeignKey(e => e.FuncionarioId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.Empresa)
                   .WithMany()
                   .HasForeignKey(e => e.EmpresaId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.LojaAtual)
                   .WithMany()
                   .HasForeignKey(e => e.LojaAtualId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(e => new { e.UsuarioId, e.RevogadoEm, e.ExpiraEm });
        }
    }
}
