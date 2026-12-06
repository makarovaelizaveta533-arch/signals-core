using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class NoiseGeneratorTests
    {
        [Fact]
        public void Generate_Range5_AllValuesWithinRange()
        {
            // Фиксированный seed: тест воспроизводим.
            var generator = new NoiseGenerator(5, () => new Random(42));
            var sampling = new SamplingParameters(100, 1);

            SingleChannelSignal signal = generator.Generate(sampling);

            // Каждое значение обязано попасть в [−5, 5].
            foreach (float value in signal.Data)
                Assert.InRange(value, -5f, 5f);
        }

        [Fact]
        public void Generate_SameSeed_ReturnsSameSequence()
        {
            var sampling = new SamplingParameters(100, 1);

            // Два генератора с одинаковым seed дают одинаковую последовательность.
            SingleChannelSignal first =
                new NoiseGenerator(5, () => new Random(42)).Generate(sampling);
            SingleChannelSignal second =
                new NoiseGenerator(5, () => new Random(42)).Generate(sampling);

            AssertSignal.Equal(first.Data, second.Data);
        }

        [Fact]
        public void Constructor_NegativeRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                "range",
                () => new NoiseGenerator(-1));
        }
    }
}
