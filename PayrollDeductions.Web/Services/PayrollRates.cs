namespace PayrollDeductions.Web.Services;

public class PayrollRates
{
    public decimal NisRate { get; set; }
    public decimal NisAnnualWageCeiling { get; set; }
    public decimal NhtRate { get; set; }
    public decimal EducationTaxRate { get; set; }
    public decimal PayeAnnualThreshold { get; set; }
    public decimal PayeRate { get; set; }
    public decimal PayeHigherAnnualThreshold { get; set; }
    public decimal PayeHigherRate { get; set; }
}