// Task 1: Complexity
// Що зробити:
// 1) Спростити Validate (розбити на кроки).
// 2) Порахувати Cyclomatic/Cognitive до і після.
// 3) Додати quality gate.

var checker = new TextChecker();
Console.WriteLine(checker.Validate("ab1!"));

public class TextChecker
{
    // BEFORE (складний варіант)
    // Cyclomatic Complexity: 6 (1 base + 5 if statements)
    // Cognitive Complexity: 5 (5 if statements, no nesting)
    public string ValidateBefore(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "Empty";
        if (text.Length < 5) return "Too short";
        if (text.Length > 100) return "Too long";
        if (text.Any(char.IsDigit)) return "Has digits";
        if (text.Any(char.IsPunctuation)) return "Has punctuation";
        return "OK";
    }

    // AFTER (декомпозиція на спеціалізовані методи)
    // Cyclomatic Complexity: 2 (головний метод)
    // Cognitive Complexity: 1 (головний метод)
    public string Validate(string text)
    {
        if (IsEmpty(text)) return "Empty";
        if (IsTooShort(text)) return "Too short";
        if (IsTooLong(text)) return "Too long";
        if (HasDigits(text)) return "Has digits";
        if (HasPunctuation(text)) return "Has punctuation";
        return "OK";
    }

    private bool IsEmpty(string text) => string.IsNullOrWhiteSpace(text);
    private bool IsTooShort(string text) => text.Length < 5;
    private bool IsTooLong(string text) => text.Length > 100;
    private bool HasDigits(string text) => text.Any(char.IsDigit);
    private bool HasPunctuation(string text) => text.Any(char.IsPunctuation);
}
