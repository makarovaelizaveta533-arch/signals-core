using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalTests
    {
        [Fact]
        public void Constructor_NullData_ThrowsArgumentNullException()
        {
            // Проверяется и тип исключения, и имя параметра data.
            Assert.Throws<ArgumentNullException>("data",
                () => new SingleChannelSignal(null, 100f));
        }

        [Theory]
        [InlineData(0f)]
        [InlineData(-1f)]
        public void Constructor_NonPositiveFrequency_ThrowsArgumentOutOfRangeException(float frequency)
        {
            float[] data = { 1, 2, 3 };

            Assert.Throws<ArgumentOutOfRangeException>("frequency",
                () => new SingleChannelSignal(data, frequency));
        }
    }
}
