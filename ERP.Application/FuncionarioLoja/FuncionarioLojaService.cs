using ERP.Application.Loja;
using ERP.Application.ZDTOS.FuncionarioLoja;
using ERP.Application.ZHelpers.UsuarioLogado;
using ERP.Domain.DTOs.FuncionarioLoja;
using ERP.Domain.DTOs.Loja;
using ERP.Domain.Enums;
using ERP.Domain.Excecoes;
using ERP.Domain.Model;

namespace ERP.Application.FuncionarioLoja
{
    public class FuncionarioLojaService : IFuncionarioLojaService
    {
        private readonly IFuncionarioLojaRepository _funcionarioLojaRepository;
        private readonly LojaMapper _mapperLoja;
        private readonly FuncionarioLojaMapper _mapper;
        private readonly IUsuarioLogado _usuarioLogado;

        public FuncionarioLojaService(IFuncionarioLojaRepository funcionarioLojaRepository,LojaMapper lojaMapper, IUsuarioLogado usuarioLogado, FuncionarioLojaMapper mapper)
        {
            _funcionarioLojaRepository = funcionarioLojaRepository;
            _mapperLoja = lojaMapper;
            _usuarioLogado = usuarioLogado;
            _mapper = mapper;
        }

        public async Task<FuncionarioLojaModel> CriarVinculoFuncionarioLojaAsync(CriarFuncionarioLojaDto dto)
        {
            VerificarSeUsuarioLogado();
            var idEmpresa = _usuarioLogado.IdEmpresa;

            var model = _mapper.ParaModel(dto, (long)idEmpresa!);
            var vinculo = await _funcionarioLojaRepository.AdicionarVinculoFuncionarioLojaAsync(model);
            return vinculo;
        }
        public async Task<List<LojaDto>> ListarLojasAtivasDoFuncionarioLogado()
        {
            if (!_usuarioLogado.Autenticado)
            {
                throw new UnauthorizedAccessException("Usuário não autenticado.");
            }
            var idFun = _usuarioLogado.IdFuncionario;
            var loja = await _funcionarioLojaRepository.ListarLojasAtivasDoFuncionario((long)idFun!);
            return _mapperLoja.ParaListaDto(loja);
        }

        public async Task<FuncionarioLojaDto?> BuscarVinculoAtivoFuncionarioLogado()
        {
            if (!_usuarioLogado.Autenticado)
            {
                throw new UnauthorizedAccessException("Usuário não autenticado.");
            }

            long funcionarioId = (long)_usuarioLogado.IdFuncionario!;
            long lojaId = (long)_usuarioLogado.IdLoja!;
            long empresaId = (long)_usuarioLogado.IdEmpresa!;


            var vinculo = await _funcionarioLojaRepository.BuscarVinculoAtivo(funcionarioId, lojaId, empresaId);

            if (vinculo == null)
                return null;

            return _mapper.ParaDto(vinculo);

        }

        public async Task<List<string>> BuscarPermissoesFuncionarioSelecionado(long funcionarioLojaId)
        {
            return await _funcionarioLojaRepository.BuscarPermissoes(funcionarioLojaId);

        }

        public async Task SincronizarPermissoesFuncionarioSelecionado(long funcionarioLojaId, List<string> nomesPermissoes)
        {
            await _funcionarioLojaRepository.SincronizarPermissoes(funcionarioLojaId, nomesPermissoes);
        }

        public async Task<List<FuncionarioLojaDto>> ListarVinculos()
        {
            if (!_usuarioLogado.Autenticado)
            {
                throw new UnauthorizedAccessException("Usuário não autenticado.");
            }

            long empresaId = (long)_usuarioLogado.IdEmpresa!;
            var vinculo = await _funcionarioLojaRepository.ListarTodosVinculosPorEmpresaAsync( empresaId);

            return _mapper.ParaListaDto(vinculo);
        }

        public async Task<FuncionarioLojaDto?> BuscarVinculoAtivoDoFuncionario(long funcionarioId, long lojaId, long empresaId)
        {
            var vinculo = await _funcionarioLojaRepository.BuscarVinculoAtivo(funcionarioId, lojaId, empresaId);

            if (vinculo == null)
                return null;

            return _mapper.ParaDto(vinculo);
        }

        public async Task<List<LojaDto>> ListarLojasAtivasDoFuncionario(long funcionarioId)
        {
            var loja = await _funcionarioLojaRepository.ListarLojasAtivasDoFuncionario(funcionarioId);
            return _mapperLoja.ParaListaDto(loja);
        }

        public async Task AdicionarPermissaoPorTipoUsuario(TipoUsuario tipoUsuario, FuncionarioLojaModel idFuncionarioLoja)
        {
            await _funcionarioLojaRepository.AdicionarPermissaoPorTipoUser(tipoUsuario, idFuncionarioLoja);
        }

        public Task SincronizarPermissoes(FuncionarioLojaModel vinculo, List<string> nomesPermissoes)
        {
            throw new NotImplementedException();
        }

        //auxiliar
        private void VerificarSeUsuarioLogado()
        {
            if (!_usuarioLogado.Autenticado)
            {
                throw new UnauthorizedAccessException("Usuário não autenticado.");
            }
        }
    }
}