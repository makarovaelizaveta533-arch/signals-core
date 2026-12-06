using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Офлайн-фильтр скользящего среднего. Для каждого отсчёта используется окно,
    /// центрированное на нём: y[i] = (x[i − M] + … + x[i + M]) / windowSize, M = (windowSize − 1) / 2.
    /// За пределами сигнала подставляются крайние значения.
    /// </summary>
    public static class OfflineFilter
    {
        /// <summary>
        /// Сглаживает сигнал.
        /// </summary>
        /// <param name="data">Исходные значения. Не изменяются.</param>
        /// <param name="windowSize">Размер окна в отсчётах. Должен быть положительным и нечётным.</param>
        /// <returns>Новый массив той же длины.</returns>
        /// <exception cref="ArgumentNullException">data равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">windowSize не положителен или чётен.</exception>
        public static float[] Filter(float[] data, int windowSize)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            // У чётного окна нет центрального отсчёта, поэтому разрешено только нечётное.
            if (windowSize <= 0 || windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize),
                    "Размер окна должен быть положительным и нечётным.");

            // На пустом массиве нечего фильтровать, а data[0] ниже не существует.
            if (data.Length == 0)
                return new float[0];

            // Полуширина окна: сколько отсчётов слева и справа от центрального.
            int m = (windowSize - 1) / 2;

            // Расширенный массив: исходный сигнал плюс m копий краёв с каждой стороны.
            // Так в цикле не нужно проверять границы.
            float[] extended = new float[data.Length + 2 * m];

            for (int i = 0; i < m; i++)
                extended[i] = data[0]; // слева повторяем первое значение

            Array.Copy(data, 0, extended, m, data.Length); // сам сигнал в середину

            for (int i = 0; i < m; i++)
                extended[m + data.Length + i] = data[data.Length - 1]; // справа повторяем последнее

            float[] result = new float[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                float sum = 0;

                // Окно из windowSize подряд идущих элементов расширенного массива.
                for (int j = i; j < i + windowSize; j++)
                    sum += extended[j];

                result[i] = sum / windowSize; // среднее по окну
            }

            // data только читался, результат — новый массив.
            return result;
        }
    }
}
