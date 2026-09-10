using ERP.Domain.Model.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace ERP.Infrastructure.Data.Configurations
{
    public class TentativaLoginConfig : IEntityTypeConfiguration<TentativaLoginModel>
    {
        public void Configure(EntityTypeBuilder<TentativaLoginModel> builder)
        {
            builder.ToTable("TentativasLogin");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.Property(e => e.EmailHash).HasMaxLength(64).IsRequired();
            builder.Property(e => e.Motivo).HasMaxLength(40).IsRequired();
            builder.Property(e => e.Ip).HasMaxLength(45);

            // Se o usuário for removido, mantém o histórico de tentativas só solta a FK
            builder.HasOne(e => e.Usuario)
                   .WithMany()
                   .HasForeignKey(e => e.UsuarioId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(e => new { e.EmailHash, e.CriadoEm, e.Sucesso });
            builder.HasIndex(e => new { e.Ip, e.CriadoEm });
        }
    }
}
