using ERP.Domain.Model.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations
{
    public class RefreshTokenConfig : IEntityTypeConfiguration<RefreshTokenModel>
    {
        public void Configure(EntityTypeBuilder<RefreshTokenModel> builder)
        {
            builder.ToTable("RefreshTokens");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedNever();

            builder.Property(e => e.TokenHash).HasMaxLength(64).IsRequired();
            builder.HasIndex(e => e.TokenHash).IsUnique();

            builder.Property(e => e.MotivoRevogacao).HasMaxLength(64);

            builder.HasOne(e => e.Sessao)
                   .WithMany(s => s.RefreshTokens)
                   .HasForeignKey(e => e.SessaoId)
                   .OnDelete(DeleteBehavior.Cascade);

        
            builder.Property(e => e.TokenAnteriorId);
            builder.Property(e => e.SubstituidoPorId);

            builder.HasIndex(e => e.FamilyId);
            builder.HasIndex(e => new { e.SessaoId, e.RevogadoEm, e.ExpiraEm });
        }
    }
}
