namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры генератора белого шума.
    /// </summary>
    public sealed class NoiseParameters : GeneratorParameters
    {
        /// <summary>Размах шума: значения лежат на отрезке [−Range, Range].</summary>
        public float Range { get; set; }
    }
}
