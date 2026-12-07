using System.Text;

namespace Lab2.Products
{
    /// <summary>
    /// ConcreteProduct — тест з одним правильним варіантом.
    /// Правило: відповідь — номер одного варіанта (з 1); бал лише за точний збіг.
    /// </summary>
    public class SingleChoiceTest : EducationalTest
    {
        private readonly string[] _options;
        private readonly int _correctIndex;

        public SingleChoiceTest(string question, IEnumerable<string> options, int correctOption, double maxScore = 1)
            : base(question, maxScore)
        {
            _options = options?.ToArray() ?? throw new ArgumentNullException(nameof(options));
            if (_options.Length < 2)
                throw new ArgumentException("Потрібно щонайменше два варіанти відповіді.", nameof(options));
            if (correctOption < 1 || correctOption > _options.Length)
                throw new ArgumentOutOfRangeException(nameof(correctOption), "Номер правильного варіанта поза межами списку.");

            _correctIndex = correctOption;
        }

        public override string TypeName => "Один правильний варіант";

        public IReadOnlyList<string> Options => _options;

        public override CheckResult Check(string answer)
        {
            var parts = (answer ?? string.Empty)
                .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 1 || !int.TryParse(parts[0], out int chosen))
                return new CheckResult(false, 0, "Потрібно вказати рівно один номер варіанта.");

            if (chosen < 1 || chosen > _options.Length)
                return new CheckResult(false, 0, $"Варіанта {chosen} не існує.");

            return chosen == _correctIndex
                ? new CheckResult(true, MaxScore, "Правильно!")
                : new CheckResult(false, 0, $"Неправильно. Правильна відповідь: {_correctIndex}.");
        }

        public override string Render()
        {
            var sb = new StringBuilder(base.Render()).AppendLine();
            for (int i = 0; i < _options.Length; i++)
                sb.AppendLine($"  {i + 1}) {_options[i]}");
            return sb.ToString().TrimEnd();
        }
    }
}
