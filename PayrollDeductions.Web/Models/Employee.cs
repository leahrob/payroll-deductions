using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PayrollDeductions.Web.Models;


public class Employee
{
    public int Id { get; set; }

    [Required, RegularExpression(@"^\d{9}$", ErrorMessage = "TRN must be 9 digits")] 
    public string Trn { get; set; } = "";

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Precision(18, 2), Range(0, 100_000_000)]
    public decimal MonthlySalary { get; set; }

    public List<PayrollRun> PayrollRuns { get; set; } = [];
}
