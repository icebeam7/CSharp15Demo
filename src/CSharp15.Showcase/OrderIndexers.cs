namespace CSharp15.Showcase;

public static class OrderIndexers
{
    // C# 15 extension indexer: no need to change the IEnumerable<Order> type.
    extension(IEnumerable<Order> orders)
    {
        public Order this[int index] => orders.ElementAt(index);
    }
}
