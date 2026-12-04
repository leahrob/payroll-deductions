namespace PayrollDeductions.Web.Services;

using Microsoft.Extensions.Options;

public record PayrollResult(decimal GrossPay, decimal Nis, decimal Nht,
                            decimal EducationTax, decimal Paye)
{
    public decimal NetPay => GrossPay - Nis - Nht - EducationTax - Paye;
}

public class PayrollCalculator(IOptions<PayrollRates> options)
{
    private readonly PayrollRates r = options.Value;

    public PayrollResult CalculateTaxes(decimal grossPay)
    {
        // NIS first: PAYE and Education Tax depend on it
        var nis = new Nis(r).Calculate(new DeductionInput(grossPay, 0));
        var input = new DeductionInput(grossPay, nis);

        return new PayrollResult(
            grossPay,
            nis,
            new Nht(r).Calculate(input),
            new EducationTax(r).Calculate(input),
            new PayeTax(r).Calculate(input));
    }
}