using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalFileTests : IDisposable
    {
        private readonly string _filePath;

        public SignalFileTests()
        {
            _filePath = Path.GetTempFileName();
        }

        public void Dispose()
        {
            if (File.Exists(_filePath))
                File.Delete(_filePath);
        }

        [Fact]
        public void WriteAndRead_ValidSignal_ReturnsSameValues()
        {
            var signal = new SingleChannelSignal(new float[] { 0.5f, -1.25f, 3f, 0.1f }, 250f);

            SingleChannelSignalWriter.Write(signal, _filePath);
            SingleChannelSignal readSignal = SingleChannelSignalReader.Read(_filePath);

            Assert.Equal(250f, readSignal.Frequency, 1e-5f);
            AssertSignal.Equal(signal.Data, readSignal.Data);
        }

        [Fact]
        public void Read_OnlyFrequency_ReturnsEmptySignal()
        {
            File.WriteAllLines(_filePath, new[] { "100" });

            SingleChannelSignal readSignal = SingleChannelSignalReader.Read(_filePath);

            Assert.Equal(100f, readSignal.Frequency, 1e-5f);
            Assert.Empty(readSignal.Data);
        }

        public static IEnumerable<object[]> InvalidSignalData => new List<object[]>
        {
            new object[] { new string[] { } },
            new object[] { new string[] { "100", "abc" } },
            new object[] { new string[] { "0", "1.5" } },
        };

        [Theory]
        [MemberData(nameof(InvalidSignalData))]
        public void Read_InvalidData_ThrowsInvalidDataException(string[] lines)
        {
            File.WriteAllLines(_filePath, lines);

            Assert.Throws<InvalidDataException>(
                () => SingleChannelSignalReader.Read(_filePath));
        }
    }
}
