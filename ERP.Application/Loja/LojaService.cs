using ERP.Application.Empresa;
using ERP.Application.UnidadeTrabalho;
using ERP.Application.ZHelpers.UsuarioLogado;
using ERP.Domain.DTOs.Loja;
using ERP.Domain.Excecoes;
using ERP.Domain.Interfaces.Repositories;
using ERP.Domain.Model;

namespace ERP.Application.Loja
{
    public class LojaService : ILojaService
    {
        private readonly ILojaRepository _lojaRepository;
        private readonly IEmpresaRepository _empresaRepository;
        private readonly IUnidadeTrabalho _unidadeTrabalho;
        private readonly LojaMapper _lojaMapper;
        private readonly IUsuarioLogado _usuarioLogado;

        public LojaService(
            ILojaRepository lojaRepository,
            IEmpresaRepository empresaRepository,
            IUnidadeTrabalho unidadeTrabalho,
            LojaMapper lojaMapper,
            IUsuarioLogado usuarioLogado)
        {
            _lojaRepository = lojaRepository;
            _empresaRepository = empresaRepository;
            _unidadeTrabalho = unidadeTrabalho;
            _lojaMapper = lojaMapper;
            _usuarioLogado = usuarioLogado;
        }

        public async Task<LojaDto> CriarLojaAsync(CriarLojaDto dto)
        {
            var empresaExiste = await _empresaRepository.ExisteEmpresaAsync(dto.EmpresaId);

            if (!empresaExiste)
            {
                throw new EntidadeNaoEncontradaException("A empresa informada não foi encontrada.");
            }

            //validar se documento ja existe
            var lojaDocumento = await _lojaRepository.ObterLojaGeralPorDocumentoAsync(dto.Documento);
            if (lojaDocumento != null)
            {
                throw new ValidacaoException("Ja existe uma loja com esse Documento.");
            }

            await _unidadeTrabalho.IniciarTransacaoAsync();

            try
            {
                var loja = _lojaMapper.ParaModel(dto);
                await _lojaRepository.AdicionarLojaAsync(loja);
                await _unidadeTrabalho.SalvarAlteracoesAsync();
                await _unidadeTrabalho.ConfirmarTransacaoAsync();
                return _lojaMapper.ParaDto(loja);
            }
            catch
            {
                await _unidadeTrabalho.DesfazerTransacaoAsync();
                throw;
            }
        }

        public async Task<LojaDto?> BuscarLojaPorIdAsync(long id)
        {
            var loja = await _lojaRepository.ObterLojaPorIdAsync(id);
            if (loja == null)
                return null;

            ValidarSeLojaEDaEmpresaUsuarioLogado(loja);
            return _lojaMapper.ParaDto(loja);
        }

        public async Task<List<LojaDto>> ListarLojasAsync()
        {
            var lojas = await _lojaRepository.ObterTodasLojasPorEmpresaAsync((long)_usuarioLogado.IdEmpresa!);

            return _lojaMapper.ParaListaDto(lojas);
        }

        public async Task<LojaDto> AtualizarLojaAsync(long id, AtualizarLojaDto dto)
        {
            var loja = await _lojaRepository.ObterLojaPorIdAsync(id);

            if (loja == null)
            {
                throw new EntidadeNaoEncontradaException("Loja não encontrada.");
            }

            ValidarSeLojaEDaEmpresaUsuarioLogado(loja);
            await _unidadeTrabalho.IniciarTransacaoAsync();

            try
            {
                _lojaMapper.AtualizarModel(loja, dto);
                await _lojaRepository.AtualizarLojaAsync(loja);
                await _unidadeTrabalho.SalvarAlteracoesAsync();
                await _unidadeTrabalho.ConfirmarTransacaoAsync();
                return _lojaMapper.ParaDto(loja);
            }
            catch
            {
                await _unidadeTrabalho.DesfazerTransacaoAsync();
                throw;
            }
        }

        public async Task RemoverLojaAsync(long id)
        {
            var loja = await _lojaRepository.ObterLojaPorIdAsync(id);

            if (loja == null)
            {
                throw new EntidadeNaoEncontradaException("Loja não encontrada.");
            }

            ValidarSeLojaEDaEmpresaUsuarioLogado(loja);
            await _unidadeTrabalho.IniciarTransacaoAsync();

            try
            {
                await _lojaRepository.RemoverLojaAsync(loja);
                await _unidadeTrabalho.SalvarAlteracoesAsync();
                await _unidadeTrabalho.ConfirmarTransacaoAsync();
            }
            catch
            {
                await _unidadeTrabalho.DesfazerTransacaoAsync();
                throw;
            }
        }


        //auxiliar
        private void ValidarSeLojaEDaEmpresaUsuarioLogado(LojaModel loja)
        {
            if (!_usuarioLogado.EhAdministrador() && loja.EmpresaId != _usuarioLogado.IdEmpresa)
                throw new ProibidoException("Loja não pertence à sua empresa.");
        }

    }
}