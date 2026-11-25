using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генератор белого шума: равномерно распределённые значения на отрезке [−range, range].
    /// </summary>
    public sealed class NoiseGenerator : ISignalGenerator
    {
        private readonly float range;
        private readonly Random random;

        /// <summary>
        /// Создаёт генератор шума.
        /// </summary>
        /// <param name="range">Размах шума. Должен быть неотрицательным.</param>
        /// <param name="randomFactory">
        /// Фабрика источника случайных чисел. null означает новый <see cref="Random"/>;
        /// в тестах передаётся фабрика с фиксированным начальным значением.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">range отрицателен.</exception>
        public NoiseGenerator(
            float range,
            Func<Random> randomFactory = null)
        {
            if (range < 0)
                throw new ArgumentOutOfRangeException(nameof(range), "Размах шума не может быть отрицательным.");

            this.range = range;
            random = randomFactory == null
                ? new Random()
                : randomFactory();
        }

        /// <summary>
        /// Генерирует белый шум с заданными параметрами дискретизации.
        /// </summary>
        /// <param name="sampling">Частота квантования и длительность сигнала.</param>
        /// <returns>Новый сигнал с частотой квантования из <paramref name="sampling"/>.</returns>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            float[] data = new float[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                data[i] = (float)(
                    (2.0 * random.NextDouble() - 1.0) * range);
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
