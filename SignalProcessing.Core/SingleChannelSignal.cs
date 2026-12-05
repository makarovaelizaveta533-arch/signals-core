using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Сигнал одного канала: значения отсчётов и частота квантования.
    /// </summary>
    public class SingleChannelSignal
    {
        /// <summary>
        /// Создаёт сигнал. Массив значений не копируется.
        /// </summary>
        /// <param name="data">Значения отсчётов. Допускается пустой массив.</param>
        /// <param name="frequency">Частота квантования, Гц. Должна быть больше нуля.</param>
        /// <exception cref="ArgumentNullException">data равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">frequency не положительна.</exception>
        public SingleChannelSignal(float[] data, float frequency)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (frequency <= 0)
                throw new ArgumentOutOfRangeException(nameof(frequency),
                    "Частота квантования должна быть положительной.");

            Data = data;
            Frequency = frequency;
        }

        /// <summary>
        /// Значения отсчётов сигнала.
        /// </summary>
        public float[] Data { get; }

        /// <summary>
        /// Частота квантования, Гц.
        /// </summary>
        public float Frequency { get; }

        /// <summary>
        /// Моменты времени отсчётов, с. Отсчёт с номером i соответствует времени i / Frequency.
        /// Массив пересчитывается при каждом обращении.
        /// </summary>
        public float[] TimeTick
        {
            get
            {
                float[] timeTick = new float[Data.Length];

                for (int i = 0; i < Data.Length; i++)
                    timeTick[i] = i / Frequency;

                return timeTick;
            }
        }
    }
}
