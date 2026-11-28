namespace SignalProcessing.Core
{
    /// <summary>
    /// Направление пересечения сигналом заданного порога.
    /// </summary>
    public enum CrossingDirection
    {
        /// <summary>Пересечение вверх: значение стало не ниже порога.</summary>
        Up,

        /// <summary>Пересечение вниз: значение стало ниже порога.</summary>
        Down
    }
}
