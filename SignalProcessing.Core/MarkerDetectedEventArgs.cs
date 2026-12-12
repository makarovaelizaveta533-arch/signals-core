using System;

namespace SignalProcessing.Core
{
    // Данные события об обнаруженном пересечении порога.
    public sealed class MarkerDetectedEventArgs : EventArgs
    {
        // Сигнал, в котором найдено пересечение.
        public SingleChannelSignal Signal { get; }

        // Найденный маркер.
        public SignalMarker Marker { get; }

        // Момент времени отсчёта, с (от начала сигнала).
        public float Time { get; }

        // Значение сигнала в отсчёте, где найдено пересечение.
        public float Value { get; }

        // Создаёт данные события. Время и значение вычисляются по сигналу и маркеру.
        // signal: Сигнал, в котором найдено пересечение.
        // marker: Найденный маркер.
        // Исключение ArgumentNullException: signal или marker равен null.
        // Исключение ArgumentOutOfRangeException: индекс маркера не меньше длины SingleChannelSignal.Data.
        public MarkerDetectedEventArgs(
            SingleChannelSignal signal, SignalMarker marker)
        {
            // Проверяем null сразу: ниже читаются signal.Data и marker.SampleIndex.
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (marker == null)
                throw new ArgumentNullException(nameof(marker));

            // Индекс маркера должен существовать в сигнале, иначе упало бы Data[...].
            // Проверка заранее даёт исключение с понятным именем marker.
            if (marker.SampleIndex >= signal.Data.Length)
                throw new ArgumentOutOfRangeException(nameof(marker));

            Signal = signal;
            Marker = marker;

            // Время и значение считаются один раз здесь, чтобы обработчики окна
            // не повторяли формулы. Деление int / float даёт вещественный результат.
            Time = marker.SampleIndex / signal.Frequency;
            Value = signal.Data[marker.SampleIndex];
        }
    }
}
