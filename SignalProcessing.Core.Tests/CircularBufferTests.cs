using SignalProcessing.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class CircularBufferTests
    {
        [Fact]
        public void Add_BeyondCapacity_OldestElementsAreDropped()
        {
            var buffer = new CircularBuffer<int>(3);
            for (int i = 1; i <= 5; i++)
                buffer.Add(i);
            // После переполнения хранятся три последних, в логическом порядке.
            Assert.Equal(3, buffer.Count);
            Assert.Equal(new[] { 3, 4, 5 }, buffer.ToArray());
            Assert.Equal(3, buffer[0]); // 0 = самый старый
            Assert.Equal(5, buffer[2]); // Count-1 = самый новый
        }
        [Theory]
        [InlineData(-1)]
        [InlineData(2)] // меньше ёмкости (5), но не меньше Count (2) — это и проверяется
        public void Indexer_OutOfRange_Throws(int index)
        {
            var buffer = new CircularBuffer<int>(5);
            buffer.Add(10);
            buffer.Add(20);
            Assert.Throws<ArgumentOutOfRangeException>(() => buffer[index]);
        }
        [Fact]
        public void NewBuffer_HasCorrectInitialState()
        {
            var buffer = new CircularBuffer<int>(4);

            // Новый буфер пуст, но ёмкость уже задана.
            Assert.Equal(4, buffer.Capacity);
            Assert.Equal(0, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Empty(buffer.ToArray());
        }

        [Fact]
        public void AddTwoElements_PreservesOrder()
        {
            var buffer = new CircularBuffer<int>(4);

            buffer.Add(10);
            buffer.Add(20);

            // Порядок от старого к новому.
            Assert.Equal(2, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Equal(new[] { 10, 20 }, buffer.ToArray());
        }

        [Fact]
        public void AddCapacityElements_MakesBufferFull()
        {
            var buffer = new CircularBuffer<int>(4);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);
            buffer.Add(4);

            // Ровно Capacity элементов = буфер полон.
            Assert.Equal(4, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(new[] { 1, 2, 3, 4 }, buffer.ToArray());
        }

        [Fact]
        public void CapacityOne_KeepsOnlyLastElement()
        {
            var buffer = new CircularBuffer<int>(1);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);

            // Ёмкость 1: каждый новый элемент вытесняет предыдущий.
            Assert.Equal(1, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(new[] { 3 }, buffer.ToArray());
            Assert.Equal(3, buffer[0]);
        }

        [Fact]
        public void AddingNumbersFromOneToThousand_KeepsLastSeven()
        {
            var buffer = new CircularBuffer<int>(7);

            for (int i = 1; i <= 1000; i++)
            {
                buffer.Add(i);
            }

            // Хранятся ровно последние семь чисел.
            Assert.Equal(7, buffer.Count);
            Assert.True(buffer.IsFull);
            Assert.Equal(
                new[] { 994, 995, 996, 997, 998, 999, 1000 },
                buffer.ToArray());
        }

        [Fact]
        public void ClearAfterOverflow_AllowsAddingNewElement()
        {
            var buffer = new CircularBuffer<int>(3);

            buffer.Add(1);
            buffer.Add(2);
            buffer.Add(3);
            buffer.Add(4);
            buffer.Add(5);

            buffer.Clear();
            buffer.Add(100);

            // После Clear буфер ведёт себя как новый.
            Assert.Equal(1, buffer.Count);
            Assert.False(buffer.IsFull);
            Assert.Equal(100, buffer[0]);
            Assert.Equal(new[] { 100 }, buffer.ToArray());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void ConstructorWithInvalidCapacity_ThrowsException(int capacity)
        {
            // Ёмкость обязана быть положительной.
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new CircularBuffer<int>(capacity));
        }
    }
}
