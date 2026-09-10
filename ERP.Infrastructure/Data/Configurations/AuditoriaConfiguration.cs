using ERP.Domain.Model.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Data.Configurations
{
    public class AuditoriaConfiguration : IEntityTypeConfiguration<AuditoriaModel>
    {

        public void Configure(EntityTypeBuilder<AuditoriaModel> builder)
        {
            // Define a tabela que será utilizada no PostgreSQL.
            builder.ToTable("Auditoria");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                   .ValueGeneratedOnAdd()
                   .UseIdentityByDefaultColumn();

            builder.Property(x => x.UsuarioId)
                .HasMaxLength(450);

            // ID do funcionário.
            builder.Property(x => x.FuncionarioId);

            // ID da empresa.
            builder.Property(x => x.EmpresaId);

            // ID da loja.
            builder.Property(x => x.LojaId);

            // Enum será armazenado como inteiro.
            builder.Property(x => x.Acao)
                .IsRequired();

            // Nome da entidade.
            builder.Property(x => x.Entidade)
                .IsRequired()
                .HasMaxLength(150);

            // ID do registro afetado.
            builder.Property(x => x.RegistroId)
                .IsRequired()
                .HasMaxLength(100);

            // Data e hora da operação.
            builder.Property(x => x.DataHora)
                .IsRequired();

            // IP.
            builder.Property(x => x.Ip)
                .HasMaxLength(100);

            // User-Agent pode ser grande.
            builder.Property(x => x.UserAgent)
                .HasMaxLength(1000);

            // JTI do JWT.
            builder.Property(x => x.Jti)
                .HasMaxLength(200);

            // JSON contendo os valores anteriores.
            builder.Property(x => x.DadosAnteriores)
                .HasColumnType("jsonb");

            // JSON contendo os valores novos.
            builder.Property(x => x.DadosNovos)
                .HasColumnType("jsonb");
         
            // "Mostrar todas as alterações dessa empresa".
            builder.HasIndex(x => x.EmpresaId);

            // Índice para consultas por loja.
            builder.HasIndex(x => x.LojaId);

            // Índice para consultar tudo que um usuário fez.
            builder.HasIndex(x => x.UsuarioId);

            // Índice para consultar auditorias por data.
            builder.HasIndex(x => x.DataHora);
        }
    }
}
