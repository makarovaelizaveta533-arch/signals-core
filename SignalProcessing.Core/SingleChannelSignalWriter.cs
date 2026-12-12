using System;
using System.Globalization;
using System.IO;

namespace SignalProcessing.Core
{
    // Запись сигнала в текстовый файл.
    public static class SingleChannelSignalWriter
    {
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            // Проверяем входные данные до открытия файла,
            // чтобы не создавать его, если запись невозможна.
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));

            if (filePath == null)
                throw new ArgumentNullException(nameof(filePath));

            // false = перезаписать файл, а не дописывать. using закроет поток.
            using (StreamWriter writer = new StreamWriter(filePath, false))
            {
                // "R" (round-trip): кратчайший текст, который читается обратно бит в бит.
                // Так сохраняется точность. InvariantCulture: точка, а не запятая.
                writer.WriteLine(signal.Frequency.ToString("R", CultureInfo.InvariantCulture));

                foreach (float value in signal.Data)
                    writer.WriteLine(value.ToString("R", CultureInfo.InvariantCulture));
            }
        }
    }
}
