namespace PayrollDeductions.Web.Services;

public class Nis(PayrollRates r): IDeduction
{
    public string Name => "NIS";
    public decimal Calculate(DeductionInput i)
    {
        var monthlyCeiling = r.NisAnnualWageCeiling / 12;
        return Money.Round(Math.Min(i.GrossPay, monthlyCeiling) * r.NisRate);
    }
}