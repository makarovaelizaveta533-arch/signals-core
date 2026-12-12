using System; // EventHandler, EventArgs

namespace SignalProcessing.Core
{
    // Ищет участки, где сигнал выходит за допустимый диапазон [min, max],
    // и уведомляет подписчиков через событие OutOfRangeDetected.
    public class SingleChannelRangeAnalyzer
    {
        private float min;       // нижняя граница нормы
        private float max;       // верхняя граница нормы
        private int minDuration; // минимальная длина участка в отсчётах

        // Событие о найденном участке выхода за диапазон.
        // event: снаружи можно только подписаться (+=) или отписаться (-=).
        public event EventHandler<OutOfRangeEventArgs> OutOfRangeDetected;

        // Создаёт анализатор с границами диапазона и минимальной длиной участка.
        // min: Нижняя граница диапазона.
        // max: Верхняя граница диапазона.
        // minDurationSamples: Минимальная длина участка в отсчётах.
        public SingleChannelRangeAnalyzer(float min, float max, int minDurationSamples)
        {
            // this: слева поле, справа параметр с тем же именем.
            this.min = min;
            this.max = max;
            this.minDuration = minDurationSamples;
        }

        // Ищет участки выхода за диапазон в массиве значений.
        // data: Значения сигнала.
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
