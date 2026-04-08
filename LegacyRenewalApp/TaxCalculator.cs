namespace LegacyRenewalApp;

public interface ITaxCalculator
{
    decimal CalculateTax(string country, decimal taxBase);
}

public class TaxCalculator : ITaxCalculator
{
    public decimal CalculateTax(string country, decimal taxBase)
    {
        decimal taxRate = country switch
        {
            "Poland" => 0.23m,
            "Germany" => 0.19m,
            "Czech Republic" => 0.21m,
            "Norway" => 0.25m,
            _ => 0.20m
        };
        
        return taxBase * taxRate;
    }
}