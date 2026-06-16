using ATCauaLealC.Models;
using ATCauaLealC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATCauaLealC.Pages;

public class SimularReservaModel : PageModel
{
    private readonly ReservaCalculationService _reservaCalculationService;
    private readonly LogService _logService;

    public SimularReservaModel(ReservaCalculationService reservaCalculationService, LogService logService)
    {
        _reservaCalculationService = reservaCalculationService;
        _logService = logService;
    }

    [BindProperty]
    public int QuantidadeParticipantes { get; set; }

    [BindProperty]
    public decimal PrecoPacote { get; set; }

    [BindProperty]
    public int QuantidadeReservas { get; set; }

    [BindProperty]
    public int CapacidadeMaxima { get; set; }

    public decimal? ValorTotal { get; set; }
    public string? AlertaCapacidade { get; set; }
    public List<string> Logs { get; set; } = new();

    public void OnGet()
    {
    }

    public void OnPost()
    {
        ValorTotal = _reservaCalculationService.CalcularValor(QuantidadeParticipantes, PrecoPacote);

        var reserva = new Reserva();

        reserva.CapacityReached += mensagem =>
        {
            AlertaCapacidade = mensagem;
            Console.WriteLine(mensagem);
        };

        reserva.VerificarCapacidade(QuantidadeReservas, CapacidadeMaxima);

        _logService.RegistrarLog("Simulacao de reserva realizada.");
        Logs = _logService.Logs;
    }
}
