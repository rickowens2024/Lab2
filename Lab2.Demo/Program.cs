using System.Text;
using Lab2.Creators;
using Lab2.Products;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// Клієнт працює лише з абстракціями TestCreator / EducationalTest.
var creators = new List<TestCreator>
{
    new SingleChoiceTestCreator(
        "Який патерн визначає інтерфейс для створення об'єкта, але дозволяє підкласам вирішувати, який клас інстанціювати?",
        new[] { "Одинак (Singleton)", "Фабричний метод (Factory Method)", "Адаптер (Adapter)", "Спостерігач (Observer)" },
        correctOption: 2),

    new MultipleChoiceTestCreator(
        "Які з наведених патернів є породжувальними?",
        new[] { "Фабричний метод", "Будівельник", "Декоратор", "Прототип", "Стратегія" },
        correctOptions: new[] { 1, 2, 4 },
        maxScore: 2),

    new OpenAnswerTestCreator(
        "Як називається клас, що оголошує фабричний метод (англійською)?",
        new[] { "Creator", "Творець" }),
};

// Демонстраційні відповіді для кожного тесту: правильна, часткова/хибна, некоректна.
var sampleAnswers = new[]
{
    new[] { "2", "3", "1,2" },
    new[] { "1, 2, 4", "1, 3", "1, 2" },
    new[] { "  creator. ", "Product", "" },
};

double total = 0, max = 0;
for (int i = 0; i < creators.Count; i++)
{
    EducationalTest test = creators[i].BuildTest(); // виклик фабричного методу
    Console.WriteLine(test.Render());
    Console.WriteLine($"  Тип об'єкта: {test.GetType().Name}, макс. бал: {test.MaxScore}");

    foreach (var answer in sampleAnswers[i])
    {
        CheckResult r = test.Check(answer);
        Console.WriteLine($"  Відповідь \"{answer}\" → бал {r.Score}/{test.MaxScore}. {r.Message}");
    }
    total += test.Check(sampleAnswers[i][0]).Score;
    max += test.MaxScore;
    Console.WriteLine();
}

Console.WriteLine($"Підсумок за першими (правильними) відповідями: {total}/{max}");

// Інтерактивний режим: запуск з аргументом --interactive
if (args.Contains("--interactive"))
{
    Console.WriteLine();
    Console.WriteLine("=== Інтерактивне проходження ===");
    double score = 0;
    foreach (var creator in creators)
    {
        var test = creator.BuildTest();
        Console.WriteLine(test.Render());
        Console.Write("> ");
        var result = test.Check(Console.ReadLine() ?? string.Empty);
        Console.WriteLine($"  {result.Message} (+{result.Score})\n");
        score += result.Score;
    }
    Console.WriteLine($"Ваш результат: {score}/{max}");
}
