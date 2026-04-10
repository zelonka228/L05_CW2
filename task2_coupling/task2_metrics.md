# Task 2: Coupling Metrics

## Метрики до/після

| Метрика | Before | After | Зміна |
|---------|--------|-------|-------|
| Direct instantiations у Register() | 2 | 0 | -2 |
| Fan-out | 2 | 2 | 0 |
| Abstraction ratio | 0.0 | 1.0 | +1.0 |
| Кількість інтерфейсів | 0 | 2 | +2 |

## Quality Gate

**Поріг:**
- Direct instantiations у бізнес-методі = 0
- Abstraction ratio >= 0.7

**Статус:** ✅ PASS

- Direct instantiations: 0 = 0 ✅
- Abstraction ratio: 1.0 >= 0.7 ✅

## Висновок

Впровадження інтерфейсів IUserRepository та IEmailSender з constructor injection повністю усунуло жорстке зв'язування у методі Register
