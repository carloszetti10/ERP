using ERP.Application.Funcionario;
using ERP.Application.ZDTOS.Funcionario;
using ERP.Application.ZDTOS.Funcionario.Filtro;
using ERP.Application.ZHelpers.Constantes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace OS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class FuncionarioController : ControllerBase
    {

        //private readonly IFuncionarioRepository _repository;
        private readonly IFuncionarioService _service;

        public FuncionarioController(
            IFuncionarioService service)
        {
            _service = service;
        }


        [HttpPost]
        //[Authorize(Policy = Permissoes.FuncionarioCriar)]
        public async Task<IActionResult> Criar([FromBody]CriarFuncionarioDto dto)
        {
            var funcionarioCriado = await _service.Criar(dto);
            return CreatedAtAction(
                nameof(GetPorId),
                new { id = funcionarioCriado.Id }, funcionarioCriado);
        }

        [HttpGet("{id}")]
        //[Authorize(Policy = Permissoes.FuncionarioVisualizar)]
        public async Task<IActionResult> GetPorId(int id)
        {
            var f = await _service.BuscarPorId(id);
            return Ok(f);
        }

        //[HttpGet]
        ////[Authorize(Policy = Permissoes.FuncionarioVisualizar)]
        //public async Task<IActionResult> Listar()
        //{
        //    var funcionarios = await _service.Listar();
        //    return Ok(funcionarios);
        //}

        //[HttpGet("paginado")]
        ////[Authorize(Policy = Permissoes.FuncionarioVisualizar)]
        //public async Task<IActionResult> ListarPaginado([FromQuery] FiltroFuncionarioDto filtro)
        //{
        //    var fun = await _service.ListarPaginado(filtro);
        //    return Ok(fun);
        //}

        //[HttpPut("{id}")]
        ////[Authorize(Policy = Permissoes.FuncionarioAtualizar)]
        //public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarFuncionarioDto dto)
        //{
        //    var funcionarioAtualizado = await _service.Atualizar(id, dto);
        //    return Ok(funcionarioAtualizado);
        //}

        //[HttpDelete("{id}")]
        ////[Authorize(Policy = Permissoes.FuncionarioExcluir)]
        //public async Task<IActionResult> Remover(int id)
        //{
        //    await _service.Remover(id);
        //    return NoContent();
        //}

    }
}