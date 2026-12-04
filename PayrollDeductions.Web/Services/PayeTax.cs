namespace PayrollDeductions.Web.Services;

public class PayeTax(PayrollRates r): IDeduction
{
    public string Name => "PAYE";
    public decimal Calculate(DeductionInput i)
    {
        // monthly thresholds
        var threshold = r.PayeAnnualThreshold / 12;
        var higherThreshold = r.PayeHigherAnnualThreshold / 12;
        var taxableIncome = i.StatutoryIncome;

        if (taxableIncome <= threshold) return 0;

        var standardBand = Math.Min(taxableIncome, higherThreshold) - threshold;
        var higherBand = Math.Max(0, taxableIncome - higherThreshold);
        return Money.Round(standardBand * r.PayeRate + higherBand * r.PayeHigherRate);
    }
}