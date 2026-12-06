using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Данные события об обнаруженном пересечении порога.
    /// </summary>
    public sealed class MarkerDetectedEventArgs : EventArgs
    {
        /// <summary>Сигнал, в котором найдено пересечение.</summary>
        public SingleChannelSignal Signal { get; }

        /// <summary>Найденный маркер.</summary>
        public SignalMarker Marker { get; }

        /// <summary>Момент времени отсчёта, с (от начала сигнала).</summary>
        public float Time { get; }

        /// <summary>Значение сигнала в отсчёте, где найдено пересечение.</summary>
        public float Value { get; }

        /// <summary>
        /// Создаёт данные события. Время и значение вычисляются по сигналу и маркеру.
        /// </summary>
        /// <param name="signal">Сигнал, в котором найдено пересечение.</param>
        /// <param name="marker">Найденный маркер.</param>
        /// <exception cref="ArgumentNullException">signal или marker равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Индекс маркера не меньше длины <see cref="SingleChannelSignal.Data"/>.</exception>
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
