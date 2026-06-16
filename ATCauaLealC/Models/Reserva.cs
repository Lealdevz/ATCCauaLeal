namespace ATCauaLealC.Models;

public class Reserva
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico PacoteTuristico { get; set; } = null!;
    public DateTime DataReserva { get; set; }

    public delegate void CapacityReachedDelegate(string mensagem);
    public event CapacityReachedDelegate? CapacityReached;

    public void VerificarCapacidade(int quantidadeReservas, int capacidadeMaxima)
    {
        if (quantidadeReservas >= capacidadeMaxima)
        {
            CapacityReached?.Invoke("Capacidade máxima do pacote atingida");
        }
    }
}
