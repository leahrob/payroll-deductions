namespace PayrollDeductions.Web.Services;

public class EducationTax(PayrollRates r): IDeduction
{
    public string Name => "Education Tax";
    public decimal Calculate(DeductionInput i)
    {
        return Money.Round(i.StatutoryIncome * r.EducationTaxRate);

    }
}