# 7 C# 15 features in just 30 minutes — demo

**Scenario:** a simplified ordering, payment, warehouse, and delivery system. 

## Requirements

- .NET 11 SDK (`dotnet --version` must show 11.x)
- An editor with C# 15 support and the Roslyn compiler from .NET 11 SDK

The projects target `net11.0`. The main project sets `LangVersion=15.0`. The memory-safety project uses `preview` and an additional feature flag.

## Quick start

From the repository folder:

```bash
dotnet --info
dotnet run --project src/CSharp15.Showcase
```

The menu lets you run each feature separately. To run without interaction:

```bash
dotnet run --project src/CSharp15.Showcase -- --all
dotnet run --project src/CSharp15.Showcase -- --test
```

Memory-safety preview (independent of the main project):

```bash
dotnet run --project src/CSharp15.MemoryPreview
```

## Suggested experiments

1. In `DescribePayment`, comment out the `PaymentPending` branch and rebuild. Observe the exhaustiveness diagnostic, then restore the branch.

2. Add a new type derived from `DeliveryStatus` in `Models.cs` and observe that the exhaustive `switch` expressions require attention, then restore the original code.

3. In `Collections`, replace the `OrdinalIgnoreCase` comparer with the default comparer and compare the number of unique customers.

4. In `FindStock`, change `continue outer` to `continue` and observe why a blocked aisle should not continue being explored.

5. In `OrderIndexers`, explain that `ElementAt` can have linear cost: syntactic sugar does not turn an enumerable into a list.

6. Run the memory-safety project only after understanding that it is a **preview feature**.
