using DesafioBanco.DTOs;
using DesafioBanco.Exceptions;
using DesafioBanco.Repositories;
using DesafioBanco.Services;
using Microsoft.AspNetCore.Mvc;

namespace DesafioBanco.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContasController : ControllerBase
{
    private readonly IBancoService _bancoService;
    private readonly IContaRepository _repository;

    public ContasController(IBancoService bancoService, IContaRepository repository)
    {
        _bancoService = bancoService;
        _repository = repository;
    }

    // GET: api/contas
    [HttpGet]
    public async Task<IActionResult> ListarTodas()
    {
        var contas = await _bancoService.ListarContasAsync();
        return Ok(contas); // 200 OK
    }

    // GET: api/contas/1
    [HttpGet("{id:long}")]
    public async Task<IActionResult> BuscarPorId(ulong id)
    {
        try
        {
            var conta = await _bancoService.BuscarContaPorIdAsync(id);
            return Ok(conta);
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message }); // 404 Not Found
        }
    }

    // GET: api/contas/clientes
    [HttpGet("clientes")]
    public async Task<IActionResult> ListarClientes()
    {
        var clientes = await _repository.ObterTodosClientesAsync();
        return Ok(clientes);
    }

    // GET: api/contas/tipos
    [HttpGet("tipos")]
    public async Task<IActionResult> ListarTiposConta()
    {
        var tipos = await _repository.ObterTodosTiposContaAsync();
        return Ok(tipos);
    }

    // GET: api/contas/1/extrato
    [HttpGet("{id:long}/extrato")]
    public async Task<IActionResult> ObterExtrato(ulong id)
    {
        try
        {
            var extrato = await _bancoService.ObterExtratoAsync(id);
            return Ok(extrato);
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    // POST: api/contas
    [HttpPost]
    public async Task<IActionResult> CriarConta([FromBody] CriarContaDTO dto)
    {
        try
        {
            var contaCriada = await _bancoService.CriarContaAsync(dto);
            return CreatedAtAction(nameof(BuscarPorId), new { id = contaCriada.ContaId }, contaCriada); // 201 Created
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { erro = ex.Message }); // 400 Bad Request
        }
    }

    // PUT: api/contas/1
    [HttpPut("{id:long}")]
    public async Task<IActionResult> AtualizarConta(ulong id, [FromBody] AtualizarContaDTO dto)
    {
        try
        {
            var contaAtualizada = await _bancoService.AtualizarContaAsync(id, dto);
            return Ok(contaAtualizada);
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // DELETE: api/contas/1
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> ExcluirConta(ulong id)
    {
        try
        {
            await _bancoService.ExcluirContaAsync(id);
            return NoContent(); // 204 No Content
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // POST: api/contas/1/depositar
    [HttpPost("{id:long}/depositar")]
    public async Task<IActionResult> Depositar(ulong id, [FromBody] OperacaoValorDTO dto)
    {
        try
        {
            var conta = await _bancoService.DepositarAsync(id, dto);
            return Ok(new { mensagem = "Depósito realizado com sucesso!", conta });
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // POST: api/contas/1/sacar
    [HttpPost("{id:long}/sacar")]
    public async Task<IActionResult> Sacar(ulong id, [FromBody] OperacaoValorDTO dto)
    {
        try
        {
            var conta = await _bancoService.SacarAsync(id, dto);
            return Ok(new { mensagem = "Saque realizado com sucesso!", conta });
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (Exception ex) when (ex is SaldoInsuficienteException or InvalidOperationException)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // POST: api/contas/transferir
    [HttpPost("transferir")]
    public async Task<IActionResult> Transferir([FromBody] TransferenciaDTO dto)
    {
        try
        {
            await _bancoService.TransferirAsync(dto);
            return Ok(new { mensagem = "Transferência realizada com sucesso!" });
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (Exception ex) when (ex is SaldoInsuficienteException or InvalidOperationException)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // POST: api/contas/2/rendimento
    [HttpPost("{id:long}/rendimento")]
    public async Task<IActionResult> AplicarRendimento(ulong id)
    {
        try
        {
            var conta = await _bancoService.AplicarRendimentoAsync(id);
            return Ok(new { mensagem = "Rendimento aplicado com sucesso!", conta });
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }
}