using ERP.Application.UnidadeTrabalho;
using ERP.Application.ZDTOS.Empresa;
using ERP.Domain.Excecoes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Empresa
{
    public class EmpresaService : IEmpresaService
    {
        private readonly IEmpresaRepository _empresaRepository;
        private readonly IUnidadeTrabalho _unidadeTrabalho;
        private readonly EmpresaMapper _empresaMapper;

        public EmpresaService(
            IEmpresaRepository empresaRepository,
            IUnidadeTrabalho unidadeTrabalho,
            EmpresaMapper empresaMapper)
        {
            _empresaRepository = empresaRepository;
            _unidadeTrabalho = unidadeTrabalho;
            _empresaMapper = empresaMapper;
        }

        public async Task<EmpresaDto> CriarEmpresaAsync(CriarEmpresaDto dto)
        {
            var empresa = _empresaMapper.ParaModel(dto);
            await _empresaRepository.AdicionarEmpresaAsync(empresa);
            await _unidadeTrabalho.SalvarAlteracoesAsync();
            return _empresaMapper.ParaDto(empresa);
        }

        public async Task<EmpresaDto?> BuscarEmpresaPorIdAsync(long id)
        {
            var empresa = await _empresaRepository.ObterEmpresaPorIdAsync(id);
            if (empresa == null)
                throw new EntidadeNaoEncontradaException("Empresa não encontrada.");
            return _empresaMapper.ParaDto(empresa);
        }

        public async Task<List<EmpresaDto>> ListarEmpresasAsync()
        {
            var empresas = await _empresaRepository.ObterTodasEmpresasAsync();
            return _empresaMapper.ParaListaDto(empresas);
        }

        public async Task<EmpresaDto> AtualizarEmpresaAsync(long id, AtualizarEmpresaDto dto)
        {
            var empresa = await _empresaRepository.ObterEmpresaPorIdAsync(id);
            _empresaMapper.AtualizarModel(empresa!, dto);
            await _empresaRepository.AtualizarEmpresaAsync(empresa!);
            await _unidadeTrabalho.SalvarAlteracoesAsync();
            return _empresaMapper.ParaDto(empresa!);
        }

        public async Task RemoverEmpresaAsync(long id)
        {
            var empresa = await _empresaRepository.ObterEmpresaPorIdAsync(id);
            await _empresaRepository.RemoverEmpresaAsync(empresa!);
            await _unidadeTrabalho.SalvarAlteracoesAsync();
        }

        public async Task<ResultadoPaginadoEmpresaDto>ListarEmpresasPaginadoAsync(FiltroEmpresaDto filtro)
        {
            if (filtro.Pagina < 1)
                filtro.Pagina = 1;

            if (filtro.TamanhoPagina < 1)
                filtro.TamanhoPagina = 10;

            if (filtro.TamanhoPagina > 100)
                filtro.TamanhoPagina = 100;

            var resultado =await _empresaRepository.ObterEmpresasPaginadoAsync(
                filtro.Nome,
                filtro.Ativo,
                filtro.Pagina,
                filtro.TamanhoPagina);

            var totalPaginas = (int)Math.Ceiling(
                resultado.TotalItens /
                (double)filtro.TamanhoPagina);

            return new ResultadoPaginadoEmpresaDto
            {
                Itens = _empresaMapper.ParaListaDto(
                    resultado.Empresas),

                Pagina = filtro.Pagina,

                TamanhoPagina = filtro.TamanhoPagina,

                TotalItens = resultado.TotalItens,

                TotalPaginas = totalPaginas
            };
        }
    }
}
