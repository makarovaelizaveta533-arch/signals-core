namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры генератора синусоиды.
    /// </summary>
    public sealed class SineParameters : GeneratorParameters
    {
        /// <summary>Период, с.</summary>
        public float Period { get; set; }

        /// <summary>Фаза (сдвиг), с.</summary>
        public float Phase { get; set; }

        /// <summary>Масштабирующий коэффициент (амплитуда).</summary>
        // Валидация периода выполняется в SineGenerator: класс-данные её не делает.
        public float Amplitude { get; set; }
    }
}
