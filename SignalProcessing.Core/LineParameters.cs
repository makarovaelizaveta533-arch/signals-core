namespace SignalProcessing.Core
{
    /// <summary>
    /// Параметры генератора прямой. Только при нажатии «Сгенерировать», если в списке выбран тип Line: считывание из полей ввода
    /// </summary>
    // sealed: законченный набор данных, наследование не предполагается.
    // { get; set; }: значения заполняются из полей ввода после создания объекта.
    public sealed class LineParameters : GeneratorParameters
    {
        /// <summary>Наклон прямой (единиц сигнала в секунду).</summary>
        public float K { get; set; }

        /// <summary>Смещение прямой (значение при t = 0).</summary>
        public float B { get; set; }
    }
}
