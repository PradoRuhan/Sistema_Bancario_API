using Sistema_Bancario_API.DTOs;

namespace Sistema_Bancario_API.Services;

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
    Task<List<MovimentacaoResponseDTO>> ObterExtratoAsync(ulong contaId);
}