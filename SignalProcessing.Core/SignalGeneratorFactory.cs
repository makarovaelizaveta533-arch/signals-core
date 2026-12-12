using System;

namespace SignalProcessing.Core
{
    // Простая фабрика генераторов: по типу переданных параметров создаёт соответствующий генератор.
    public static class SignalGeneratorFactory
    {
        // Фабрика — это выбор: какой класс генератора создать по типу параметров.
        // parameters: Параметры конкретного типа сигнала.
        // Возвращает: Генератор, реализующий ISignalGenerator.
        // Исключение ArgumentNullException: parameters равен null.
        // Исключение NotSupportedException: тип параметров не поддерживается фабрикой.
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
