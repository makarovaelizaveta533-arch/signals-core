using System;

namespace SignalProcessing.Core
{
    /// <summary>
    /// Простая фабрика генераторов: по типу переданных параметров создаёт соответствующий генератор.
    /// </summary>
    public static class SignalGeneratorFactory
    {
        /// <summary>
        /// фабрика — это выбор: какой класс генератора создать по типу параметров.
        /// </summary>
        /// <param name="parameters">Параметры конкретного типа сигнала.</param>
        /// <returns>Генератор, реализующий <see cref="ISignalGenerator"/>.</returns>
        /// <exception cref="ArgumentNullException">parameters равен null.</exception>
        /// <exception cref="NotSupportedException">Тип параметров не поддерживается фабрикой.</exception>
        public static ISignalGenerator Create(GeneratorParameters parameters)
        {
            // Проверка до switch: шаблон типа не совпадает с null,
            // и без неё null попал бы в default.
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters));

            // Единственное место в решении, где встречается new для генераторов.
            switch (parameters)
            {
                // Шаблон типа: проверяет тип И объявляет переменную нужного типа.
                case SineParameters sine:
                    return new SineGenerator(sine.Period, sine.Phase, sine.Amplitude);
                case LineParameters line:
                    return new LineGenerator(line.K, line.B);
                case NoiseParameters noise:
                    return new NoiseGenerator(noise.Range);
                default:
                    // Исключение, а не null: ошибка видна сразу и с именем типа.
                    throw new NotSupportedException(
                        $"Неподдерживаемый тип параметров: {parameters.GetType().Name}");
            }
        }
    }
}
