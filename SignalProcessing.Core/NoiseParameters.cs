namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры генератора белого шума.
    /// </summary>
    public sealed class NoiseParameters : GeneratorParameters
    {
        /// <summary>Размах шума: значения лежат на отрезке [−Range, Range].</summary>
        // Проверка неотрицательности — в конструкторе NoiseGenerator, а не здесь:
        // класс-данные не несёт инвариантов и заполняется поэтапно из UI.
        public float Range { get; set; }
    }
}
