using System.Security.Claims;
using DesafioBanco.DTOs;
using DesafioBanco.Exceptions;
using DesafioBanco.Repositories;
using DesafioBanco.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DesafioBanco.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Exige Token JWT válido em todos os endpoints deste controller
public class ContasController : ControllerBase
{
    private readonly IBancoService _bancoService;
    private readonly IContaRepository _repository;

    public ContasController(IBancoService bancoService, IContaRepository repository)
    {
        _bancoService = bancoService;
        _repository = repository;
    }

    // Métodos auxiliares para ler quem está logado a partir do Token JWT
    private ulong ObterClienteIdLogado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return ulong.TryParse(claim, out var id) ? id : 0;
    }

    private bool EhGerente() => User.IsInRole("Gerente");

    // GET: api/contas
    [HttpGet]
    public async Task<IActionResult> ListarTodas()
    {
        // Gerente vê todas as contas; Cliente vê apenas as suas próprias contas
        if (EhGerente())
        {
            var todas = await _bancoService.ListarContasAsync();
            return Ok(todas);
        }

        var minhasContas = await _bancoService.ListarContasDoClienteAsync(ObterClienteIdLogado());
        return Ok(minhasContas);
    }

    // GET: api/contas/1
    [HttpGet("{id:long}")]
    public async Task<IActionResult> BuscarPorId(ulong id)
    {
        try
        {
            var conta = await _bancoService.BuscarContaPorIdAsync(id);

            if (!EhGerente() && conta.ClienteId != ObterClienteIdLogado())
                return StatusCode(403, new { erro = "Acesso negado: você só pode consultar sua própria conta." });

            return Ok(conta);
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    // GET: api/contas/clientes
    [HttpGet("clientes")]
    [Authorize(Roles = "Gerente")]
    public async Task<IActionResult> ListarClientes()
    {
        var clientes = await _repository.ObterTodosClientesAsync();
        var resultado = clientes.Select(c => new
        {
            c.ClienteId,
            c.Nome,
            c.Cpf,
            c.Email,
            c.Ativo
        });
        return Ok(resultado);
    }

    // GET: api/contas/tipos
    [HttpGet("tipos")]
    public async Task<IActionResult> ListarTiposConta()
    {
        var tipos = await _repository.ObterTodosTiposContaAsync();
        var resultado = tipos.Select(t => new
        {
            t.TipoContaId,
            t.Codigo,
            t.Nome,
            t.Descricao,
            t.TarifaSaque,
            t.TaxaRendimentoMensal,
            t.LimiteEspecialPadrao
        });
        return Ok(resultado);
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
            var conta = await _bancoService.BuscarContaPorIdAsync(id);
            if (!EhGerente() && conta.ClienteId != ObterClienteIdLogado())
                return StatusCode(403, new { erro = "Acesso negado: extrato disponível apenas para o titular." });

            var extrato = await _bancoService.ObterExtratoAsync(id);
            return Ok(extrato);
        }
        catch (ContaNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    // POST: api/contas (Apenas Gerente pode abrir novas contas)
    [HttpPost]
    [Authorize(Roles = "Gerente")]
    public async Task<IActionResult> CriarConta([FromBody] CriarContaDTO dto)
    {
        try
        {
            var contaCriada = await _bancoService.CriarContaAsync(dto);
            return CreatedAtAction(nameof(BuscarPorId), new { id = contaCriada.ContaId }, contaCriada);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // PUT: api/contas/1 (Apenas Gerente altera status ou limite especial)
    [HttpPut("{id:long}")]
    [Authorize(Roles = "Gerente")]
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

    // DELETE: api/contas/1 (Apenas Gerente exclui contas sem histórico)
    [HttpDelete("{id:long}")]
    [Authorize(Roles = "Gerente")]
    public async Task<IActionResult> ExcluirConta(ulong id)
    {
        try
        {
            await _bancoService.ExcluirContaAsync(id);
            return NoContent();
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
            var contaAlvo = await _bancoService.BuscarContaPorIdAsync(id);
            if (!EhGerente() && contaAlvo.ClienteId != ObterClienteIdLogado())
                return StatusCode(403, new { erro = "Acesso negado: você só pode depositar na sua própria conta." });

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
            var contaAlvo = await _bancoService.BuscarContaPorIdAsync(id);
            if (!EhGerente() && contaAlvo.ClienteId != ObterClienteIdLogado())
                return StatusCode(403, new { erro = "Acesso negado: você só pode sacar da sua própria conta." });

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
            var contaOrigem = await _bancoService.BuscarContaPorIdAsync(dto.ContaOrigemId);
            if (!EhGerente() && contaOrigem.ClienteId != ObterClienteIdLogado())
                return StatusCode(403, new { erro = "Acesso negado: você só pode transferir a partir da sua própria conta." });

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
            var contaAlvo = await _bancoService.BuscarContaPorIdAsync(id);
            if (!EhGerente() && contaAlvo.ClienteId != ObterClienteIdLogado())
                return StatusCode(403, new { erro = "Acesso negado: operação permitida apenas para o titular." });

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