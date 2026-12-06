namespace SignalProcessing.Core
{
    /// <summary>
    /// Генератор сигнала: единый интерфейс для всех типов кривых (паттерн «Стратегия»).
    /// </summary>
    public interface ISignalGenerator
    {
        /// <summary>
        /// Генерирует сигнал с заданными параметрами дискретизации.
        /// </summary>
        /// <param name="sampling">Частота квантования и длительность сигнала.</param>
        /// <returns>Новый сигнал с частотой квантования из <paramref name="sampling"/>.</returns>
        // В параметрах только ОБЩИЕ для всех кривых значения.
        // Индивидуальные (период, наклон, размах) задаются конструктором конкретного генератора,
        // иначе интерфейс перестал бы быть общим.
        SingleChannelSignal Generate(SamplingParameters sampling);
    }
}
