using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Онлайн-фильтр скользящего среднего. Обрабатывает сигнал кусками и сохраняет
    /// состояние между вызовами <see cref="Filter"/>: каждый вызов продолжает один и тот же сигнал.
    /// Значение y[i] = (x[i − windowSize + 1] + … + x[i]) / windowSize. Отсчёты до начала
    /// сигнала считаются равными первому отсчёту.
    /// </summary>
    public class OnlineFilter
    {
        private readonly int windowSize;
        private readonly CircularBuffer<float> buffer;
        private double sum;

        /// <summary>
        /// Создаёт фильтр с заданным размером окна.
        /// </summary>
        /// <param name="windowSize">Размер окна в отсчётах. Должен быть положительным; чётность не важна.</param>
        /// <exception cref="ArgumentOutOfRangeException">windowSize не положителен.</exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize));

            this.windowSize = windowSize;
            buffer = new CircularBuffer<float>(windowSize);
        }

        /// <summary>
        /// Обрабатывает очередной кусок сигнала. Исходный массив не изменяется.
        /// </summary>
        /// <param name="data">Отсчёты куска. Пустой массив допустим.</param>
        /// <returns>Новый массив той же длины с отфильтрованными значениями.</returns>
        /// <exception cref="ArgumentNullException">data равен null.</exception>
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            float[] result = new float[data.Length];

            if (data.Length == 0)
                return result;

            if (buffer.Count == 0)
            {
                float firstValue = data[0];

                for (int j = 0; j < windowSize - 1; j++)
                    buffer.Add(firstValue);

                sum = (double)(windowSize - 1) * firstValue;
            }

            for (int i = 0; i < data.Length; i++)
            {
                float value = data[i];

                if (buffer.IsFull)
                    sum -= buffer[0];

                buffer.Add(value);
                sum += value;

                result[i] = (float)(sum / windowSize);
            }

            return result;
        }

        /// <summary>
        /// Сбрасывает состояние фильтра: следующий вызов <see cref="Filter"/> начинает новый сигнал.
        /// </summary>
        public void Reset()
        {
            buffer.Clear();
            sum = 0.0;
        }
    }
}
