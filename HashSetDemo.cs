namespace BankLoanPortal;

public static class HashSetDemo
{
    public static void Run()
    {
        // HashSet<T>: unique values only - perfect for "two DISTINCT officers"
        HashSet<string> assignedOfficers = new();

        string[] picks = { "LO-Ahmed", "LO-Ahmed", "LO-Sara" };
        foreach (string officer in picks)
        {
            bool added = assignedOfficers.Add(officer);
            Console.WriteLine($"Add({officer,-9}) -> {(added ? "assigned" : "rejected: duplicate")}");
        }

        Console.WriteLine($"Distinct officers = {assignedOfficers.Count} " +
                          $"(valid for dual verification: {assignedOfficers.Count == 2})");
    }
}
