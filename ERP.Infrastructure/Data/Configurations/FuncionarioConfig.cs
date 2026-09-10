using ERP.Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Infrastructure.Data.Configurations
{
    public class FuncionarioConfig : IEntityTypeConfiguration<FuncionarioModel>
    {
        public void Configure(EntityTypeBuilder<FuncionarioModel> builder)
        {
            // Tabela
            builder.ToTable("Funcionario");

            // PK
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();


            // Nome
            builder.Property(e => e.Nome)
                .IsRequired()
                .HasMaxLength(100);


            // FK Usuario
            builder.Property(e => e.UsuarioId)
                .IsRequired();

            builder.HasOne(e => e.Usuario)
                .WithOne(u => u.Funcionario)
                .HasForeignKey<FuncionarioModel>(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);


            // FK Empresa
            builder.Property(e => e.EmpresaId)
                .IsRequired();

            builder.HasOne(e => e.Empresa)
                .WithMany(e => e.Funcionarios)
                .HasForeignKey(e => e.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);


            // Um usuário só pode ser funcionário uma vez
            builder.HasIndex(e => e.UsuarioId)
                .IsUnique();
        }
    }
}
