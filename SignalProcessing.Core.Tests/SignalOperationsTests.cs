using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalOperationsTests
    {
        [Fact]
        public void Sum_DifferentLengths_ShortTreatedAsZero()
        {
            var a = new SingleChannelSignal(new float[] { 1, 2, 3 }, 100f);
            var b = new SingleChannelSignal(new float[] { 10, 20 }, 100f);

            SingleChannelSignal result = SignalOperations.Sum(new SingleChannelSignal[] { a, b });

            // Частота исходных сохраняется, короткий сигнал = нули.
            Assert.Equal(100f, result.Frequency, 1e-5f);
            AssertSignal.Equal(new float[] { 11, 22, 3 }, result.Data);
        }

        [Fact]
        public void Concat_TwoSignals_ReturnsConcatenated()
        {
            var a = new SingleChannelSignal(new float[] { 1, 2 }, 100f);
            var b = new SingleChannelSignal(new float[] { 3 }, 100f);

            SingleChannelSignal result = SignalOperations.Concat(new SingleChannelSignal[] { a, b });

            Assert.Equal(100f, result.Frequency, 1e-5f);
            AssertSignal.Equal(new float[] { 1, 2, 3 }, result.Data);
        }

        [Fact]
        public void Sum_DifferentFrequencies_ThrowsArgumentException()
        {
            var a = new SingleChannelSignal(new float[] { 1, 2 }, 100f);
            var b = new SingleChannelSignal(new float[] { 3, 4 }, 200f);

            var ex = Assert.Throws<ArgumentException>(() =>
                SignalOperations.Sum(new SingleChannelSignal[] { a, b }));

            // Сообщение обязано называть обе частоты.
            Assert.Contains("100", ex.Message);
            Assert.Contains("200", ex.Message);
        }

        [Fact]
        public void Concat_DifferentFrequencies_ThrowsArgumentException()
        {
            var a = new SingleChannelSignal(new float[] { 1 }, 100f);
            var b = new SingleChannelSignal(new float[] { 2 }, 200f);

            var ex = Assert.Throws<ArgumentException>(() =>
                SignalOperations.Concat(new SingleChannelSignal[] { a, b }));

            Assert.Contains("100", ex.Message);
            Assert.Contains("200", ex.Message);
        }
    }
}
