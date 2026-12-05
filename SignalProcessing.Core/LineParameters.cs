namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры генератора прямой.
    /// </summary>
    public sealed class LineParameters : GeneratorParameters
    {
        /// <summary>Наклон прямой (единиц сигнала в секунду).</summary>
        public float K { get; set; }

        /// <summary>Смещение прямой (значение при t = 0).</summary>
        public float B { get; set; }
    }
}
