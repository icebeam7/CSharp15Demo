namespace CSharp15.Showcase;

public static class Scenarios
{
    public static void Collections()
    {
        Header("1. Collection expression arguments — orders and customers");
        string[] importedCustomers = ["Ana", "ANA", "Luis", "ana", "Marta"];
        List<string> importBuffer = [with(capacity: importedCustomers.Length * 2), .. importedCustomers];
        HashSet<string> uniqueCustomers = [with(StringComparer.OrdinalIgnoreCase), .. importedCustomers];
        Console.WriteLine($"Imported records: {importBuffer.Count}; reserved capacity: {importBuffer.Capacity}");
        Console.WriteLine($"Unique customers (case-insensitive): {string.Join(", ", uniqueCustomers.Order())}");
    }

    public static string DescribePayment(PaymentResult result) => result switch
    {
        PaymentApproved ok => $"APPROVED · authorization: {ok.AuthorizationCode}",
        PaymentDeclined rejected => $"DECLINED · reason: {rejected.Reason}",
        PaymentPending pending => $"PENDING · review: {pending.ReviewAt:HH:mm}"
    };

    public static void Unions()
    {
        Header("2. Union types — payment gateway results");
        PaymentResult[] results = [
            new PaymentApproved("AUTH-7781"),
            new PaymentDeclined("Insufficient funds"),
            new PaymentPending(new DateTimeOffset(2026, 12, 5, 14, 30, 0, TimeSpan.Zero))
        ];
        foreach (PaymentResult result in results) Console.WriteLine(DescribePayment(result));
        Console.WriteLine("Live test: comment out a switch branch and observe the exhaustiveness diagnostic.");
    }

    public static string DescribeDelivery(DeliveryStatus status) => status switch
    {
        Preparing => "Preparing in the warehouse",
        OnTheWay(var driver, var minutes) => $"On the way · {driver}, ETA {minutes} min",
        Delivered(var at) => $"Delivered at {at:HH:mm}"
    };

    public static void ClosedHierarchies()
    {
        Header("3. Closed hierarchies — delivery statuses");
        DeliveryStatus[] statuses = [
            new Preparing(), new OnTheWay("Diana", 12),
            new Delivered(new DateTimeOffset(2026, 12, 5, 11, 45, 0, TimeSpan.Zero))
        ];
        foreach (var status in statuses) Console.WriteLine(DescribeDelivery(status));
        Console.WriteLine("Live test: add a new descendant of DeliveryStatus and rebuild.");
    }

    public static void Indexers()
    {
        Header("4. Extension indexers — query an order by position");
        IEnumerable<Order> orders = SampleOrders();
        Console.WriteLine($"orders[1]: #{orders[1].Id}, customer {orders[1].Customer}, total {orders[1].Total:C}");
        Console.WriteLine("The receiver is IEnumerable<Order>, which does not declare this indexer.");
        Console.WriteLine("Note: ElementAt may traverse the sequence; it is not O(1) access in general.");
    }

    // Searches a two-dimensional stock grid for the first available warehouse cell.
    public static (int Row, int Col)? FindStock(int[,] units)
    {
        outer: for (int row = 0; row < units.GetLength(0); row++)
        {
            for (int col = 0; col < units.GetLength(1); col++)
            {
                // -1 marks an unavailable aisle. Skip the remainder of this row.
                if (units[row, col] < 0) continue outer;
                if (units[row, col] >= 5)
                {
                    return (row, col);
                }
            }
        }
        return null;
    }

    // Show labeled break separately because FindStock returns at the match.
    public static int CountRowsUntilTarget(int[,] units, int target)
    {
        int checkedRows = 0;
        scan: for (int row = 0; row < units.GetLength(0); row++)
        {
            checkedRows++;
            for (int col = 0; col < units.GetLength(1); col++)
                if (units[row, col] == target) break scan;
        }
        return checkedRows;
    }

    public static void LabeledFlow()
    {
        Header("5. Labeled break/continue — inventory search");
        int[,] stock = { { 1, -1, 25 }, { 0, 3, 7 }, { 8, 0, 0 } };
        var found = FindStock(stock);
        Console.WriteLine(found is null ? "No inventory found" : $"First valid location: [{found.Value.Row}, {found.Value.Col}]");
        Console.WriteLine($"Rows examined before finding 7: {CountRowsUntilTarget(stock, 7)}");
        Console.WriteLine("continue outer skips the rest of a blocked aisle; break scan exits both loops.");
    }

    public static void StaticInterface()
    {
        Header("6. Static interface members — VAT calculation");
        decimal net = 125.50m;
        decimal gross = IInvoiceMath.ApplyVat(net, 0.16m);
        Console.WriteLine($"Net amount: {net:C}; with 16% VAT: {gross:C}");
        Console.WriteLine("A non-virtual static helper method declared in an interface.");
        Console.WriteLine("The new feature is compatibility with older runtimes, not the static method itself.");
    }

    public static List<Order> SampleOrders() =>
    [new(1001, "Ana", 450m, "North"),
     new(1002, "Luis", 199m, "Central"),
     new(1003, "Marta", 630m, "South")];

    public static void All()
    {
        Collections(); Unions(); ClosedHierarchies(); Indexers(); LabeledFlow(); StaticInterface();
    }

    public static void SelfTest()
    {
        Assert(DescribePayment(new PaymentApproved("A1")).Contains("APPROVED"), "approved union");
        Assert(DescribePayment(new PaymentDeclined("declined")).Contains("DECLINED"), "declined union");
        Assert(DescribeDelivery(new Preparing()) == "Preparing in the warehouse", "closed hierarchy");
        IEnumerable<Order> orders = SampleOrders();
        Assert(orders[1].Id == 1002, "extension indexer");
        int[,] grid = { { -1, 10 }, { 0, 7 } };
        Assert(FindStock(grid) == (1, 1), "labeled continue");
        Assert(CountRowsUntilTarget(grid, 7) == 2, "labeled break");
        Assert(IInvoiceMath.ApplyVat(100m, 0.16m) == 116m, "static interface helper");
        HashSet<string> normalized = [with(StringComparer.OrdinalIgnoreCase), "Ana", "ANA"];
        Assert(normalized.Count == 1, "collection with comparer");
        Console.WriteLine("8 checks passed ✔");
    }

    static void Assert(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException($"Test failed: {name}");
        Console.WriteLine($"OK · {name}");
    }

    static void Header(string title) => Console.WriteLine($"\n=== {title} ===");
}
