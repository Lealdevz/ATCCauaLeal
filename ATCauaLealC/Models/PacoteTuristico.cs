using System.ComponentModel.DataAnnotations;

namespace ATCauaLealC.Models;

public class PacoteTuristico
{
    public int Id { get; set; }
    [Required(ErrorMessage = "O título é obrigatório")]
    [MinLength(3, ErrorMessage = "O título deve ter pelo menos 3 caracteres")]
    public string Titulo { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public int CapacidadeMaxima { get; set; }
    public decimal Preco { get; set; }
    public List<CidadeDestino> Destinos { get; set; } = new();
    public List<Reserva> Reservas { get; set; } = new();
}
