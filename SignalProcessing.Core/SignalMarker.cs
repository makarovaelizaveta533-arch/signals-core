using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Маркер события в сигнале: номер отсчёта и направление пересечения порога.
    /// Неизменяемый класс.
    /// </summary>
    public sealed class SignalMarker
    {
        /// <summary>Индекс отсчёта, в котором зафиксировано пересечение (с 0).</summary>
        public int SampleIndex { get; }

        /// <summary>Направление пересечения порога.</summary>
        public CrossingDirection Direction { get; }

        /// <summary>
        /// Создаёт маркер пересечения.
        /// </summary>
        /// <param name="sampleIndex">Индекс отсчёта (с 0). Не может быть отрицательным.</param>
        /// <param name="direction">Направление пересечения. Должно быть значением <see cref="CrossingDirection"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// sampleIndex отрицателен или direction не является значением перечисления <see cref="CrossingDirection"/>.
        /// </exception>
        public SignalMarker(int sampleIndex, CrossingDirection direction)
        {
            if (sampleIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(sampleIndex));

            if (!Enum.IsDefined(typeof(CrossingDirection), direction))
                throw new ArgumentOutOfRangeException(nameof(direction));

            SampleIndex = sampleIndex;
            Direction = direction;
        }
    }
}
