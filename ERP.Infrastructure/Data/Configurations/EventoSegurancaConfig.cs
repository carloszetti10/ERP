using ERP.Domain.Model.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations
{
    public class EventoSegurancaConfig : IEntityTypeConfiguration<EventoSegurancaModel>
    {
        public void Configure(EntityTypeBuilder<EventoSegurancaModel> builder)
        {
            builder.ToTable("EventosSeguranca");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.Property(e => e.TipoEvento).HasMaxLength(64).IsRequired();
            builder.Property(e => e.Resultado).HasMaxLength(20).IsRequired();
            builder.Property(e => e.MetadadosJson).HasMaxLength(1000);
            builder.Property(e => e.Ip).HasMaxLength(45);

            builder.HasOne(e => e.Usuario)
                   .WithMany()
                   .HasForeignKey(e => e.UsuarioId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(e => e.Sessao)
                   .WithMany()
                   .HasForeignKey(e => e.SessaoId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(e => new { e.UsuarioId, e.CriadoEm });
            builder.HasIndex(e => new { e.TipoEvento, e.CriadoEm });
        }
    }
}
