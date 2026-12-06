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
        public static SingleChannelSignal Read(string filePath)
        {
            // using гарантирует закрытие файла даже при исключении.
            using (StreamReader reader = new StreamReader(filePath))
            {
                string freqLine = reader.ReadLine();

                // null = строки нет: файл пуст.
                if (freqLine == null)
                    throw new InvalidDataException("Строка 1: файл пуст, ожидалась частота квантования.");

                // TryParse не бросает исключение: сами выбираем тип и текст ошибки.
                // InvariantCulture: точка как разделитель
                if (!float.TryParse(freqLine, NumberStyles.Float, CultureInfo.InvariantCulture, out float frequency))
                    throw new InvalidDataException($"Строка 1: некорректная частота '{freqLine}'.");

                if (frequency <= 0)
                    throw new InvalidDataException($"Строка 1: частота должна быть положительной, получено '{freqLine}'.");

                // Длина файла заранее неизвестна, поэтому List, а не массив.
                var values = new List<float>();
                int lineNumber = 1;
                string line;

                // Присваивание в условии: читаем строку и сразу проверяем на конец файла.
                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++; // частота была строкой 1, первое значение = строка 2

                    if (!float.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
                        throw new InvalidDataException($"Строка {lineNumber}: некорректное значение '{line}'.");

                    values.Add(value);
                }

                // ToArray копирует список в обычный массив.
                return new SingleChannelSignal(values.ToArray(), frequency);
            }
        }
    }
}
