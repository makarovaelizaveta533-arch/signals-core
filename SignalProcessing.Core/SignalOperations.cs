using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Операции над сигналами одинаковой частоты: поэлементная сумма и последовательная склейка.
    /// </summary>
    public static class SignalOperations
    {
        /// <summary>
        /// Поэлементная сумма сигналов. Длина результата равна наибольшей длине;
        /// короткий сигнал за пределами своей длины считается нулевым.
        /// </summary>
        /// <param name="signals">Список сигналов с одинаковой частотой.</param>
        /// <returns>Новый сигнал с частотой исходных; исходные сигналы не изменяются.</returns>
        /// <exception cref="ArgumentNullException">signals равен null или содержит null.</exception>
        /// <exception cref="ArgumentException">Список пуст или частоты различаются более чем на 1e-5 Гц.</exception>
        public static SingleChannelSignal Sum(IReadOnlyList<SingleChannelSignal> signals)
        {
            // Общая проверка: null, пустой список, null внутри, разные частоты.
            float frequency = CheckAndGetFrequency(signals);

            // Длина результата = самый длинный сигнал.
            int maxLength = 0;
            foreach (SingleChannelSignal s in signals)
                if (s.Data.Length > maxLength)
                    maxLength = s.Data.Length;

            float[] result = new float[maxLength];

            // Короткий сигнал просто не доходит до конца массива —
            // его отсутствующие значения остаются нулевыми.
            foreach (SingleChannelSignal s in signals)
                for (int i = 0; i < s.Data.Length; i++)
                    result[i] += s.Data[i];

            return new SingleChannelSignal(result, frequency);
        }

        /// <summary>
        /// Последовательная склейка сигналов в порядке следования в списке.
        /// </summary>
        /// <param name="signals">Список сигналов с одинаковой частотой.</param>
        /// <returns>Новый сигнал длиной, равной сумме длин; исходные сигналы не изменяются.</returns>
        /// <exception cref="ArgumentNullException">signals равен null или содержит null.</exception>
        /// <exception cref="ArgumentException">Список пуст или частоты различаются более чем на 1e-5 Гц.</exception>
        public static SingleChannelSignal Concat(IReadOnlyList<SingleChannelSignal> signals)
        {
            float frequency = CheckAndGetFrequency(signals);

            int totalLength = 0;
            foreach (SingleChannelSignal s in signals)
                totalLength += s.Data.Length;

            float[] result = new float[totalLength];
            int offset = 0; // куда писать очередной сигнал

            foreach (SingleChannelSignal s in signals)
            {
                // Блочное копирование быстрее поэлементного цикла.
                Array.Copy(s.Data, 0, result, offset, s.Data.Length);
                offset += s.Data.Length;
            }

            return new SingleChannelSignal(result, frequency);
        }

        // Общая валидация для обеих операций; возвращает частоту сигналов.
        private static float CheckAndGetFrequency(IReadOnlyList<SingleChannelSignal> signals)
        {
            if (signals == null)
                throw new ArgumentNullException(nameof(signals));

            // Пустой список: нельзя взять signals[0] для частоты.
            if (signals.Count == 0)
                throw new ArgumentException("Список сигналов пуст.", nameof(signals));

            foreach (SingleChannelSignal s in signals)
                if (s == null)
                    throw new ArgumentNullException(nameof(signals), "Список содержит null.");

            float frequency = signals[0].Frequency;

            // Допуск 1e-5 Гц: float неточен, но реальные частоты различаются сильно.
            foreach (SingleChannelSignal s in signals)
                if (Math.Abs(s.Frequency - frequency) > 1e-5f)
                    throw new ArgumentException(
                        $"Частоты сигналов различаются: {frequency} Гц и {s.Frequency} Гц.",
                        nameof(signals));

            return frequency;
        }
    }
}
