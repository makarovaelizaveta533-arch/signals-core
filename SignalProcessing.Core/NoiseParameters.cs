namespace SignalProcessing.Core
{
    // Параметры генератора белого шума
    public sealed class NoiseParameters : GeneratorParameters
    {
        // Размах шума: значения лежат в полуинтервале [−Range, Range).
        // Проверка неотрицательности — в конструкторе NoiseGenerator, а не здесь:
        // класс-данные не несёт инвариантов и заполняется поэтапно из UI.
        public float Range { get; set; }
    }
}
