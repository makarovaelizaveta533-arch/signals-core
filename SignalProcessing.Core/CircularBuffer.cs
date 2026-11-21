using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
namespace SignalProcessing.Core
{
    public sealed class CircularBuffer<T>
    {                        
        private readonly T[] _buffer;
        private int _head; // индекс самого старого элемента
        private int _count;

        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            Capacity = capacity;
            _buffer = new T[capacity];
        }

        public int Capacity { get; }

        public int Count => _count;

        public bool IsFull => Count == Capacity;

        /// <summary>
        /// Добавляет элемент.
        /// Если буфер заполнен, вытесняет самый старый элемент.
        /// </summary>
        public void Add(T item)
        {
            int insertIndex = (_head + _count) % Capacity;

            if (IsFull)
            {
                // Перезаписываем самый старый элемент
                _buffer[_head] = item;
                _head = (_head + 1) % Capacity;
            }
            else
            {
                _buffer[insertIndex] = item;
                _count++;
            }
        }

        /// <summary>
        /// Возвращает элемент по индексу:
        /// 0 — самый старый, Count - 1 — самый новый.
        /// </summary>
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                int actualIndex = (_head + index) % Capacity;
                return _buffer[actualIndex];
            }
        }

        /// <summary>
        /// Возвращает копию содержимого от старого элемента к новому.
        /// </summary>
        public T[] ToArray()
        {
            T[] result = new T[Count];

            for (int i = 0; i < Count; i++)
                result[i] = this[i];

            return result;
        }

        /// <summary>
        /// Удаляет все элементы, сохраняя ёмкость буфера.
        /// </summary>
        public void Clear()
        {
            Array.Clear(_buffer, 0, _buffer.Length);
            _head = 0;
            _count = 0;
        }
    }
}
*/

