namespace Lab2.Products
{
    /// <summary>
    /// Результат перевірки відповіді.
    /// </summary>
    /// <param name="IsCorrect">Чи відповідь повністю правильна.</param>
    /// <param name="Score">Отриманий бал (від 0 до <see cref="EducationalTest.MaxScore"/>).</param>
    /// <param name="Message">Пояснення результату.</param>
    public record CheckResult(bool IsCorrect, double Score, string Message);

    /// <summary>
    /// Product — абстрактний навчальний тест.
    /// Кожен конкретний тип тесту має власні правила перевірки відповіді.
    /// </summary>
    public abstract class EducationalTest
    {
        protected EducationalTest(string question, double maxScore)
        {
            if (string.IsNullOrWhiteSpace(question))
                throw new ArgumentException("Текст питання не може бути порожнім.", nameof(question));
            if (maxScore <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxScore), "Максимальний бал має бути додатним.");

            Question = question;
            MaxScore = maxScore;
        }

        /// <summary>Текст питання.</summary>
        public string Question { get; }

        /// <summary>Максимальний бал за тест.</summary>
        public double MaxScore { get; }

        /// <summary>Назва типу тесту.</summary>
        public abstract string TypeName { get; }

        /// <summary>Перевіряє відповідь користувача за правилами конкретного типу тесту.</summary>
        public abstract CheckResult Check(string answer);

        /// <summary>Повертає текст тесту для показу користувачу.</summary>
        public virtual string Render() => $"[{TypeName}] {Question}";
    }
}
