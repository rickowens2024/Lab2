using Lab2.Products;

namespace Lab2.Creators
{
    /// <summary>ConcreteCreator — створює тест з одним правильним варіантом.</summary>
    public class SingleChoiceTestCreator : TestCreator
    {
        private readonly string _question;
        private readonly string[] _options;
        private readonly int _correctOption;
        private readonly double _maxScore;

        public SingleChoiceTestCreator(string question, IEnumerable<string> options, int correctOption, double maxScore = 1)
        {
            _question = question;
            _options = options.ToArray();
            _correctOption = correctOption;
            _maxScore = maxScore;
        }

        protected override EducationalTest CreateTest() =>
            new SingleChoiceTest(_question, _options, _correctOption, _maxScore);
    }

    /// <summary>ConcreteCreator — створює тест з кількома правильними варіантами.</summary>
    public class MultipleChoiceTestCreator : TestCreator
    {
        private readonly string _question;
        private readonly string[] _options;
        private readonly int[] _correctOptions;
        private readonly double _maxScore;

        public MultipleChoiceTestCreator(string question, IEnumerable<string> options, IEnumerable<int> correctOptions, double maxScore = 1)
        {
            _question = question;
            _options = options.ToArray();
            _correctOptions = correctOptions.ToArray();
            _maxScore = maxScore;
        }

        protected override EducationalTest CreateTest() =>
            new MultipleChoiceTest(_question, _options, _correctOptions, _maxScore);
    }

    /// <summary>ConcreteCreator — створює тест з відкритою відповіддю.</summary>
    public class OpenAnswerTestCreator : TestCreator
    {
        private readonly string _question;
        private readonly string[] _acceptedAnswers;
        private readonly double _maxScore;

        public OpenAnswerTestCreator(string question, IEnumerable<string> acceptedAnswers, double maxScore = 1)
        {
            _question = question;
            _acceptedAnswers = acceptedAnswers.ToArray();
            _maxScore = maxScore;
        }

        protected override EducationalTest CreateTest() =>
            new OpenAnswerTest(_question, _acceptedAnswers, _maxScore);
    }
}
