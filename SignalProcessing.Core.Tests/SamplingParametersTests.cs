using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SamplingParametersTests
    {
        [Fact]
        public void Constructor_100Hz_2s_SampleCountIs200()
        {
            var sampling = new SamplingParameters(100, 2);

            // Проверяется вычисляемое свойство, а не входной параметр.
            Assert.Equal(200, sampling.SampleCount);
            Assert.Equal(100f, sampling.SamplingRate);
            Assert.Equal(2f, sampling.Duration);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_NonPositiveRate_Throws(int samplingRate)
        {
            // Имя параметра в исключении должно указывать на samplingRate.
            Assert.Throws<ArgumentOutOfRangeException>(
                "samplingRate",
                () => new SamplingParameters(samplingRate, 1));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_NonPositiveDuration_Throws(int duration)
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                "duration",
                () => new SamplingParameters(100, duration));
        }

        [Fact]
        public void TimeAt_Index25_At100Hz_Returns025Seconds()
        {
            var sampling = new SamplingParameters(100, 2);

            // Вещественное сравнение с допуском.
            Assert.Equal(0.25f, sampling.TimeAt(25), 1e-6f);
        }
    }
}
