namespace SignalProcessing.Core
{
    // Параметры генератора синусоиды
    public sealed class SineParameters : GeneratorParameters
    {
        // Период, с.
        public float Period { get; set; }

        // Фаза (сдвиг), с.
        public float Phase { get; set; }

        // Масштабирующий коэффициент (амплитуда).
        // Валидация периода выполняется в SineGenerator: класс-данные её не делает.
        public float Amplitude { get; set; }
    }
}
