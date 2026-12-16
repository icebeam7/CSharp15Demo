namespace CSharp15.Showcase;

public sealed record Order(int Id, string Customer, decimal Total, string Region);
public sealed record PaymentApproved(string AuthorizationCode);
public sealed record PaymentDeclined(string Reason);
public sealed record PaymentPending(DateTimeOffset ReviewAt);

// C# 15: the cases are explicit, not boxed as object/dynamic.
public union PaymentResult(PaymentApproved, PaymentDeclined, PaymentPending);

// C# 15: closed = only types in this assembly can derive directly from DeliveryStatus.
public closed record class DeliveryStatus;
public sealed record Preparing : DeliveryStatus;
public sealed record OnTheWay(string Driver, int MinutesAway) : DeliveryStatus;
public sealed record Delivered(DateTimeOffset At) : DeliveryStatus;

public interface IInvoiceMath
{
    // Non-virtual static interface helper: no implementing class is required.
    public static decimal ApplyVat(decimal subtotal, decimal rate) =>
        decimal.Round(subtotal * (1m + rate), 2);
}
