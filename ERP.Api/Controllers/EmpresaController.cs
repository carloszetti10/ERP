using ERP.Application.Empresa;
using ERP.Application.ZDTOS.Empresa;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaService _empresaService;

        public EmpresaController(IEmpresaService empresaService)
        {
            _empresaService = empresaService;
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<EmpresaDto>> CriarEmpresa([FromBody] CriarEmpresaDto dto)
        {
            var empresa = await _empresaService.CriarEmpresaAsync(dto);

            return CreatedAtAction(
                nameof(BuscarEmpresaPorId),
                new { id = empresa.Id },
                empresa);
        }

        [HttpGet("{id:long}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<EmpresaDto>> BuscarEmpresaPorId(
            long id)
        {
            var empresa = await _empresaService.BuscarEmpresaPorIdAsync(id);

            if (empresa == null)
                return NotFound();

            return Ok(empresa);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<List<EmpresaDto>>> ListarEmpresas()
        {
            var empresas = await _empresaService.ListarEmpresasAsync();

            return Ok(empresas);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<EmpresaDto>> AtualizarEmpresa(long id, [FromBody] AtualizarEmpresaDto dto)
        {
            var empresa = await _empresaService.AtualizarEmpresaAsync(id, dto);

            return Ok(empresa);
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RemoverEmpresa(long id)
        {
            await _empresaService.RemoverEmpresaAsync(id);

            return NoContent();
        }

        [HttpGet("paginado")]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<ResultadoPaginadoEmpresaDto>>
            ListarEmpresasPaginado([FromQuery] FiltroEmpresaDto filtro)
        {
            var empresas =
                await _empresaService.ListarEmpresasPaginadoAsync(filtro);

            return Ok(empresas);
        }
    }
}