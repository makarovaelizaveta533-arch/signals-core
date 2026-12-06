using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры дискретизации: частота квантования и длительность сигнала.
    /// Класс неизменяемый: все свойства доступны только для чтения.
    /// </summary>
    public sealed class SamplingParameters
    {
        /// <summary>Частота квантования, Гц.</summary>
        public float SamplingRate { get; }

        /// <summary>Длительность, с.</summary>
        public float Duration { get; }

        /// <summary>Число отсчётов: целая часть произведения частоты на длительность.</summary>
        public int SampleCount { get; }

        /// <summary>
        /// Создаёт параметры дискретизации.
        /// </summary>
        /// <param name="samplingRate">Частота квантования, Гц. Должна быть положительной.</param>
        /// <param name="duration">Длительность, с. Должна быть положительной.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// samplingRate или duration не положительны (включая NaN и бесконечность).
        /// </exception>
        public SamplingParameters(float samplingRate, float duration)
        {
            // NaN и бесконечность проверяются отдельно: NaN <= 0 ложно,
            // и без проверки он прошёл бы дальше молча.
            if (samplingRate <= 0 ||
                float.IsNaN(samplingRate) ||
                float.IsInfinity(samplingRate))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(samplingRate),
                    "Частота квантования должна быть положительной.");
            }

            if (duration <= 0 ||
                float.IsNaN(duration) ||
                float.IsInfinity(duration))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(duration),
                    "Длительность должна быть положительной.");
            }

            SamplingRate = samplingRate;
            Duration = duration;

            // Число отсчётов за указанную длительность; дробная часть отбрасывается.
            // Усечение гарантирует, что последний отсчёт не выходит за длительность.
            SampleCount = (int)(SamplingRate * Duration);
        }

        /// <summary>
        /// Момент времени отсчёта, с.
        /// </summary>
        /// <param name="index">Индекс отсчёта (от 0 до SampleCount − 1).</param>
        /// <returns>Время index / SamplingRate в секундах от начала сигнала.</returns>
        /// <exception cref="ArgumentOutOfRangeException">index меньше 0 или не меньше SampleCount.</exception>
        public float TimeAt(int index)
        {
            // Защита от выхода за границы сигнала.
            if (index < 0 || index >= SampleCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            // int / float = вещественное деление: 25 / 100 = 0.25, а не 0.
            return index / SamplingRate;
        }
    }
}
