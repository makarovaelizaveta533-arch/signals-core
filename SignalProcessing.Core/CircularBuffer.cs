using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Циклический буфер фиксированной ёмкости. При заполнении новый элемент вытесняет самый старый.
    /// Элементы не сдвигаются: хранятся в массиве, а позиция вычисляется по индексу начала.
    /// </summary>
    /// <typeparam name="T">Тип элементов.</typeparam>
    public sealed class CircularBuffer<T>
    {
        // Массив фиксированной длины, создаётся один раз в конструкторе.
        private readonly T[] buffer;

        // Физический индекс самого старого элемента в массиве.
        private int start;

        // Сколько элементов хранится сейчас (от 0 до Capacity).
        private int count;

        /// <summary>
        /// Создаёт пустой буфер заданной ёмкости.
        /// </summary>
        /// <param name="capacity">Ёмкость, количество элементов. Должна быть больше нуля.</param>
        /// <exception cref="ArgumentOutOfRangeException">capacity не положительна.</exception>
        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            Capacity = capacity;
            buffer = new T[capacity];
        }

        /// <summary>
        /// Ёмкость буфера.
        /// </summary>
        public int Capacity { get; }

        /// <summary>
        /// Число хранимых элементов (от 0 до Capacity).
        /// </summary>
        public int Count => count;

        /// <summary>
        /// Истина, если буфер заполнен; следующий Add вытеснит самый старый элемент.
        /// </summary>
        public bool IsFull => Count == Capacity;

        /// <summary>
        /// Добавляет элемент. Если буфер заполнен, самый старый элемент вытесняется.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        public void Add(T item)
        {
            // Никаких сдвигов: новые элементы пишутся по кругу за O(1).
            if (IsFull)
            {
                // Самый старый элемент будет вытеснен, поэтому новый пишем на его место,
                // а началом становится следующий по кругу (остаток от деления).
                buffer[start] = item;
                start = (start + 1) % Capacity;
            }
            else
            {
                // Место после последнего элемента; % Capacity заворачивает индекс.
                buffer[(start + count) % Capacity] = item;
                count++;
            }
        }

        /// <summary>
        /// Элемент по индексу: 0 – самый старый, Count − 1 – самый новый.
        /// </summary>
        /// <param name="index">Индекс от 0 до Count − 1.</param>
        /// <exception cref="ArgumentOutOfRangeException">index меньше 0 или не меньше Count.</exception>
        public T this[int index]
        {
            get
            {
                // Сравнение с Count, а не с Capacity: ячейка может быть свободна.
                if (index < 0 || index >= Count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                return buffer[(start + index) % Capacity];
            }
        }

        /// <summary>
        /// Возвращает копию содержимого от самого старого элемента к самому новому.
        /// </summary>
        /// <returns>Новый массив; изменение массива не влияет на буфер.</returns>
        public T[] ToArray()
        {
            // Копия в логическом порядке: изменение результата не портит буфер.
            T[] result = new T[Count];

            for (int i = 0; i < Count; i++)
                result[i] = this[i];

            return result;
        }

        /// <summary>
        /// Удаляет все элементы. Ёмкость сохраняется.
        /// </summary>
        public void Clear()
        {
            // Обнуляем ячейки (для ссылочных типов это освобождает ссылки),
            // затем сбрасываем индекс начала и счётчик.
            Array.Clear(buffer, 0, buffer.Length);
            start = 0;
            count = 0;
        }
    }
}
