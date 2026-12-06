using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Запись сигнала в текстовый файл
    /// </summary>
    public static class SingleChannelSignalWriter
    {
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            // Проверки до открытия файла: не создаём его, если запись невозможна.
            // Сигнал для записи не существует
            // Путь к файлу отсутствует
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            // false = перезаписать файл, а не дописывать. using закроет поток.
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                // "R" (round-trip): кратчайший текст, который читается обратно бит в бит. Чтоб сохранить точность
                // InvariantCulture: точка, а не запятая.
                writer.WriteLine(signal.Frequency.ToString("R", CultureInfo.InvariantCulture));

                foreach (float value in signal.Data)
                    writer.WriteLine(value.ToString("R", CultureInfo.InvariantCulture));
            }
        }
    }
}
