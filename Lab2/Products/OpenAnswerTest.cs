using System.Text.RegularExpressions;

namespace Lab2.Products
{
    /// <summary>
    /// ConcreteProduct — тест з відкритою відповіддю.
    /// Правило: відповідь порівнюється з переліком допустимих відповідей
    /// без урахування регістру, зайвих пробілів і крапки в кінці.
    /// </summary>
    public class OpenAnswerTest : EducationalTest
    {
        private readonly HashSet<string> _acceptedAnswers;

        public OpenAnswerTest(string question, IEnumerable<string> acceptedAnswers, double maxScore = 1)
            : base(question, maxScore)
        {
            _acceptedAnswers = new HashSet<string>(
                (acceptedAnswers ?? throw new ArgumentNullException(nameof(acceptedAnswers)))
                    .Select(Normalize)
                    .Where(a => a.Length > 0));

            if (_acceptedAnswers.Count == 0)
                throw new ArgumentException("Потрібна хоча б одна допустима відповідь.", nameof(acceptedAnswers));
        }

        public override string TypeName => "Відкрита відповідь";

        public override CheckResult Check(string answer)
        {
            string normalized = Normalize(answer);
            if (normalized.Length == 0)
                return new CheckResult(false, 0, "Відповідь порожня.");

            return _acceptedAnswers.Contains(normalized)
                ? new CheckResult(true, MaxScore, "Правильно!")
                : new CheckResult(false, 0, "Неправильно.");
        }

        public override string Render() => base.Render() + Environment.NewLine + "  Введіть відповідь текстом.";

        private static string Normalize(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            string collapsed = Regex.Replace(text.Trim(), @"\s+", " ");
            return collapsed.TrimEnd('.', '!', '?').Trim().ToLowerInvariant();
        }
    }
}
