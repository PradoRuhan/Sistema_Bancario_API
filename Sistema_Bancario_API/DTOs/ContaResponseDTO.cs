namespace Sistema_Bancario_API.DTOs;

public class ContaResponseDTO
{
    public ulong ContaId { get; set; }
    public string NumeroConta { get; set; } = string.Empty;
    public ulong ClienteId { get; set; }
    public string NomeTitular { get; set; } = string.Empty;
    public ushort TipoContaId { get; set; }
    public string TipoConta { get; set; } = string.Empty;
    public decimal TarifaSaque { get; set; }
    public decimal Saldo { get; set; }
    public decimal LimiteEspecial { get; set; }
    public decimal SaldoDisponivelTotal => Saldo + LimiteEspecial;
    public string Status { get; set; } = string.Empty;
    public DateTime DataAbertura { get; set; }
}