# Task 1: Complexity Metrics

## Метрики до/після

| Метрика | Before | After | Зміна |
|---------|--------|-------|-------|
| Cyclomatic Complexity | 6 | 2 | -4 |
| Cognitive Complexity | 5 | 1 | -4 |
| Кількість методів | 1 | 6 | +5 |

## Quality Gate

**Поріг:**
- Cognitive Complexity <= 6
- Cyclomatic Complexity <= 5

**Статус:** ✅ PASS

- Cognitive Complexity: 1 <= 6 ✅
- Cyclomatic Complexity: 2 <= 5 ✅

## Висновок

Декомпозиція методу Validate на спеціалізовані перевірки (IsEmpty, IsTooShort, HasDigits тощо) знизила когнітивну складність з 5 до 1. Кожна перевірка тепер ізольована у власному методі з чіткою назвою, що спрощує тестування окремих умов і підтримку логіки валідації
