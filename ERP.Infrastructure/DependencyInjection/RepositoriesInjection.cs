using ERP.Application.Empresa;
using ERP.Application.Funcionario;
using ERP.Application.FuncionarioLoja;
using ERP.Application.Permissao;
using ERP.Application.UnidadeTrabalho;
using ERP.Application.Usuario;
using ERP.Domain.Interfaces.Repositories;
using ERP.Infrastructure.Repositories.Empresa;
using ERP.Infrastructure.Repositories.Funcionario;
using ERP.Infrastructure.Repositories.FuncionarioLoja;
using ERP.Infrastructure.Repositories.Loja;
using ERP.Infrastructure.Repositories.Permissao;
using ERP.Infrastructure.Repositories.UnidadeTrabalho;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OS.Infrastructure.Repositories.Usuario;

namespace ERP.Infrastructure.DependencyInjection
{
    public static class RepositoriesInjection
    {

        public static IServiceCollection AddRepositoriesInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
            services.AddScoped<IFuncionarioService, FuncionarioService>();
            services.AddScoped<IFuncionarioLojaRepository, FuncionarioLojaRepository>();
            services.AddScoped<IPermissaoRepository, PermissaoRepository>();
            services.AddScoped<IUnidadeTrabalho, UnidadeTrabalho>();
            services.AddScoped<IEmpresaRepository, EmpresaRepository>();
            services.AddScoped<ILojaRepository, LojaRepository>();
            return services;
        }
    }
}
