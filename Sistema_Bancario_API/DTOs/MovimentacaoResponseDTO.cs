namespace Sistema_Bancario_API.DTOs;

public class MovimentacaoResponseDTO
{
    public ulong MovimentacaoId { get; set; }
    public ulong ContaId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal? SaldoApos { get; set; }
    public string? Descricao { get; set; }
    public DateTime DataMovimentacao { get; set; }
}