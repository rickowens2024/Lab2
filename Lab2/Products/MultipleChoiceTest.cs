using System.Text;

namespace Lab2.Products
{
    /// <summary>
    /// ConcreteProduct — тест з кількома правильними варіантами.
    /// Правило: відповідь — номери варіантів через кому;
    /// бал = (вірно обрані − хибно обрані) / кількість правильних, але не менше 0.
    /// Повністю правильно — лише при точному збігу множин.
    /// </summary>
    public class MultipleChoiceTest : EducationalTest
    {
        private readonly string[] _options;
        private readonly HashSet<int> _correct;

        public MultipleChoiceTest(string question, IEnumerable<string> options, IEnumerable<int> correctOptions, double maxScore = 1)
            : base(question, maxScore)
        {
            _options = options?.ToArray() ?? throw new ArgumentNullException(nameof(options));
            if (_options.Length < 2)
                throw new ArgumentException("Потрібно щонайменше два варіанти відповіді.", nameof(options));

            _correct = new HashSet<int>(correctOptions ?? throw new ArgumentNullException(nameof(correctOptions)));
            if (_correct.Count == 0)
                throw new ArgumentException("Має бути хоча б один правильний варіант.", nameof(correctOptions));
            if (_correct.Any(i => i < 1 || i > _options.Length))
                throw new ArgumentOutOfRangeException(nameof(correctOptions), "Номер правильного варіанта поза межами списку.");
        }

        public override string TypeName => "Кілька правильних варіантів";

        public IReadOnlyList<string> Options => _options;

        public override CheckResult Check(string answer)
        {
            var chosen = new HashSet<int>();
            foreach (var part in (answer ?? string.Empty).Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!int.TryParse(part, out int n) || n < 1 || n > _options.Length)
                    return new CheckResult(false, 0, $"Некоректний номер варіанта: \"{part}\".");
                chosen.Add(n);
            }

            if (chosen.Count == 0)
                return new CheckResult(false, 0, "Не обрано жодного варіанта.");

            if (chosen.SetEquals(_correct))
                return new CheckResult(true, MaxScore, "Правильно!");

            int right = chosen.Count(_correct.Contains);
            int wrong = chosen.Count - right;
            double score = Math.Max(0, (double)(right - wrong) / _correct.Count) * MaxScore;
            score = Math.Round(score, 2);

            string correctList = string.Join(", ", _correct.OrderBy(i => i));
            return new CheckResult(false, score,
                $"Частково: вірних {right}, хибних {wrong}. Правильні варіанти: {correctList}.");
        }

        public override string Render()
        {
            var sb = new StringBuilder(base.Render()).AppendLine(" (оберіть усі правильні)");
            for (int i = 0; i < _options.Length; i++)
                sb.AppendLine($"  {i + 1}) {_options[i]}");
            return sb.ToString().TrimEnd();
        }
    }
}
