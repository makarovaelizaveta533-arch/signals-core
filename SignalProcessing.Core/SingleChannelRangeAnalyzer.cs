using System; // EventHandler, EventArgs

namespace SignalProcessing.Core
{
    /// <summary>
    /// Ищет участки, где сигнал выходит за допустимый диапазон [min, max],
    /// и уведомляет подписчиков через событие OutOfRangeDetected.
    /// </summary>
    public class SingleChannelRangeAnalyzer
    {
        private float min;       // нижняя граница нормы
        private float max;       // верхняя граница нормы
        private int minDuration; // минимальная длина участка в отсчётах

        /// <summary>
        /// Событие о найденном участке выхода за диапазон.
        /// </summary>
        // event: снаружи можно только подписаться (+=) или отписаться (-=).
        public event EventHandler<OutOfRangeEventArgs> OutOfRangeDetected;

        /// <summary>
        /// Создаёт анализатор с границами диапазона и минимальной длиной участка.
        /// </summary>
        /// <param name="min">Нижняя граница диапазона.</param>
        /// <param name="max">Верхняя граница диапазона.</param>
        /// <param name="minDurationSamples">Минимальная длина участка в отсчётах.</param>
        public SingleChannelRangeAnalyzer(float min, float max, int minDurationSamples)
        {
            // this: слева поле, справа параметр с тем же именем.
            this.min = min;
            this.max = max;
            this.minDuration = minDurationSamples;
        }

        /// <summary>
        /// Ищет участки выхода за диапазон в массиве значений.
        /// </summary>
        /// <param name="data">Значения сигнала.</param>
        public void Analyze(float[] data)
        {
            int i = 0;

            while (i < data.Length)
            {
                // Строгие неравенства: значение на границе считается нормой.
                if (data[i] < min || data[i] > max)
                {
                    int start = i; // начало «плохого» участка

                    // Проскакиваем весь непрерывный участок целиком.
                    while (i < data.Length && (data[i] < min || data[i] > max))
                        i++;

                    int end = i - 1; // i уже на первой хорошей точке или за концом

                    // Длина участка: end − start шагов, но точек на одну больше.
                    if (end - start + 1 >= minDuration)
                        // ?.Invoke: без подписчиков событие null, вызов пропускается.
                        OutOfRangeDetected?.Invoke(this,
                            new OutOfRangeEventArgs(start, end));
                }
                else
                {
                    i++; // точка в норме — идём дальше
                }
            }
        }
    }
}
