# Task 4: Duplication Report

## Метрики до/після

| Метрика | Before | After | Зміна |
|---------|--------|-------|-------|
| Total lines (code) | 8 | 12 | +4 |
| Duplicate lines | 2 | 0 | -2 |
| Duplicate ratio | 25% | 0% | -25% |
| Shared helpers | 0 | 1 | +1 |

## Quality Gate

**Поріг:**
- Duplicate ratio <= 10%

**Статус:** ✅ PASS

- Duplicate ratio: 0% <= 10% ✅

## Висновок

Винесення sanitize-логіки у приватний метод Sanitize() усунуло дублювання між BuildInvoice та BuildReceipt. Duplicate ratio знизився з 25% до 0%, що гарантує єдине джерело правди для логіки очищення рядків.