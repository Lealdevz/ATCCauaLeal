using System.ComponentModel.DataAnnotations;
using ATCauaLealC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ATCauaLealC.Pages;

public class CalcularDescontoModel : PageModel
{
    private readonly DiscountService _discountService;

    public CalcularDescontoModel(DiscountService discountService)
    {
        _discountService = discountService;
    }

    [BindProperty]
    [Range(0.01, double.MaxValue, ErrorMessage = "Informe um valor maior que zero.")]
    [Display(Name = "Valor do pacote")]
    public decimal ValorEntrada { get; set; }

    public decimal? ValorComDesconto { get; set; }

    public void OnGet()
    {
    }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        CalculateDelegate calcularDesconto = _discountService.ApplyTenPercentDiscount;
        ValorComDesconto = calcularDesconto(ValorEntrada);
    }
}
