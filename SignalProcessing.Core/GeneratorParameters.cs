namespace SignalProcessing.Core
{
    // Базовый класс параметров генератора. Служит единым типом для передачи
    // параметров конкретного сигнала в фабрику SignalGeneratorFactory.
    // abstract: нельзя создать new GeneratorParameters() — смысл имеют только конкретные наборы.
    // Пустое тело: класс нужен как общий тип аргумента фабрики, а не как носитель полей
    public abstract class GeneratorParameters
    {
    }
}
