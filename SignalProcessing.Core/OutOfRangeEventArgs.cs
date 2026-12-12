using System;

namespace SignalProcessing.Core
{
    // Данные события о выходе сигнала за допустимый диапазон: индексы начала и конца участка.
    // Наследуется от EventArgs: стандартное требование для данных события.
    public class OutOfRangeEventArgs : EventArgs
    {
        // Индекс первой точки участка.
        // Только чтение: данные события не меняются после создания.
        public int StartIndex { get; }

        // Индекс последней точки участка.
        public int EndIndex { get; }

        // Создаёт данные события.
        // startIndex: Индекс первой точки участка.
        // endIndex: Индекс последней точки участка.
        public OutOfRangeEventArgs(int startIndex, int endIndex)
        {
            // Проверок нет: значения формирует сам анализатор, где они корректны по построению.
            StartIndex = startIndex;
            EndIndex = endIndex;
        }
    }
}
