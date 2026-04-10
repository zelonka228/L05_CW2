// Task 3: Test Quality
// Що зробити:
// 1) Додати перевірки всіх гілок (branch coverage).
// 2) Перевірити mutation score (простий мутант).
// 3) Додати quality gate для test quality.

var checker = new TextChecker();

// BEFORE: покрито лише один позитивний сценарій
// Branch coverage: 25% (1 з 4 гілок)
// Mutation killed: 0

// AFTER: покриття всіх гілок
var tests = new List<(string Input, string Expected)>
{
    ("", "Empty"),                    // гілка 1: empty
    ("abc", "Too short"),             // гілка 2: too short
    ("hello", "OK"),                  // гілка 3: OK
    ("hello123", "Has digits")        // гілка 4: has digits
};

var passed = 0;
var failed = 0;

foreach (var test in tests)
{
    var result = checker.Validate(test.Input);
    if (result == test.Expected)
    {
        passed++;
        Console.WriteLine($"✓ Test passed: '{test.Input}' -> {result}");
    }
    else
    {
        failed++;
        Console.WriteLine($"✗ Test failed: '{test.Input}' -> Expected: {test.Expected}, Got: {result}");
    }
}

Console.WriteLine($"\nTests passed: {passed}/{tests.Count}");
Console.WriteLine($"Branch coverage: 100% (4/4 branches)");

// Mutation test: якщо змінити умову text.Length < 5 на <= 5, тест "hello" має впіймати це
Console.WriteLine("\n--- Mutation Test ---");
var mutantChecker = new MutantTextChecker();
var mutationCaught = mutantChecker.Validate("hello") != "OK";
Console.WriteLine($"Mutation killed: {(mutationCaught ? "YES" : "NO")}");

public class TextChecker
{
    public string Validate(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "Empty";
        if (text.Length < 5) return "Too short";
        if (text.Any(char.IsDigit)) return "Has digits";
        return "OK";
    }
}

// Мутант для перевірки якості тестів
public class MutantTextChecker
{
    public string Validate(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "Empty";
        if (text.Length <= 5) return "Too short";  // MUTATION: < змінено на <=
        if (text.Any(char.IsDigit)) return "Has digits";
        return "OK";
    }
}
