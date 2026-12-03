namespace BankLoanPortal;

public record StatusChange(int AppId, string From, string To);

public static class StackGenericDemo
{
    public static void Run()
    {
        // Stack<T>: typed LIFO - stores StatusChange records for undo
        Stack<StatusChange> undo = new();
        undo.Push(new StatusChange(101, "Pending", "Under Review"));
        undo.Push(new StatusChange(101, "Under Review", "Approved"));

        Console.WriteLine($"Peek() -> {undo.Peek()}");
        StatusChange last = undo.Pop();          // no cast needed
        Console.WriteLine($"Pop()  -> undo '{last.To}', restore '{last.From}'");
        Console.WriteLine($"Remaining: {undo.Count}");
    }
}

public static class QueueGenericDemo
{
    public static void Run()
    {
        // Queue<T>: typed FIFO - repayment receipts processed in order
        Queue<(int AppId, decimal Amount)> receipts = new();
        receipts.Enqueue((101, 55_000));
        receipts.Enqueue((102, 120_000));
        receipts.Enqueue((101, 55_000));

        decimal total = 0;
        while (receipts.TryDequeue(out var r))
        {
            total += r.Amount;
            Console.WriteLine($"Dequeue -> APP-{r.AppId} paid Rs. {r.Amount:N0}");
        }
        Console.WriteLine($"Total logged in Payment Log: Rs. {total:N0}");
    }
}
