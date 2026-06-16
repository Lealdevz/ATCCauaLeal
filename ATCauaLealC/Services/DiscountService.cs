namespace ATCauaLealC.Services;

public delegate decimal CalculateDelegate(decimal valor);

public class DiscountService
{
    public decimal ApplyTenPercentDiscount(decimal valor)
    {
        return valor * 0.90m;
    }
}