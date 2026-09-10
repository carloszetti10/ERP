using ERP.Domain.Model;
using ERP.Domain.Model.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations
{
    public class FuncionarioLojaConfig : IEntityTypeConfiguration<FuncionarioLojaModel>
    {
        public void Configure(EntityTypeBuilder<FuncionarioLojaModel> builder)
        {
            // Tabela
            builder.ToTable("FuncionariosLoja");

            // PK
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();


            // FK Funcionario
            builder.Property(e => e.FuncionarioId)
                .IsRequired();

            builder.HasOne(e => e.Funcionario)
                .WithMany(f => f.FuncionarioLojas)
                .HasForeignKey(e => e.FuncionarioId)
                .OnDelete(DeleteBehavior.Restrict);


            // FK Loja
            builder.Property(e => e.LojaId)
                .IsRequired();

            builder.HasOne(e => e.Loja)
                .WithMany(l => l.FuncionarioLojas)
                .HasForeignKey(e => e.LojaId)
                .OnDelete(DeleteBehavior.Restrict);


            // FK Empresa
            builder.Property(e => e.EmpresaId)
                .IsRequired();

            builder.HasOne(e => e.Empresa)
                .WithMany(e => e.FuncionarioLojas)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasIndex(e => new
            {
                e.FuncionarioId,
                e.LojaId
            })
            .IsUnique();


            builder.HasIndex(e => new
            {
                e.FuncionarioId,
                e.LojaId
            })
            .IsUnique();


            builder.HasIndex(e => new
            {
                e.LojaId,
                e.FuncionarioId
            })
            .IsUnique();
        }
    }

    public class FuncionarioLojaClaimConfig : IEntityTypeConfiguration<FuncionarioLojaClaimModel>
    {
        public void Configure(EntityTypeBuilder<FuncionarioLojaClaimModel> builder)
        {
            builder.ToTable("FuncionarioLojaClaims");

            // PK
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            builder.Property(c => c.Tipo).HasMaxLength(50).IsRequired();
            builder.Property(c => c.Valor).HasMaxLength(150).IsRequired();

            builder.HasOne(c => c.FuncionarioLoja)
                   .WithMany(fl => fl.Permissoes)
                   .HasForeignKey(c => c.FuncionarioLojaId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(c => new { c.FuncionarioLojaId, c.Tipo, c.Valor }).IsUnique();
        }
    }
}
