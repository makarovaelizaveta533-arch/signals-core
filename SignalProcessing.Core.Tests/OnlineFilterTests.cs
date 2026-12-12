using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class OnlineFilterTests
    {
        [Fact]
        public void Filter_Signal_OneCall_ReturnsExpected()
        {
            // Эталон для окна 3: {1, 4/3, 2, 3, 4}.
            // Проверяет точные значения первого вызова на новом фильтре.
            // Без теста можно пропустить ошибку в начале сигнала
            // (нули вместо копий первого отсчёта) и неверный порядок
            // «вычесть старое → добавить новое».
            var filter = new OnlineFilter(3);
            float[] result = filter.Filter(new float[] { 1, 2, 3, 4, 5 });

            AssertSignal.Equal(new float[] { 1, 4f / 3, 2, 3, 4 }, result);
        }

        [Fact]
        public void Filter_TwoCalls_EqualsOneCall()
        {
            // Свойство: результат не зависит от разбиения на куски.
            float[] expected = new OnlineFilter(3).Filter(new float[] { 1, 2, 3, 4, 5 });

            var filter = new OnlineFilter(3);
            var result = new List<float>();
            result.AddRange(filter.Filter(new float[] { 1, 2 }));
            result.AddRange(filter.Filter(new float[] { 3, 4, 5 }));

            AssertSignal.Equal(expected, result.ToArray());
        }

        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(100)]
        public void Filter_RandomSignal_ResultIndependentOfChunking(int chunkSize)
        {
            // Проверяет, что результат не зависит от размера куска (1, 7, 100).
            // Без теста ошибка, которая проявляется только на куске из одной точки,
            // останется незамеченной.
            var random = new Random(42); // фиксированный seed = воспроизводимость
            float[] data = new float[1000];
            for (int i = 0; i < data.Length; i++)
                data[i] = (float)(random.NextDouble() * 2 - 1);

            float[] expected = new OnlineFilter(7).Filter(data);

            var filter = new OnlineFilter(7);
            var actual = new List<float>();
            for (int i = 0; i < data.Length; i += chunkSize)
            {
                int n = Math.Min(chunkSize, data.Length - i);
                float[] chunk = new float[n];
                Array.Copy(data, i, chunk, 0, n);
                actual.AddRange(filter.Filter(chunk));
            }

            AssertSignal.Equal(expected, actual.ToArray());
        }

        [Fact]
        public void Filter_RandomSignal_MatchesOfflineWithDelay()
        {
            // Свойство: online[i] = offline[i − m], где m = (окно − 1) / 2.
            // Онлайн-фильтр совпадает с независимо реализованным офлайн-фильтром с задержкой.
            var random = new Random(42);
            float[] data = new float[1000];
            for (int i = 0; i < data.Length; i++)
                data[i] = (float)(random.NextDouble() * 2 - 1);

            int windowSize = 7;
            int m = (windowSize - 1) / 2;

            float[] online = new OnlineFilter(windowSize).Filter(data);
            float[] offline = OfflineFilter.Filter(data, windowSize);

            for (int i = m; i < data.Length; i++)
                Assert.Equal(offline[i - m], online[i], 1e-5f);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidWindowSize_ThrowsArgumentOutOfRangeException(int windowSize)
        {
            // Проверяет: при недопустимом окне — ArgumentOutOfRangeException
            // с именем параметра windowSize.
            // Без проверки исключение всё равно прилетит из CircularBuffer,
            // но с именем параметра capacity, а не windowSize.
            Assert.Throws<ArgumentOutOfRangeException>("windowSize",
                () => new OnlineFilter(windowSize));
        }

        [Fact]
        public void Reset_StartsFilteringFromBeginning()
        {
            var filter = new OnlineFilter(3);

            // Загрязняем состояние старым сигналом.
            filter.Filter(new[] { 100f, 100f, 100f });
            // Если Reset() сломан (например, не очищает буфер), второй сигнал
            // начнётся с «хвоста» первого: в окне ещё лежат старые отсчёты.
            filter.Reset();

            // После сброса результат как у нового фильтра.
            float[] actual = filter.Filter(
                new[] { 1f, 2f, 3f, 4f, 5f });

            float[] expected =
            {
                1f,
                4f / 3f,
                2f,
                3f,
                4f
            };

            Assert.Equal(expected.Length, actual.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.Equal(expected[i], actual[i], precision: 5);
            }
        }

        [Fact]
        public void WindowSizeOne_ReturnsInputSignal()
        {
            // Окно 1: среднее по одному элементу = сам элемент.
            // Без этого теста ошибки именно в ветке ёмкости 1 (порядок
            // «вычесть → добавить», особые ветви windowSize == 1) никто не проверяет.
            // Общие ошибки фильтрации при этом ловят тесты с окнами 3 и 7.
            var filter = new OnlineFilter(1);

            float[] input = { 1f, 2f, 3f, 4f, 5f };

            float[] actual = filter.Filter(input);

            Assert.Equal(input, actual);
        }
    }
}
