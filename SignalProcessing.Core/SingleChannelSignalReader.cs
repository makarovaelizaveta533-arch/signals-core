using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Чтение сигнала из текстового файла. Первая строка – частота квантования (Гц),
    /// каждая следующая строка – одно значение сигнала.
    /// </summary>
    public static class SingleChannelSignalReader
    {
        /// <summary>
        /// Читает сигнал из файла.
        /// </summary>
        /// <param name="filePath">Путь к текстовому файлу сигнала.</param>
        /// <returns>Сигнал с частотой из первой строки и значениями из последующих строк.</returns>
        /// <exception cref="InvalidDataException">
        /// Файл пуст, частота не является числом или не положительна, либо какое-то значение
        /// не является числом. Сообщение содержит номер строки с ошибкой.
        /// </exception>
        public static SingleChannelSignal Read(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string freqLine = reader.ReadLine();

                if (freqLine == null)
                    throw new InvalidDataException("Строка 1: файл пуст, ожидалась частота квантования.");

                if (!float.TryParse(freqLine, NumberStyles.Float, CultureInfo.InvariantCulture, out float frequency))
                    throw new InvalidDataException($"Строка 1: некорректная частота '{freqLine}'.");

                if (frequency <= 0)
                    throw new InvalidDataException($"Строка 1: частота должна быть положительной, получено '{freqLine}'.");

                var values = new List<float>();
                int lineNumber = 1;
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;

                    if (!float.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                        throw new InvalidDataException($"Строка {lineNumber}: некорректное значение '{line}'.");

                    values.Add(value);
                }

                return new SingleChannelSignal(values.ToArray(), frequency);
            }
        }
    }
}
