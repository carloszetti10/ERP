using ERP.Application.Usuario;
using ERP.Application.ZHelpers.Constantes;
using ERP.Domain.Enums;
using ERP.Domain.Model;
using ERP.Domain.Model.Auth;
using ERP.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace OS.Infrastructure.Repositories.Usuario
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly UserManager<UsuarioModel> _userManager;

        private readonly AppDbContext _context;

        public UsuarioRepository(UserManager<UsuarioModel> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<UsuarioModel?> BuscarPeloEmail(string usuario)
        {
            return await _userManager.FindByEmailAsync(usuario);
        }
        public async Task<UsuarioModel?> BuscarPeloUserName(string usuario)
        {
            return await _userManager.FindByNameAsync(usuario);
        }
        public async Task<UsuarioModel?> BuscarPeloUserEmail(string usuario)
        {
            UsuarioModel? u;
            if (usuario.Contains("@"))
            {
                u = await BuscarPeloEmail(usuario);
            }
            else
            {
                u = await BuscarPeloUserName(usuario);
            }
            return u;
        }
        public async Task<UsuarioModel?> BuscarPorId(string id)
        {
            
            return await _userManager.Users
                .Include(u => u.Funcionario)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task<List<UsuarioModel>> Listar()
        {
            // _userManager.Users é um IQueryable direto sobre a tabela do Identity.
            return await _userManager.Users
                .Include(u => u.Funcionario)
                .ToListAsync();
        }
        public async Task Atualizar(UsuarioModel usuario)
        {
            
            await _userManager.SetUserNameAsync(usuario, usuario.UserName);
            await _userManager.SetEmailAsync(usuario, usuario.Email);

            // Persiste os demais campos (ex.: Ativo).
            var resultado = await _userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
                throw new Exception(string.Join(", ", resultado.Errors.Select(e => e.Description)));
        }
        public async Task Remover(UsuarioModel usuario)
        {
            var resultado = await _userManager.DeleteAsync(usuario);

            if (!resultado.Succeeded)
                throw new Exception(string.Join(", ", resultado.Errors.Select(e => e.Description)));
        }
        public async Task<bool> ValidarSenha(UsuarioModel usuario, string senha)
        {
            // Confere a senha usando o Identity
            var senhaValida = await _userManager.CheckPasswordAsync(usuario, senha);
            return senhaValida;
        }

        //public async Task<IList<Claim>> BuscarClaims(UsuarioModel usuario)
        //{
        //    return await _userManager.GetClaimsAsync(usuario);
        //}

        public async Task<UsuarioModel> Criar(UsuarioModel usuario, string senha)
        {
            var resultado = await _userManager.CreateAsync(usuario, senha);
            if (!resultado.Succeeded)
            {
                throw new Exception(string.Join(", ", resultado.Errors.Select(e => e.Description)));
            }
            return usuario;
        }
    }
}