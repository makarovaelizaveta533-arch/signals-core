using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Анализатор пересечений сигналом заданного порога.
    /// Не хранит состояния между вызовами и не изменяет исходный сигнал.
    /// </summary>
    public sealed class ThresholdAnalyzer
    {
        /// <summary>
        /// Событие о найденном пересечении порога. Генерируется ровно один раз на каждый маркер.
        /// </summary>
        // Паттерн Observer: источник не знает подписчиков, только рассылает уведомления.
        // Подписка снаружи возможна лишь через += и -=.
        public event EventHandler<MarkerDetectedEventArgs> MarkerDetected;

        /// <summary>
        /// Находит пересечения порога и генерирует событие <see cref="MarkerDetected"/> на каждый маркер.
        /// </summary>
        /// <param name="signal">Анализируемый сигнал. Не изменяется.</param>
        /// <param name="threshold">Порог. Не может быть NaN или бесконечностью.</param>
        /// <exception cref="ArgumentNullException">signal равен null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">threshold равен NaN или бесконечности.</exception>
        /// <exception cref="ArgumentException">Среди отсчётов сигнала есть NaN или бесконечность.</exception>
        public void Analyze(SingleChannelSignal signal, float threshold)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            // С NaN любое сравнение ложно, пересечения пропали бы молча.
            if (float.IsNaN(threshold) || float.IsInfinity(threshold))
                throw new ArgumentOutOfRangeException(
                    nameof(threshold),
                    "Порог не может быть NaN или бесконечностью.");

            // Проверяем ВЕСЬ сигнал до анализа: иначе часть событий успела бы
            // уйти подписчикам до обнаружения некорректного значения.
            for (int i = 0; i < signal.Data.Length; i++)
            {
                if (float.IsNaN(signal.Data[i]) || float.IsInfinity(signal.Data[i]))
                    throw new ArgumentException(
                        "Сигнал содержит NaN или бесконечность.",
                        nameof(signal));
            }

            // i начинается с 1: пересечение определяется парой соседних отсчётов,
            // и первому из них не с чем сравниваться.
            for (int i = 1; i < signal.Data.Length; i++)
            {
                // nullable хранит и «пересечения нет» (null), и конкретное направление.
                CrossingDirection? direction = null;

                // Равенство порогу относится к верхней области (>=), поэтому
                // плато на уровне порога не даёт повторных событий.
                if (signal.Data[i - 1] < threshold && signal.Data[i] >= threshold)
                    direction = CrossingDirection.Up;
                else if (signal.Data[i - 1] >= threshold && signal.Data[i] < threshold)
                    direction = CrossingDirection.Down;

                if (direction.HasValue)
                {
                    var marker = new SignalMarker(i, direction.Value);

                    // ?.Invoke: без подписчиков событие равно null, и вызов просто
                    // пропускается — анализ работает и в одиночку.
                    // Событие рассылается сразу, по мере обнаружения.
                    MarkerDetected?.Invoke(this, new MarkerDetectedEventArgs(signal, marker));
                }
            }
        }
    }
}
