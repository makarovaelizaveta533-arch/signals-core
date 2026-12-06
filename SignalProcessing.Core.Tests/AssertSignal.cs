using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    // Вспомогательный класс для сравнения массивов float с допуском.
    // В xUnit нет встроенного сравнения вещественных массивов с допуском.
    internal static class AssertSignal
    {
        public static void Equal(float[] expected, float[] actual, float tolerance = 1e-5f)
        {
            // Сначала null и длина: иначе цикл ниже упадёт не с понятным сообщением.
            Assert.NotNull(actual);
            Assert.Equal(expected.Length, actual.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                // Assert.True с сообщением: при падении видно индекс, оба значения и допуск.
                Assert.True(Math.Abs(expected[i] - actual[i]) <= tolerance,
                    $"Расхождение на индексе {i}: ожидалось {expected[i]}, получено {actual[i]}, допуск {tolerance}.");
            }
        }
    }
}
