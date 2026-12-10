using Xunit;

namespace SignalProcessing.Core.Tests
{
    /// <summary>
    /// Тесты класса MarkerDetectedEventArgs: время и значение считаются в конструкторе.
    /// </summary>
    public class MarkerDetectedEventArgsTests
    {
        // Проверка № 3 из задания.
        [Fact]
        public void Constructor_ValidSignalAndMarker_ComputesTimeAndValue()
        {
            // Частота 10 Гц, маркер на отсчёте 2.
            var signal = new SingleChannelSignal(
                new float[] { 0, 2, -3 }, 10);
            var marker = new SignalMarker(2, CrossingDirection.Down);

            var args = new MarkerDetectedEventArgs(signal, marker);

            // Time = индекс / частота = 2 / 10 = 0.2 с,
            // Value = Data[2] = -3. Сравнение с допуском 1e-6.
            Assert.Equal(0.2, args.Time, 1e-6);
            Assert.Equal(-3.0, args.Value, 1e-6);

            // Ссылки на исходные объекты сохраняются как есть.
            Assert.Same(signal, args.Signal);
            Assert.Same(marker, args.Marker);
        }
    }
}
