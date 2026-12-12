using System;

namespace SignalProcessing.Core
{
    // Генератор белого шума: равномерно распределённые значения в полуинтервале [−range, range).
    public sealed class NoiseGenerator : ISignalGenerator
    {
        private readonly float range;
        private readonly Random random;

        // Создаёт генератор шума.
        // range: Размах шума. Должен быть неотрицательным.
        // randomFactory: фабрика источника случайных чисел. null означает новый Random;
        // в тестах передаётся фабрика с фиксированным начальным значением.
        // Исключение ArgumentOutOfRangeException: range отрицателен.
        public NoiseGenerator(
            float range,
            Func<Random> randomFactory = null)
        {
            // Отрицательный размах перевернул бы отрезок [-range, range].
            if (range < 0)
                throw new ArgumentOutOfRangeException(nameof(range), "Размах шума не может быть отрицательным.");

            this.range = range;

            // Внешняя фабрика делает тесты воспроизводимыми: () => new Random(42).
            // null = источник по умолчанию.
            random = randomFactory == null
                ? new Random()
                : randomFactory();
        }

        // Генерирует белый шум с заданными параметрами дискретизации.
        // sampling: Частота квантования и длительность сигнала.
        // Возвращает: Новый сигнал с частотой квантования из sampling.
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            float[] data = new float[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                // NextDouble() из [0, 1) → 2*v−1 из [−1, 1) → умножение даёт [−range, range).
                data[i] = (float)(
                    (2.0 * random.NextDouble() - 1.0) * range);
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
