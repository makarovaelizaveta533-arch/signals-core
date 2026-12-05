using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SineGeneratorTests
    {
        [Fact]
        public void Generate_Period1Phase0Amplitude1_ValuesAt0_025_05Seconds()
        {
            var generator = new SineGenerator(1, 0, 1);
            var sampling = new SamplingParameters(100, 1);

            SingleChannelSignal signal = generator.Generate(sampling);

            Assert.Equal(0f, signal.Data[0], 1e-6f);
            Assert.Equal(1f, signal.Data[25], 1e-6f);
            Assert.Equal(0f, signal.Data[50], 1e-6f);
        }

        [Fact]
        public void Constructor_ZeroPeriod_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                "period",
                () => new SineGenerator(0, 0, 1));
        }
    }
}
