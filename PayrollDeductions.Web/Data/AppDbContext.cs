using Microsoft.EntityFrameworkCore;
using PayrollDeductions.Web.Models;

namespace PayrollDeductions.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<PayrollRun> PayrollRuns => Set<PayrollRun>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Employee>().HasIndex(e => e.Trn).IsUnique();
        b.Entity<PayrollRun>().HasIndex(p => new { p.EmployeeId, p.PayPeriod }).IsUnique();
    }
}