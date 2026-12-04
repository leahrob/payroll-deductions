namespace PayrollDeductions.Web.Services;

public record DeductionInput(decimal GrossPay, decimal Nis)
{
    // PAYE and Education Tax are charged on statutory income
    public decimal StatutoryIncome => GrossPay - Nis;
}

public interface IDeduction
{
    string Name { get; }
    decimal Calculate(DeductionInput input);
}

public static class Money
{
    public static decimal Round(decimal amount) =>
        Math.Round(amount, 2, MidpointRounding.AwayFromZero);
}