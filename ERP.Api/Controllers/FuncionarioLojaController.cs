using ERP.Application.FuncionarioLoja;
using ERP.Domain.DTOs.FuncionarioLoja;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class FuncionarioLojaController : ControllerBase
{
    private readonly IFuncionarioLojaService _service;

    public FuncionarioLojaController(IFuncionarioLojaService service)
    {
        _service = service;
    }

    [HttpGet("minhasLojas")]
    public async Task<IActionResult> ListarMinhasLojas()
    {
        var lojas = await _service.ListarLojasAtivasDoFuncionarioLogado();
        return Ok(lojas);
    }

    [HttpGet("meuVinculo")]
    public async Task<IActionResult> BuscarMeuVinculo()
    {
        var vinculo = await _service.BuscarVinculoAtivoFuncionarioLogado();

        if (vinculo == null)
            return Forbid();

        return Ok(vinculo);
    }

    [HttpGet("vinculos")]
    public async Task<IActionResult> ListarVinculos()
    {
        var vinculos = await _service.ListarVinculos();

        return Ok(vinculos);
    }

    [HttpGet("{funcionarioLojaId:long}/permissoes")]
    public async Task<IActionResult> BuscarPermissoes(long funcionarioLojaId)
    {
        var permissoes = await _service.BuscarPermissoesFuncionarioSelecionado(funcionarioLojaId);

        return Ok(permissoes);
    }

    [HttpPut("{funcionarioLojaId:long}/permissoes")]
    public async Task<IActionResult> SincronizarPermissoes(long funcionarioLojaId,[FromBody] SincronizarPermissoesDto dto)
    {
        await _service.SincronizarPermissoesFuncionarioSelecionado(funcionarioLojaId,dto.Permissoes);
        return NoContent();
    }
}