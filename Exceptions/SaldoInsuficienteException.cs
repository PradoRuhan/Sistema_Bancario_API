namespace DesafioBanco.Exceptions;

public class SaldoInsuficienteException : Exception
{
    public SaldoInsuficienteException(string message) : base(message) { }
}