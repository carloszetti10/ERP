using ERP.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations
{
    public class EmpresaConfig : IEntityTypeConfiguration<EmpresaModel>
    {
        public void Configure(EntityTypeBuilder<EmpresaModel> builder)
        {
            builder.ToTable("Empresa");

            builder.HasKey(e => e.Id);

            builder.HasMany(e => e.Lojas)
                   .WithOne(l => l.Empresa)
                   .HasForeignKey(l => l.EmpresaId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
