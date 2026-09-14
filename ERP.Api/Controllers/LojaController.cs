using ERP.Application.Loja;
using ERP.Application.ZHelpers.Constantes;
using ERP.Domain.DTOs.Loja;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LojaController : ControllerBase
    {
        private readonly ILojaService _lojaService;

        public LojaController(ILojaService lojaService)
        {
            _lojaService = lojaService;
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<LojaDto>> CriarLoja([FromBody] CriarLojaDto dto)
        {
            var loja = await _lojaService.CriarLojaAsync(dto);

            return CreatedAtAction(
                nameof(BuscarLojaPorId),
                new { id = loja.Id },
                loja);
        }

        [HttpGet("{id:long}")]
        [Authorize(Policy = Permissoes.AdmLojaListarTodasLojas)]
        public async Task<ActionResult<LojaDto>> BuscarLojaPorId(long id)
        {
            var loja = await _lojaService.BuscarLojaPorIdAsync(id);
            if (loja == null)
                return NotFound();
            return Ok(loja);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<List<LojaDto>>> ListarLojas()
        {
            var lojas = await _lojaService.ListarLojasAsync();

            return Ok(lojas);
        }

        [HttpPut("{id:long}")]
        //[Authorize(Policy = Permissoes.AdmLojaListarTodasLojas)]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<LojaDto>> AtualizarLoja( long id, [FromBody] AtualizarLojaDto dto)
        {
            var loja = await _lojaService.AtualizarLojaAsync(
                id,
                dto);

            return Ok(loja);
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RemoverLoja(
            long id)
        {
            await _lojaService.RemoverLojaAsync(id);

            return NoContent();
        }
    }
}