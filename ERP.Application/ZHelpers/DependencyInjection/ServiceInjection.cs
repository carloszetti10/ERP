

using ERP.Application.Empresa;
using ERP.Application.Funcionario;
using ERP.Application.FuncionarioLoja;
using ERP.Application.Loja;
using ERP.Application.ZHelpers.UsuarioLogado;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure.DependencyInjection
{
    public static class ServiceInjection
    {

        public static IServiceCollection AddServiceInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IEmpresaService, EmpresaService>();
            services.AddScoped<IUsuarioLogado, UsuarioLogado>();
            services.AddScoped<ILojaService, LojaService>();
            services.AddScoped<IFuncionarioLojaService, FuncionarioLojaService>();
            services.AddScoped<EmpresaMapper>();
            services.AddScoped<LojaMapper>();
            services.AddScoped<FuncionarioLojaMapper>();
            return services;
        }
    }
}
