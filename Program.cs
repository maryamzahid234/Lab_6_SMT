using BankLoanPortal;

// Run one demo by name (e.g. "dotnet run -- list") or all of them
string choice = args.Length > 0 ? args[0].ToLower() : "all";

var demos = new (string Key, string Title, Action Run)[]
{
    ("list",       "List<T>",                    ListDemo.Run),
    ("dictionary", "Dictionary<TKey, TValue>",   DictionaryDemo.Run),
    ("sortedlist", "SortedList<TKey, TValue>",   SortedListGenericDemo.Run),
    ("stack",      "Stack<T>",                   StackGenericDemo.Run),
    ("queue",      "Queue<T>",                   QueueGenericDemo.Run),
    ("hashset",    "HashSet<T>",                 HashSetDemo.Run),
};

foreach (var demo in demos)
{
    if (choice != "all" && choice != demo.Key) continue;
    Console.WriteLine($"===== {demo.Title} (System.Collections.Generic) =====");
    demo.Run();
    Console.WriteLine();
}
