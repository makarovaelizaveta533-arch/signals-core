using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры дискретизации: частота квантования и длительность сигнала.
    /// Генераторы создают сигнал «с нуля», у них ещё нет ни данных, ни объекта сигнала. Им нужно знать только, сколько отсчётов и с каким шагом времени. 
    /// SamplingParameters — форма заказа: «200 штук, шаг 1/100 секунды».
    /// SingleChannelSignal — сами 200 изготовленных деталей с шагом между ними.
    /// </summary>
    public sealed class SamplingParameters
    {
        /// <summary>Частота квантования, Гц.</summary>
        public float SamplingRate { get; }

        /// <summary>Длительность, с.</summary>
        public float Duration { get; }

        /// <summary>Число отсчётов: целая часть произведения частоты на длительность.</summary>
        public int SampleCount { get; }

        /// <param name="samplingRate">Частота квантования, Гц. Должна быть положительной.</param>
        /// <param name="duration">Длительность, с. Должна быть положительной.</param>
        public SamplingParameters(float samplingRate, float duration)
        {
            // проверка NaN и бесконечность проверяются 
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
