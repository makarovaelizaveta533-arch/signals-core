using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Генератор синусоиды: y(t) = amplitude * sin(2π / period * (t − phase)).
    /// MainWindow собирает ввод → фабрика выбирает генератор → 
    /// генератор считает синус по SamplingParameters → SingleChannelSignal хранит результат → TimeTick нужен только для отрисовки.
    /// </summary>
    public sealed class SineGenerator : ISignalGenerator
    {
        // readonly: параметры не меняются после создания, генератор без состояния.
        private readonly float period;
        private readonly float phase;
        private readonly float amplitude;

        /// <summary>
        /// Создаёт генератор синусоиды.
        /// </summary>
        /// <param name="period">Период, с. Должен быть строго положительным.</param>
        /// <param name="phase">Фаза (сдвиг), с.</param>
        /// <param name="amplitude">Масштабирующий коэффициент (амплитуда).</param>
        /// <exception cref="ArgumentOutOfRangeException">period не положителен.</exception>
        public SineGenerator(float period, float phase, float amplitude)
        {
            // Нулевой или отрицательный период делает формулу бессмысленной.
            if (period <= 0)
                throw new ArgumentOutOfRangeException(nameof(period), "Период должен быть положительным.");

            this.period = period; // this: слева поле, справа параметр
            this.phase = phase;
            this.amplitude = amplitude;
        }

        /// <summary>
        /// Генерирует синусоиду с заданными параметрами дискретизации.
        /// </summary>
        /// <param name="sampling">Частота квантования и длительность сигнала.</param>
        /// <returns>Новый сигнал с частотой квантования из <paramref name="sampling"/>.</returns>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            float[] data = new float[sampling.SampleCount];

            for (int i = 0; i < data.Length; i++)
            {
                float t = sampling.TimeAt(i);

                // 2π/period = угловая частота; (t − phase) сдвигает сигнал во времени.
                // Math.Sin работает в double, приводим результат к float один раз.
                data[i] = amplitude *
                    (float)Math.Sin(
                        2.0 * Math.PI / period * (t - phase));
            }

            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
