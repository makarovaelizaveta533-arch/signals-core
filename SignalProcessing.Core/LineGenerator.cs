namespace SignalProcessing.Core
{
    /// <summary>
    /// Генератор прямой: y(t) = k * t + b.
    /// </summary>
    public sealed class LineGenerator : ISignalGenerator
    {
        private readonly float k;
        private readonly float b;

        // Проверок нет: прямая определена при любых k и b.
        public LineGenerator(float k, float b)
        {
            this.k = k; // this обязателен: иначе присвоили бы параметру, а поле осталось бы 0
            this.b = b;
        }

        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            float[] data = new float[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                // Время отсчёта берём у SamplingParameters, чтобы не дублировать формулу.
                float t = sampling.TimeAt(i);
                data[i] = k * t + b; // int / float даёт вещественное деление
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
