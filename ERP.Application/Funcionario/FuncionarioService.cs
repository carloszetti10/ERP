
using ERP.Application.FuncionarioLoja;
using ERP.Application.UnidadeTrabalho;
using ERP.Application.Usuario;
using ERP.Application.ZDTOS.Funcionario;
using ERP.Application.ZDTOS.Funcionario.Filtro;
using ERP.Application.ZDTOS.FuncionarioLoja;
using ERP.Application.ZDTOS.Usuario;
using ERP.Application.ZHelpers.UsuarioLogado;
using ERP.Domain.Excecoes;
using ERP.Domain.Model;


namespace ERP.Application.Funcionario
{
    public class FuncionarioService : IFuncionarioService
    {
        private readonly IFuncionarioRepository _repository;
        private readonly IUsuarioService _usuarioService;
        private readonly IUnidadeTrabalho _unidadeTrabalho;
        private readonly IFuncionarioLojaService _funcLojaService;
        private readonly IUsuarioLogado _usuarioLogado;

        public FuncionarioService(IFuncionarioRepository repository,
            IUsuarioService usuarioService,
            IUnidadeTrabalho unidadeTrabalho,
            IFuncionarioLojaService funcionarioLojaService,
            IUsuarioLogado usuarioLogado)
        {
            _repository = repository;
            _usuarioService = usuarioService;
            _unidadeTrabalho = unidadeTrabalho;
            _funcLojaService = funcionarioLojaService;
            _usuarioLogado = usuarioLogado;
        }

        public async Task<FuncionarioDto> Criar(CriarFuncionarioDto dto)
        {
            try
            {
                await _unidadeTrabalho.IniciarTransacaoAsync();
                //cadastrar usuario primeiro
                var usuario = new UsuarioModel
                {
                    UserName = dto.UserName,
                    Email = dto.Email,
                };
                var usuarioBanco = await _usuarioService.Criar(usuario, dto.Senha);
                var fun = FuncionarioMapper.ParaModel(dto, usuarioBanco.Id, (long)_usuarioLogado.IdEmpresa!);

                //adiciona funcionario no banco
                var funBanco = await _repository.Adicionar(fun);
                await _unidadeTrabalho.SalvarAlteracoesAsync();

                //adicionar vinculo
                var vinculo = await _funcLojaService.CriarVinculoFuncionarioLojaAsync(new CriarFuncionarioLojaDto { FuncionarioId = funBanco.Id, LojaId = dto.idLoja });

                //criar a permissao de acordo com o tipo
                await _funcLojaService.AdicionarPermissaoPorTipoUsuario(dto.TipoUsuario, vinculo);
                await _unidadeTrabalho.SalvarAlteracoesAsync();
                await _unidadeTrabalho.ConfirmarTransacaoAsync();

                return FuncionarioMapper.ParaDto(funBanco);
            }
            catch(Exception e)
            {
                await _unidadeTrabalho.DesfazerTransacaoAsync();
                Console.WriteLine(e.Message);
                throw new Exception(e.Message);
                
            }
        }

        public async Task<FuncionarioDto?> BuscarPorId(long id)
        {

            _usuarioLogado.RetornarExecaoSeNaoLogado();
            long idEmpresa = (long)_usuarioLogado.IdEmpresa!;

            var tecnico = await _repository.BuscarPorId(id, idEmpresa);
            if (tecnico == null)
                return null;

            return FuncionarioMapper.ParaDto(tecnico);
        }

        public async Task<List<FuncionarioDto>> ListarFuncionarioEmpresa()
        {
            _usuarioLogado.RetornarExecaoSeNaoLogado();
            long idEmpresa = (long)_usuarioLogado.IdEmpresa!;
            var tecnicos = await _repository.ListarFuncionarioEmpresa(idEmpresa);

            return tecnicos
                .Select(FuncionarioMapper.ParaDto)
                .ToList();
        }

        public async Task<FuncionarioDto> Atualizar(long id, AtualizarFuncionarioDto dto)
        {
            _usuarioLogado.RetornarExecaoSeNaoLogado();
            long idEmpresa = (long)_usuarioLogado.IdEmpresa!;
            var funcionario = await _repository.BuscarPorId(id, idEmpresa);

            if (funcionario == null)
                throw new EntidadeNaoEncontradaException("Funcionário não encontrado.");

            funcionario.AtualizarNome(dto.Nome);
            await _repository.Atualizar(funcionario);

            var atualizarUsuarioDto = new AtualizarUsuarioDto
            {
                UserName = dto.UserName,
                Email = dto.Email,
                Ativo = dto.Ativo
            };
            await _usuarioService.Atualizar(funcionario.UsuarioId, atualizarUsuarioDto);
            await _unidadeTrabalho.SalvarAlteracoesAsync();
            var funcionarioAtualizado = await _repository.BuscarPorId(id, idEmpresa);
            return FuncionarioMapper.ParaDto(funcionarioAtualizado!);
        }

        public async Task Remover(long id)
        {
            try
            {
                await _unidadeTrabalho.IniciarTransacaoAsync();
                _usuarioLogado.RetornarExecaoSeNaoLogado();
                long idEmpresa = (long)_usuarioLogado.IdEmpresa!;

                var funcionario = await _repository.BuscarPorId(id, idEmpresa);

                //ver se está em alguma Os

                await _repository.Remover(funcionario!);
                await _usuarioService.Remover(funcionario!.UsuarioId);
                await _unidadeTrabalho.SalvarAlteracoesAsync();
                await _unidadeTrabalho.ConfirmarTransacaoAsync();

            }
            catch
            {
                await _unidadeTrabalho.DesfazerTransacaoAsync();
                throw;
            }
           
        }

    
        public async Task<ResultadoPaginadoFuncionarioDto> ListarPaginado(FiltroFuncionarioDto filtro)
        {
            _usuarioLogado.RetornarExecaoSeNaoLogado();
            long idEmpresa = (long)_usuarioLogado.IdEmpresa!;
            var (item, total) = await _repository.ListarPaginado(filtro, idEmpresa);

            return new ResultadoPaginadoFuncionarioDto
            {
                Itens = item.Select(FuncionarioMapper.ParaDto).ToList(),
                Pagina = filtro.Pagina,
                TotalRegistros = total,
            };
        }
    }

}
