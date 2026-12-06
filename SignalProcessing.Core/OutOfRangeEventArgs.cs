using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Данные события о выходе сигнала за допустимый диапазон: индексы начала и конца участка.
    /// </summary>
    // Наследуется от EventArgs: стандартное требование для данных события.
    public class OutOfRangeEventArgs : EventArgs
    {
        /// <summary>Индекс первой точки участка.</summary>
        // Только чтение: данные события не меняются после создания.
        public int StartIndex { get; }

        /// <summary>Индекс последней точки участка.</summary>
        public int EndIndex { get; }

        /// <summary>
        /// Создаёт данные события.
        /// </summary>
        /// <param name="startIndex">Индекс первой точки участка.</param>
        /// <param name="endIndex">Индекс последней точки участка.</param>
        public OutOfRangeEventArgs(int startIndex, int endIndex)
        {
            // Проверок нет: значения формирует сам анализатор, где они корректны по построению.
            StartIndex = startIndex;
            EndIndex = endIndex;
        }
    }
}
