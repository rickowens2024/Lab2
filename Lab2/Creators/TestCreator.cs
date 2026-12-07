using Lab2.Products;

namespace Lab2.Creators
{
    /// <summary>
    /// Creator — абстрактний творець тестів.
    /// Оголошує фабричний метод <see cref="CreateTest"/>, який підкласи
    /// перевизначають, щоб створити конкретний тип тесту.
    /// </summary>
    public abstract class TestCreator
    {
        /// <summary>Фабричний метод.</summary>
        protected abstract EducationalTest CreateTest();

        /// <summary>
        /// Операція творця, що працює з продуктом лише через абстракцію
        /// <see cref="EducationalTest"/> і не знає, який саме тест створено.
        /// </summary>
        public EducationalTest BuildTest()
        {
            EducationalTest test = CreateTest();
            return test ?? throw new InvalidOperationException("Фабричний метод повернув null.");
        }

        /// <summary>Створює тест і одразу перевіряє відповідь.</summary>
        public CheckResult CreateAndCheck(string answer) => BuildTest().Check(answer);
    }
}
