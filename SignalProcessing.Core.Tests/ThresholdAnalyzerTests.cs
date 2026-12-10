using System;
using System.Collections.Generic;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    /// <summary>
    /// Тесты анализатора пересечений порога.
    /// Данные можно получить только через событие MarkerDetected,
    /// поэтому каждый тест подписывается и складывает аргументы в список.
    /// </summary>
    public class ThresholdAnalyzerTests
    {
        // Проверка № 4 из задания: три пересечения, порядок, ссылка на сигнал,
        // исходный массив не изменяется.
        [Fact]
        public void Analyze_MixedSignal_RaisesThreeEventsInOrder()
        {
            var data = new float[] { -1, 1, 2, -1, -2, 1 };
            var signal = new SingleChannelSignal(data, 10);
            var analyzer = new ThresholdAnalyzer();
            var found = new List<MarkerDetectedEventArgs>();

            analyzer.MarkerDetected += (sender, e) => found.Add(e);
            analyzer.Analyze(signal, 0);

            Assert.Equal(3, found.Count);

            // Индексы: 1 (вверх), 3 (вниз), 5 (вверх).
            Assert.Equal(new[] { 1, 3, 5 },
                found.ConvertAll(e => e.Marker.SampleIndex).ToArray());
            Assert.Equal(
                new[] { CrossingDirection.Up, CrossingDirection.Down, CrossingDirection.Up },
                found.ConvertAll(e => e.Marker.Direction).ToArray());

            // В каждом событии — тот же объект сигнала.
            Assert.All(found, e => Assert.Same(signal, e.Signal));

            // Анализатор не меняет исходные данные.
            Assert.Equal(new float[] { -1, 1, 2, -1, -2, 1 }, data);
        }

        // Проверка № 5 из задания: значение, равное порогу, относится к верхней
        // области, поэтому плато не создаёт повторных событий.
        [Fact]
        public void Analyze_ValuesOnThreshold_DoesNotRepeatEvents()
        {
            var signal = new SingleChannelSignal(
                new float[] { -1, 0, 0, -1 }, 10);
            var analyzer = new ThresholdAnalyzer();
            var found = new List<MarkerDetectedEventArgs>();

            analyzer.MarkerDetected += (sender, e) => found.Add(e);
            analyzer.Analyze(signal, 0);

            Assert.Equal(2, found.Count);

            Assert.Equal(1, found[0].Marker.SampleIndex);
            Assert.Equal(CrossingDirection.Up, found[0].Marker.Direction);

            Assert.Equal(3, found[1].Marker.SampleIndex);
            Assert.Equal(CrossingDirection.Down, found[1].Marker.Direction);
        }

        // Проверка № 6 из задания: пустой сигнал, один отсчёт и сигнал без
        // пересечений не дают ни одного события.
        public static IEnumerable<object[]> SignalsWithoutCrossings()
        {
            yield return new object[] { new float[0] };
            yield return new object[] { new float[] { 1 } };
            yield return new object[] { new float[] { 1, 2, 3 } };
        }

        [Theory]
        [MemberData(nameof(SignalsWithoutCrossings))]
        public void Analyze_NoCrossings_RaisesNoEvents(float[] data)
        {
            var signal = new SingleChannelSignal(data, 10);
            var analyzer = new ThresholdAnalyzer();
            int eventCount = 0;

            analyzer.MarkerDetected += (sender, e) => eventCount++;
            analyzer.Analyze(signal, 0);

            Assert.Equal(0, eventCount);
        }

        // Проверка № 7 из задания: null-сигнал и неконечный порог — исключения,
        // при этом ни одного события не генерируется.
        [Fact]
        public void Analyze_InvalidArguments_ThrowsAndRaisesNoEvents()
        {
            var analyzer = new ThresholdAnalyzer();
            int eventCount = 0;

            analyzer.MarkerDetected += (sender, e) => eventCount++;

            // signal = null → ArgumentNullException с именем signal.
            var nullEx = Assert.Throws<ArgumentNullException>(
                () => analyzer.Analyze(null, 0));
            Assert.Equal("signal", nullEx.ParamName);

            var signal = new SingleChannelSignal(new float[] { -1, 1 }, 10);

            // NaN, +∞ и −∞ запрещены.
            foreach (float threshold in new[]
            {
                float.NaN,
                float.PositiveInfinity,
                float.NegativeInfinity
            })
            {
                var ex = Assert.Throws<ArgumentOutOfRangeException>(
                    () => analyzer.Analyze(signal, threshold));
                Assert.Equal("threshold", ex.ParamName);
            }

            Assert.Equal(0, eventCount);
        }

        // Проверка № 8 из задания: NaN или бесконечность среди отсчётов.
        // Проверяется ВЕСЬ сигнал до анализа, поэтому событий нет даже там,
        // где пересечение стоит раньше плохого значения.
        public static IEnumerable<object[]> SignalsWithNonFiniteValues()
        {
            yield return new object[] { new float[] { -1, 1, float.NaN } };
            yield return new object[] { new float[] { -1, float.PositiveInfinity, 1 } };
            yield return new object[] { new float[] { float.NegativeInfinity } };
        }

        [Theory]
        [MemberData(nameof(SignalsWithNonFiniteValues))]
        public void Analyze_SignalContainsNonFiniteValue_ThrowsArgumentException(
            float[] data)
        {
            var signal = new SingleChannelSignal(data, 10);
            var analyzer = new ThresholdAnalyzer();
            int eventCount = 0;

            analyzer.MarkerDetected += (sender, e) => eventCount++;

            var ex = Assert.Throws<ArgumentException>(
                () => analyzer.Analyze(signal, 0));

            Assert.Equal("signal", ex.ParamName);
            Assert.Equal(0, eventCount);
        }
    }
}
