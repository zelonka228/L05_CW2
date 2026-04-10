# Task 3: Test Quality Report

## Метрики до/після

| Метрика | Before | After | Зміна |
|---------|--------|-------|-------|
| Кількість тестів | 1 | 4 | +3 |
| Branch coverage | 25% (1/4) | 100% (4/4) | +75% |
| Покриті гілки | 1 | 4 | +3 |
| Mutation killed | 0 | 1 | +1 |

## Quality Gate

**Поріг:**
- Branch coverage >= 90%
- Mutation killed >= 1

**Статус:** ✅ PASS

- Branch coverage: 100% >= 90% ✅
- Mutation killed: 1 >= 1 ✅

## Висновок

Додавання тестів для всіх гілок (Empty, Too short, Has digits, OK) підняло branch coverage з 25% до 100%. Mutation test підтвердив, що тести здатні виявляти зміни в логіці — мутант з умовою `<= 5` замість `< 5` був спійманий тестом "hello". Це гарантує, що тести перевіряють реальну поведінку, а не просто виконуються. Наступний крок — інтеграція з mutation testing framework (Stryker.NET).
