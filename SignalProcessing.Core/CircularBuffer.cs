using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    public sealed class CircularBuffer<T>
    {
        private readonly T[] buffer;
        private int start;
        private int count;

        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            Capacity = capacity;
            buffer = new T[capacity];
        }

        public int Capacity { get; }

        public int Count => count;

        public bool IsFull => Count == Capacity;

        /// <summary>
        /// Добавляет элемент.
        /// Если буфер заполнен, вытесняет самый старый элемент.
        /// </summary>
        public void Add(T item)
        {
            int index = (start + count) % Capacity;

            if (IsFull)
            {
                buffer[start] = item;
                start = (start + 1) % Capacity;
            }
            else
            {
                buffer[index] = item;
                count++;
            }
        }

        /// <summary>
        /// 0 — самый старый элемент,
        /// Count - 1 — самый новый.
        /// </summary>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                return buffer[(start + index) % Capacity];
            }
        }

        /// <summary>
        /// Возвращает копию элементов от старого к новому.
        /// </summary>
        public T[] ToArray()
        {
            T[] result = new T[Count];

            for (int i = 0; i < Count; i++)
            {
                result[i] = this[i];
            }

            return result;
        }

        /// <summary>
        /// Очищает буфер, не изменяя его ёмкость.
        /// </summary>
        public void Clear()
        {
            Array.Clear(buffer, 0, buffer.Length);
            start = 0;
            count = 0;
        }
    }
}
