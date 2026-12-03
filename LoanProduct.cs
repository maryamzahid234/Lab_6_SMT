namespace BankLoanPortal;

// Strongly typed domain class stored in every generic collection
public class LoanProduct
{
    public string Code { get; init; } = "";
    public string Category { get; init; } = "";
    public double Rate { get; set; }
    public int TermMonths { get; init; }
    public bool IsActive { get; set; } = true;

    public override string ToString() =>
        $"{Code,-7} {Category,-9} {Rate,5:0.0}%  {TermMonths,3} months  {(IsActive ? "Active" : "Inactive")}";

    // Sample catalogue reused by every demo
    public static List<LoanProduct> Catalogue() => new()
    {
        new() { Code = "CAR-01", Category = "Car",      Rate = 14.5, TermMonths = 60 },
        new() { Code = "BIK-01", Category = "Bike",     Rate = 16.0, TermMonths = 24 },
        new() { Code = "HSE-01", Category = "House",    Rate = 11.0, TermMonths = 240 },
        new() { Code = "PRP-01", Category = "Property", Rate = 12.5, TermMonths = 180 },
        new() { Code = "BUS-01", Category = "Business", Rate = 15.0, TermMonths = 84, IsActive = false },
        new() { Code = "MON-01", Category = "Monetary", Rate = 18.0, TermMonths = 12 },
    };
}
