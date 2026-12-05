namespace SignalProcessing.Core
{
    /// <summary>
    /// Генератор прямой: y(t) = k * t + b.
    /// </summary>
    public sealed class LineGenerator : ISignalGenerator
    {
        private readonly float k;
        private readonly float b;

        /// <summary>
        /// Создаёт генератор прямой.
        /// </summary>
        /// <param name="k">Наклон прямой (единиц сигнала в секунду).</param>
        /// <param name="b">Смещение прямой (значение при t = 0).</param>
        public LineGenerator(float k, float b)
        {
            this.k = k;
            this.b = b;
        }

        /// <summary>
        /// Генерирует прямую с заданными параметрами дискретизации.
        /// </summary>
        /// <param name="sampling">Частота квантования и длительность сигнала.</param>
        /// <returns>Новый сигнал с частотой квантования из <paramref name="sampling"/>.</returns>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            float[] data = new float[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                float t = sampling.TimeAt(i);
                data[i] = k * t + b;
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
