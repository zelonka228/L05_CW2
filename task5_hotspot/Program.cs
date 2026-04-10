// Task 5: Hotspot
// Що зробити:
// 1) Порахувати hotspot score = churn * defects.
// 2) Визначити модуль з найвищим ризиком.
// 3) Додати quality gate для пріоритету рефакторингу.

var modules = new List<ModuleStat>
{
    new("Parser", 18, 4),
    new("PluginLoader", 9, 6),
    new("ReportBuilder", 21, 2),
    new("ConfigResolver", 12, 5)
};

Console.WriteLine("=== Hotspot Analysis ===\n");

// BEFORE: ручний підрахунок без автоматичного визначення top hotspot
/*
foreach (var module in modules)
{
    var score = module.Churn * module.Defects;
    Console.WriteLine($"{module.Name}: churn={module.Churn}, defects={module.Defects}, hotspot={score}");
}
*/

// AFTER: автоматичний аналіз з визначенням top hotspot
var hotspots = modules
    .Select(m => new { Module = m, Score = m.Churn * m.Defects })
    .OrderByDescending(h => h.Score)
    .ToList();

foreach (var hotspot in hotspots)
{
    Console.WriteLine($"{hotspot.Module.Name}: churn={hotspot.Module.Churn}, defects={hotspot.Module.Defects}, hotspot={hotspot.Score}");
}

var topHotspot = hotspots.First();
Console.WriteLine($"\n🔥 TOP HOTSPOT: {topHotspot.Module.Name} (score: {topHotspot.Score})");

// Quality Gate
const int THRESHOLD = 50;
var gateStatus = topHotspot.Score <= THRESHOLD ? "PASS" : "FAIL";
Console.WriteLine($"\n=== Quality Gate ===");
Console.WriteLine($"Threshold: hotspot <= {THRESHOLD}");
Console.WriteLine($"Max hotspot: {topHotspot.Score}");
Console.WriteLine($"Status: {(gateStatus == "PASS" ? "✅" : "❌")} {gateStatus}");

// Рекомендація рефакторингу
if (gateStatus == "FAIL")
{
    Console.WriteLine($"\n⚠️ Рекомендація: Модуль '{topHotspot.Module.Name}' потребує негайного рефакторингу.");
    Console.WriteLine($"Перший крок: Додати unit-тести для критичних шляхів, щоб безпечно розбити модуль на менші компоненти.");
}
else
{
    Console.WriteLine($"\n✓ Всі модулі в межах прийнятного ризику. Моніторинг продовжується.");
}

public record ModuleStat(string Name, int Churn, int Defects);
