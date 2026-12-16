// C# 15 preview. This is separate from the stable language features.
// A pointer may be declared and an address taken without an unsafe block.
int invoiceCode = 2026;
int* pointer = &invoiceCode;
Console.WriteLine($"Original code: {invoiceCode}");

// Access to pointed-to memory remains an unsafe operation.
int valueRead = unsafe(*pointer);
Console.WriteLine($"Code read through pointer: {valueRead}");

int[] batch = [10, 20, 30];
fixed (int* first = batch)
{
    Console.WriteLine($"First code in the batch: {unsafe(*first)}");
}
Console.WriteLine("Pointer declaration and memory access have different contracts.");
