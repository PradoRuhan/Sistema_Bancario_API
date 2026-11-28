using DesafioBanco.DTOs;
using DesafioBanco.Models;

namespace DesafioBanco.Services;

public interface IBancoService
{
    Task<List<ContaResponseDTO>> ListarContasAsync();
    Task<ContaResponseDTO> BuscarContaPorIdAsync(ulong id);
    Task<List<ContaResponseDTO>> ListarContasDoClienteAsync(ulong clienteId);
    Task<ContaResponseDTO> CriarContaAsync(CriarContaDTO dto);
    Task<ContaResponseDTO> AtualizarContaAsync(ulong id, AtualizarContaDTO dto);
    Task ExcluirContaAsync(ulong id);

    Task<ContaResponseDTO> DepositarAsync(ulong contaId, OperacaoValorDTO dto);
    Task<ContaResponseDTO> SacarAsync(ulong contaId, OperacaoValorDTO dto);
    Task TransferirAsync(TransferenciaDTO dto);
    Task<ContaResponseDTO> AplicarRendimentoAsync(ulong contaId);
    Task<List<Movimentacao>> ObterExtratoAsync(ulong contaId);
}