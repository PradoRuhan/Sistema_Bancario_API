namespace Sistema_Bancario_API.Exceptions;

public class ContaNaoEncontradaException : Exception
{
    public ContaNaoEncontradaException(string message) : base(message) { }
}