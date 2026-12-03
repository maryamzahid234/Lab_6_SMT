namespace BankLoanPortal;

public static class SortedListGenericDemo
{
    public static void Run()
    {
        // SortedList<TKey, TValue>: typed key/value pairs kept sorted by key
        // Key = interest rate, Value = product category
        SortedList<double, string> byRate = new();

        foreach (LoanProduct p in LoanProduct.Catalogue())
            byRate.Add(p.Rate, p.Category);

        Console.WriteLine("Products ranked by interest rate (ascending):");
        foreach (KeyValuePair<double, string> pair in byRate)
            Console.WriteLine($"  {pair.Key,5:0.0}%  {pair.Value}");

        // Typed access by index through Keys / Values
        Console.WriteLine($"Lowest rate  : {byRate.Keys[0]}% ({byRate.Values[0]})");
        Console.WriteLine($"Highest rate : {byRate.Keys[^1]}% ({byRate.Values[^1]})");
    }
}
