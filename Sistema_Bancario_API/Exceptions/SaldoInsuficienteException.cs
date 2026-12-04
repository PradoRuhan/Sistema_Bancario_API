namespace Sistema_Bancario_API.Exceptions;

public class SaldoInsuficienteException : Exception
{
    public SaldoInsuficienteException(string message) : base(message) { }
}