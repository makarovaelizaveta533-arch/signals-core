using System;

namespace SignalProcessing.Core
{
    // Сглаживание сигнала (скользящее среднее): убирает шум, усредняя соседние отсчёты.
    // Значение y[i] = (x[i − windowSize + 1] + … + x[i]) / windowSize. Отсчёты до начала
    // обрабатываются по кусочкам, как будто данные приходят по одному.
    // Результат тот же по форме, но чуть отстаёт вправо.
    // Применять, когда данные приходят частями.
    public class OnlineFilter
    {
        private readonly int windowSize;

        // Окно последних отсчётов: позволяет не пересчитывать сумму целиком.
        private readonly CircularBuffer<float> buffer;

        // Скользящая сумма окна. double, чтобы ошибка округления не накапливалась.
        private double sum;

        // Создаёт фильтр с заданным размером окна.
        // windowSize: Размер окна в отсчётах. Должен быть положительным; чётность не важна.
        // Исключение ArgumentOutOfRangeException: windowSize не положителен.
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize));

            this.windowSize = windowSize;
            buffer = new CircularBuffer<float>(windowSize);
        }

        // Обрабатывает очередной кусок сигнала. Исходный массив не изменяется.
        // data: Отсчёты куска. Пустой массив допустим.
        // Возвращает: Новый массив той же длины с отфильтрованными значениями.
        // Исключение ArgumentNullException: data равен null.
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            float[] result = new float[data.Length];

            // Пустой кусок ничего не меняет в состоянии фильтра.
            if (data.Length == 0)
                return result;

            // Пустой буфер = начало нового сигнала (после создания или Reset).
            if (buffer.Count == 0)
            {
                float firstValue = data[0];

                // Правило начала: отсчёты «до сигнала» равны первому.
                for (int j = 0; j < windowSize - 1; j++)
                    buffer.Add(firstValue);

                // Приведение к double важно: иначе сумма посчиталась бы во float.
                sum = (double)(windowSize - 1) * firstValue;
            }

            for (int i = 0; i < data.Length; i++)
            {
                float value = data[i];

                // Если буфер полон, самый старый отсчёт будет вытеснен Add,
                // поэтому вычитаем его из суммы ДО добавления нового.
                if (buffer.IsFull)
                    sum -= buffer[0];

                buffer.Add(value);
                sum += value;

                // Деление в double, усечение до float только в результате.
                result[i] = (float)(sum / windowSize);
            }

            return result;
        }

        // Сбрасывает состояние фильтра: следующий вызов Filter начинает новый сигнал.
        public void Reset()
        {
            buffer.Clear();
            sum = 0.0;
        }
    }
}
