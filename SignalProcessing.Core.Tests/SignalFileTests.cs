using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // IDisposable: xUnit вызывает Dispose после КАЖДОГО теста,
    // а конструктор создаёт временный файл перед каждым тестом.
    public class SignalFileTests : IDisposable
    {
        private readonly string _filePath;

        public SignalFileTests()
        {
            // Уникальный путь во временном каталоге: не пишем в постоянные папки.
            _filePath = Path.GetTempFileName();
        }

        public void Dispose()
        {
            // Убираем за собой; проверка на существование защищает от двойного удаления.
            if (File.Exists(_filePath))
                File.Delete(_filePath);
        }

        [Fact]
        public void WriteAndRead_ValidSignal_ReturnsSameValues()
        {
            // Round-trip: записали и прочитали обратно.
            var signal = new SingleChannelSignal(new float[] { 0.5f, -1.25f, 3f, 0.1f }, 250f);

            SingleChannelSignalWriter.Write(signal, _filePath);
            SingleChannelSignal readSignal = SingleChannelSignalReader.Read(_filePath);

            Assert.Equal(250f, readSignal.Frequency, 1e-5f);
            AssertSignal.Equal(signal.Data, readSignal.Data);
        }

        [Fact]
        public void Read_OnlyFrequency_ReturnsEmptySignal()
        {
            // Файл только из частоты = сигнал без отсчётов.
            File.WriteAllLines(_filePath, new[] { "100" });

            SingleChannelSignal readSignal = SingleChannelSignalReader.Read(_filePath);

            Assert.Equal(100f, readSignal.Frequency, 1e-5f);
            Assert.Empty(readSignal.Data);
        }

        // MemberData нужен, когда наборы данных нельзя записать константами InlineData.
        public static IEnumerable<object[]> InvalidSignalData => new List<object[]>
        {
            new object[] { new string[] { } },              // пустой файл
            new object[] { new string[] { "100", "abc" } }, // нечисловое значение
            new object[] { new string[] { "0", "1.5" } },   // неположительная частота
        };

        [Theory]
        [MemberData(nameof(InvalidSignalData))]
        public void Read_InvalidData_ThrowsInvalidDataException(string[] lines)
        {
            File.WriteAllLines(_filePath, lines);

            // Точный тип: InvalidDataException, а не любое IOException.
            Assert.Throws<InvalidDataException>(
                () => SingleChannelSignalReader.Read(_filePath));
        }
    }
}
