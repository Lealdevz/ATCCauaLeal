namespace ATCauaLealC.Services;

public class ReservaCalculationService
{
    public decimal CalcularValor(int quantidadeParticipantes, decimal precoPacote)
    {
        Func<int, decimal, decimal> calcularTotal =
            (quantidade, preco) => quantidade * preco;

        return calcularTotal(quantidadeParticipantes, precoPacote);
    }
}