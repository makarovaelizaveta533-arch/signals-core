using System.Security.Policy;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    /// <summary>
    /// выявляет Неверная формула: k*t − b, k + t*b, забыт k или b
    /// Индекс i вместо времени t
    /// Неверный перевод времени: i* Frequency
    /// Целочисленное деление: i / (int) Frequency
    /// Неверная длина массива(off-by-one в цикле)
    /// Пустой/нулевой массив(не заполнены значения)
    /// Регрессия при изменении TimeAt или генератора
    /// Неверный порядок коэффициентов(b* t + k)
    /// </summary>
    public class LineGeneratorTests
    {
        [Fact]
        public void Generate_K2B1_MatchesFormulaAtAllPoints()
        {
            var generator = new LineGenerator(2, 1);
            var sampling = new SamplingParameters(100, 1);

            SingleChannelSignal signal = generator.Generate(sampling);

            // Длина обязана совпадать с числом отсчётов.
            Assert.Equal(sampling.SampleCount, signal.Data.Length);

            // Каждая точка сравнивается с независимо посчитанной формулой 2t + 1.
            for (int i = 0; i < signal.Data.Length; i++)
            {
                float t = sampling.TimeAt(i);
                Assert.Equal(2 * t + 1, signal.Data[i], 1e-5f);
            }
        }
    }
}
