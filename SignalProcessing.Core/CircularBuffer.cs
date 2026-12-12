using System;

namespace SignalProcessing.Core
{
    // Циклический буфер фиксированной ёмкости. При заполнении новый элемент вытесняет самый старый.
    // Элементы не сдвигаются: хранятся в массиве, а позиция вычисляется по индексу начала.
    // T: Тип элементов.
    public sealed class CircularBuffer<T>
    {
        // Массив фиксированной длины, создаётся один раз в конструкторе.
        private readonly T[] buffer;

        // Физический индекс самого старого элемента в массиве.
        private int start;

        // Сколько элементов хранится сейчас (от 0 до Capacity).
        private int count;

        // Создаёт пустой буфер заданной ёмкости.
        // capacity: Ёмкость, количество элементов. Должна быть больше нуля.
        // Исключение ArgumentOutOfRangeException: capacity не положительна.
        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            Capacity = capacity;
            buffer = new T[capacity];
        }

        // Ёмкость буфера.
        public int Capacity { get; }

        // Число хранимых элементов (от 0 до Capacity).
        public int Count => count;

        // Истина, если буфер заполнен; следующий Add вытеснит самый старый элемент.
        public bool IsFull => Count == Capacity;

        // Добавляет элемент. Если буфер заполнен, самый старый элемент вытесняется.
        // item: Добавляемый элемент.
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

        // Элемент по индексу: 0 – самый старый, Count − 1 – самый новый.
        // index: Индекс от 0 до Count − 1.
        // Исключение ArgumentOutOfRangeException: index меньше 0 или не меньше Count.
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

        // Возвращает копию содержимого от самого старого элемента к самому новому.
        // Возвращает: Новый массив; изменение массива не влияет на буфер.
        public T[] ToArray()
        {
            // Копия в логическом порядке: изменение результата не портит буфер.
            T[] result = new T[Count];

            for (int i = 0; i < Count; i++)
                result[i] = this[i];

            return result;
        }

        // Удаляет все элементы. Ёмкость сохраняется.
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
