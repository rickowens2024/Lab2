# Лабораторна робота 2. Патерн «Фабричний метод»

**Варіант:** фабричний метод для створення різних видів навчальних тестів —
з одним правильним варіантом, з кількома правильними варіантами та з відкритою відповіддю.
Кожен тип тесту має власні правила перевірки.

## Структура рішення

| Проєкт | Тип | Призначення |
|---|---|---|
| `Lab2` | Бібліотека класів (**Lab2.dll**) | Класи, що реалізують патерн |
| `Lab2.Demo` | Консольний застосунок | Клієнт, що використовує `Lab2.dll` |

## Учасники патерну

| Роль у патерні | Клас |
|---|---|
| Product | `Lab2.Products.EducationalTest` (абстрактний) |
| ConcreteProduct | `SingleChoiceTest`, `MultipleChoiceTest`, `OpenAnswerTest` |
| Creator | `Lab2.Creators.TestCreator` — оголошує фабричний метод `CreateTest()` |
| ConcreteCreator | `SingleChoiceTestCreator`, `MultipleChoiceTestCreator`, `OpenAnswerTestCreator` |

```
TestCreator (abstract)                    EducationalTest (abstract)
 + BuildTest(): EducationalTest            + Question, MaxScore
 # CreateTest(): EducationalTest  ───────▶ + Check(answer): CheckResult
        ▲                                          ▲
        ├─ SingleChoiceTestCreator   ──creates──▶  ├─ SingleChoiceTest
        ├─ MultipleChoiceTestCreator ──creates──▶  ├─ MultipleChoiceTest
        └─ OpenAnswerTestCreator     ──creates──▶  └─ OpenAnswerTest
```

## Правила перевірки

- **Один правильний варіант** — відповідь має містити рівно один номер; бал лише за точний збіг.
- **Кілька правильних варіантів** — номери через кому; повний бал за точний збіг множин,
  інакше частковий: `max(0, (вірні − хибні) / кількість_правильних) × MaxScore`.
- **Відкрита відповідь** — порівняння з переліком допустимих відповідей без урахування
  регістру, зайвих пробілів і крапки в кінці.

## Запуск

```powershell
dotnet build Lab2.slnx
dotnet run --project Lab2.Demo
dotnet run --project Lab2.Demo -- --interactive   # пройти тест самостійно
```

Бібліотека після збірки: `Lab2/bin/Debug/net10.0/Lab2.dll`.
