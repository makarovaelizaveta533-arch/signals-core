using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Простая фабрика генераторов: по типу переданных параметров создаёт соответствующий генератор.
    /// </summary>
    public static class SignalGeneratorFactory
    {
        /// <summary>
        /// Создаёт генератор для переданных параметров.
        /// </summary>
        /// <param name="parameters">Параметры конкретного типа сигнала.</param>
        /// <returns>Генератор, реализующий <see cref="ISignalGenerator"/>.</returns>
        /// <exception cref="ArgumentNullException">parameters равен null.</exception>
        /// <exception cref="NotSupportedException">Тип параметров не поддерживается фабрикой.</exception>
        public static ISignalGenerator Create(GeneratorParameters parameters)
        {
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters));

            switch (parameters)
            {
                case SineParameters sine:
                    return new SineGenerator(sine.Period, sine.Phase, sine.Amplitude);
                case LineParameters line:
                    return new LineGenerator(line.K, line.B);
                case NoiseParameters noise:
                    return new NoiseGenerator(noise.Range);
                default:
                    throw new NotSupportedException(
                        $"Неподдерживаемый тип параметров: {parameters.GetType().Name}");
            }
        }
    }
}
