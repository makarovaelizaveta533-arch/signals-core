using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Запись сигнала в текстовый файл в формате, который читает <see cref="SingleChannelSignalReader"/>.
    /// </summary>
    public static class SingleChannelSignalWriter
    {
        /// <summary>
        /// Записывает сигнал в файл: первой строкой частота, далее по одному значению в строке.
        /// Числа записываются в инвариантной культуре (десятичный разделитель – точка).
        /// Существующий файл перезаписывается.
        /// </summary>
        /// <param name="signal">Сигнал для записи.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <exception cref="ArgumentNullException">signal или filePath равен null.</exception>
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                writer.WriteLine(signal.Frequency.ToString("R", CultureInfo.InvariantCulture));

                foreach (float value in signal.Data)
                    writer.WriteLine(value.ToString("R", CultureInfo.InvariantCulture));
            }
        }
    }
}
