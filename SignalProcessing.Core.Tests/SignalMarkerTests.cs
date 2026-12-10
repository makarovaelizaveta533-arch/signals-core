using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    /// <summary>
    /// Тесты класса SignalMarker: хранение данных и проверки конструктора.
    /// </summary>
    public class SignalMarkerTests
    {
        // Проверка № 1 из задания: корректные значения сохраняются в свойствах.
        [Fact]
        public void Constructor_ValidValues_SetsProperties()
        {
            var marker = new SignalMarker(3, CrossingDirection.Up);

            Assert.Equal(3, marker.SampleIndex);
            Assert.Equal(CrossingDirection.Up, marker.Direction);
        }

        // Проверка № 2 (часть 1): отрицательный индекс запрещён.
        [Fact]
        public void Constructor_NegativeIndex_ThrowsArgumentOutOfRangeException()
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(
                () => new SignalMarker(-1, CrossingDirection.Up));

            // ParamName показывает, какой именно аргумент неверен.
            Assert.Equal("sampleIndex", ex.ParamName);
        }

        // Проверка № 2 (часть 2): направление обязано быть Up или Down.
        [Fact]
        public void Constructor_UndefinedDirection_ThrowsArgumentOutOfRangeException()
        {
            var ex = Assert.Throws<ArgumentOutOfRangeException>(
                () => new SignalMarker(0, (CrossingDirection)42));

            Assert.Equal("direction", ex.ParamName);
        }
    }
}
