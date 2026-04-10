# Task 5: Hotspot Report

## Метрики до/після

| Модуль | Churn | Defects | Hotspot Score |
|--------|-------|---------|---------------|
| Parser | 18 | 4 | 72 |
| PluginLoader | 9 | 6 | 54 |
| ReportBuilder | 21 | 2 | 42 |
| ConfigResolver | 12 | 5 | 60 |

## Аналіз

| Метрика | Before | After | Зміна |
|---------|--------|-------|-------|
| Max hotspot score | 72 (не визначено автоматично) | 72 (Parser) | Автоматично виявлено |
| Top hotspot module | - | Parser | Визначено |
| Quality gate | Відсутній | Присутній | +1 |

## Quality Gate

**Поріг:**
- Max hotspot <= 50

**Статус:** ❌ FAIL

- Max hotspot: 72 > 50 ❌

## Висновок

Модуль Parser має найвищий hotspot score (72 = 18 churn × 4 defects), що перевищує поріг 50 і вказує на високий технічний ризик. Часті зміни в поєднанні з дефектами сигналізують про нестабільність коду. Перший крок рефакторингу — додати comprehensive unit-тести для критичних шляхів Parser