using System;

namespace SignalProcessing.Core
{
    // Генератор синусоиды: y(t) = amplitude * sin(2π / period * (t − phase)).
    // MainWindow собирает ввод → фабрика выбирает генератор →
    // генератор считает синус по SamplingParameters → SingleChannelSignal хранит результат → TimeTick нужен только для отрисовки.
    public sealed class SineGenerator : ISignalGenerator
    {
        // readonly: параметры не меняются после создания, генератор без состояния.
        private readonly float period;
        private readonly float phase;
        private readonly float amplitude;

        // Создаёт генератор синусоиды.
        // period: Период, с. Должен быть строго положительным.
        // phase: Фаза (сдвиг), с.
        // amplitude: Масштабирующий коэффициент (амплитуда).
        // Исключение ArgumentOutOfRangeException: period не положителен.
        public SineGenerator(float period, float phase, float amplitude)
        {
            // Нулевой или отрицательный период делает формулу бессмысленной.
            if (period <= 0)
                throw new ArgumentOutOfRangeException(nameof(period), "Период должен быть положительным.");

            this.period = period; // this: слева поле, справа параметр
            this.phase = phase;
            this.amplitude = amplitude;
        }

        // Генерирует синусоиду с заданными параметрами дискретизации.
        // sampling: Частота квантования и длительность сигнала.
        // Возвращает: Новый сигнал с частотой квантования из sampling.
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
