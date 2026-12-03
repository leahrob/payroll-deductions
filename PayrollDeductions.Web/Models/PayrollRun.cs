using Microsoft.EntityFrameworkCore;

namespace PayrollDeductions.Web.Models;


public class PayrollRun
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    // first day of the month
    public DateOnly PayPeriod { get; set; } 
    [Precision(18, 2)] public decimal GrossPay { get; set; }
    [Precision(18, 2)] public decimal Paye { get; set; }
    [Precision(18, 2)] public decimal Nis { get; set; }
    [Precision(18, 2)] public decimal Nht { get; set; }
    [Precision(18, 2)] public decimal EducationTax { get; set; }

    public decimal NetPay => GrossPay - Paye - Nis - Nht - EducationTax;
}   