namespace BankLoanPortal;

public static class ListDemo
{
    public static void Run()
    {
        // List<T>: type-safe dynamic array - only LoanProduct objects allowed
        List<LoanProduct> products = LoanProduct.Catalogue();
        // products.Add("Car Loan");   // compile-time error: string is not LoanProduct

        Console.WriteLine($"Count = {products.Count}");

        // No casting needed - the element type is known at compile time
        LoanProduct first = products[0];
        Console.WriteLine($"products[0] -> {first}");

        // LINQ: active products ordered by interest rate
        var cheapest = products.Where(p => p.IsActive)
                               .OrderBy(p => p.Rate)
                               .Take(3);
        Console.WriteLine("Three cheapest active products:");
        foreach (LoanProduct p in cheapest)
            Console.WriteLine($"  {p}");

        // Find / RemoveAll with predicates
        LoanProduct? house = products.Find(p => p.Category == "House");
        Console.WriteLine($"Find(House) -> {house?.Code}");
        int removed = products.RemoveAll(p => !p.IsActive);
        Console.WriteLine($"RemoveAll(inactive) removed {removed}; Count = {products.Count}");
    }
}
