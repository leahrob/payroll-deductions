namespace PayrollDeductions.Web.Services;

public class Nht(PayrollRates r): IDeduction
{
    public string Name => "NHT";
    public decimal Calculate(DeductionInput i)
    {
        return Money.Round(i.GrossPay * r.NhtRate);
    }
}