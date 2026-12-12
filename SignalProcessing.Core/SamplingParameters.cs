using System;

namespace SignalProcessing.Core
{
    // Параметры дискретизации: частота квантования и длительность сигнала.
    // Генераторы создают сигнал «с нуля», у них ещё нет ни данных, ни объекта сигнала.
    // Им нужно знать только, сколько отсчётов и с каким шагом времени.
    // SamplingParameters — форма заказа: «200 штук, шаг 1/100 секунды».
    // SingleChannelSignal — сами 200 изготовленных деталей с шагом между ними.
    public sealed class SamplingParameters
    {
        // Частота квантования, Гц.
        public float SamplingRate { get; }

        // Длительность, с.
        public float Duration { get; }

        // Число отсчётов: целая часть произведения частоты на длительность.
        public int SampleCount { get; }

        // samplingRate: Частота квантования, Гц. Должна быть положительной.
        // duration: Длительность, с. Должна быть положительной.
        public SamplingParameters(float samplingRate, float duration)
        {
            // Частота и длительность должны быть положительными конечными числами.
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
