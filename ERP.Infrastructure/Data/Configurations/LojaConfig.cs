using ERP.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations
{
    public class LojaConfig : IEntityTypeConfiguration<LojaModel>
    {
        public void Configure(EntityTypeBuilder<LojaModel> builder)
        {
            builder.ToTable("Loja");

            // PK
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedOnAdd();

            // FK
            builder.Property(x => x.EmpresaId)
                .IsRequired();

            // Dados da loja
            builder.Property(x => x.RazaoSocial)
                .HasMaxLength(200);

            builder.Property(x => x.Nome)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Documento)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.Telefone)
                .HasMaxLength(20);

            builder.Property(x => x.Email)
                .HasMaxLength(150);

            builder.Property(x => x.CEP)
                .HasMaxLength(10);

            builder.Property(x => x.Cidade)
                .HasMaxLength(100);

            builder.Property(x => x.Rua)
                .HasMaxLength(200);

            builder.Property(x => x.UF)
                .HasMaxLength(2);

            builder.Property(x => x.Ativo)
                .IsRequired();

            builder.Property(x => x.DataCadastro)
                .IsRequired();

            // Empresa 1:N Loja
            builder.HasOne(x => x.Empresa)
                .WithMany(x => x.Lojas)
                .HasForeignKey(x => x.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            // UQ (IdLoja, IdEmpresa)
            builder.HasIndex(x => new
            {
                x.Id,
                x.EmpresaId
            })
            .IsUnique();
        }
    }
}
