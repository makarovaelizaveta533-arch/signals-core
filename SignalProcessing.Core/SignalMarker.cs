using System;

namespace SignalProcessing.Core
{
    // Маркер события в сигнале: номер отсчёта и направление пересечения порога.
    // Неизменяемый класс.
    public sealed class SignalMarker
    {
        // Индекс отсчёта, в котором зафиксировано пересечение (с 0).
        public int SampleIndex { get; }

        // Направление пересечения порога.
        public CrossingDirection Direction { get; }

        // Создаёт маркер пересечения.
        // sampleIndex: Индекс отсчёта (с 0). Не может быть отрицательным.
        // direction: Направление пересечения. Должно быть значением CrossingDirection.
        // Исключение ArgumentOutOfRangeException: sampleIndex отрицателен
        // или direction не является значением перечисления CrossingDirection.
        public SignalMarker(int sampleIndex, CrossingDirection direction)
        {
            // Отсчёты нумеруются с нуля: отрицательного индекса не существует.
            if (sampleIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(sampleIndex));

            // enum в C# хранится как число, поэтому (CrossingDirection)42 компилируется.
            // IsDefined отсекает значения, которых нет среди Up/Down.
            if (!Enum.IsDefined(typeof(CrossingDirection), direction))
                throw new ArgumentOutOfRangeException(nameof(direction));

            SampleIndex = sampleIndex;
            Direction = direction;
        }
    }
}
