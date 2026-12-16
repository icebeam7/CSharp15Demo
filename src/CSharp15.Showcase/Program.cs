using CSharp15.Showcase;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("C# 15 · .NET 11 · Order and delivery demo");
Console.WriteLine($"Runtime: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");

if (args.Contains("--test", StringComparer.OrdinalIgnoreCase))
{
    Scenarios.SelfTest();
    return;
}
if (args.Contains("--all", StringComparer.OrdinalIgnoreCase))
{
    Scenarios.All();
    return;
}

while (true)
{
    Console.WriteLine("\n1 Collections   2 Unions             3 Closed hierarchies");
    Console.WriteLine("4 Indexers       5 Labeled flow       6 Interfaces");
    Console.WriteLine("7 All            8 Self-tests         0 Exit");
    Console.Write("Select an option: ");
    var selected = Console.ReadLine()?.Trim();
    switch (selected)
    {
        case "1": Scenarios.Collections(); break;
        case "2": Scenarios.Unions(); break;
        case "3": Scenarios.ClosedHierarchies(); break;
        case "4": Scenarios.Indexers(); break;
        case "5": Scenarios.LabeledFlow(); break;
        case "6": Scenarios.StaticInterface(); break;
        case "7": Scenarios.All(); break;
        case "8": Scenarios.SelfTest(); break;
        case "0": return;
        default: Console.WriteLine("Unrecognized option"); break;
    }
}
