// Task 4: Duplication
// Що зробити:
// 1) Винести повторювану логіку sanitize в shared helper.
// 2) Порахувати duplicate lines/ratio до і після.
// 3) Додати quality gate.

var processor = new ReportProcessor();
Console.WriteLine(processor.BuildInvoice("  Invoice #1001  "));
Console.WriteLine(processor.BuildReceipt("  Receipt #2002  "));

// BEFORE версія (закоментована для порівняння)
/*
public class ReportProcessorBefore
{
    public string BuildInvoice(string raw)
    {
        // BEFORE: дублювання №1
        // Duplicate lines: 1 (sanitize логіка)
        var cleaned = raw.Trim().ToLowerInvariant().Replace("#", "№");
        return $"Invoice: {cleaned}";
    }

    public string BuildReceipt(string raw)
    {
        // BEFORE: дублювання №2
        // Duplicate lines: 1 (та сама sanitize логіка)
        var cleaned = raw.Trim().ToLowerInvariant().Replace("#", "№");
        return $"Receipt: {cleaned}";
    }
}
// Total lines: 8
// Duplicate lines: 2
// Duplicate ratio: 2/8 = 25%
*/

// AFTER: винесення дублікату в shared helper
public class ReportProcessor
{
    public string BuildInvoice(string raw)
    {
        var cleaned = Sanitize(raw);
        return $"Invoice: {cleaned}";
    }

    public string BuildReceipt(string raw)
    {
        var cleaned = Sanitize(raw);
        return $"Receipt: {cleaned}";
    }

    private string Sanitize(string input)
    {
        return input.Trim().ToLowerInvariant().Replace("#", "№");
    }
}
// Total lines: 12
// Duplicate lines: 0
// Duplicate ratio: 0/12 = 0%
