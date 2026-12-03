namespace BankLoanPortal;

public static class DictionaryDemo
{
    public static void Run()
    {
        // Dictionary<TKey, TValue>: generic hash table
        // Key = product code (string), Value = LoanProduct
        Dictionary<string, LoanProduct> byCode =
            LoanProduct.Catalogue().ToDictionary(p => p.Code);

        Console.WriteLine($"Count = {byCode.Count}");

        // Direct typed access by key
        LoanProduct car = byCode["CAR-01"];
        car.Rate = 13.0;                         // admin updates the rate (UC-04)
        Console.WriteLine($"byCode[\"CAR-01\"] -> {car}");

        // Safe lookup without exceptions
        if (byCode.TryGetValue("GLD-01", out LoanProduct? gold))
            Console.WriteLine(gold);
        else
            Console.WriteLine("TryGetValue(\"GLD-01\") -> not found");

        // Adding a duplicate key is rejected
        bool added = byCode.TryAdd("CAR-01", new LoanProduct { Code = "CAR-01" });
        Console.WriteLine($"TryAdd duplicate CAR-01 -> {added}");

        Console.WriteLine("All keys: " + string.Join(", ", byCode.Keys));
    }
}
