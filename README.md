# signals-core

Библиотека обработки одноканальных сигналов и модульные тесты к ней.

## Состав репозитория

| Проект | Назначение |
|---|---|
| `SignalProcessing.Core` | Библиотека классов: сигнал, фильтры, операции над сигналами, циклический буфер, генераторы сигналов |
| `SignalProcessing.Core.Tests` | Модульные тесты на xUnit 2.x |

Требуемая версия .NET Framework: **4.8**.

## Анализ пересечений порога

`ThresholdAnalyzer` ищет моменты, когда сигнал переходит относительно заданного порога:

- **вверх** (`CrossingDirection.Up`) — было `< threshold`, стало `>= threshold`;
- **вниз** (`CrossingDirection.Down`) — было `>= threshold`, стало `< threshold`.

Значение, равное порогу, относится к верхней области, поэтому плато на уровне порога не создаёт повторных событий. Первый отсчёт сам по себе не анализируется.

На каждый найденный маркер анализатор вызывает событие `MarkerDetected` и передаёт `MarkerDetectedEventArgs`:

- `Marker.SampleIndex` — номер отсчёта;
- `Marker.Direction` — направление;
- `Time` — время отсчёта в секундах (`SampleIndex / Frequency`);
- `Value` — значение сигнала в этом отсчёте.

```csharp
var analyzer = new ThresholdAnalyzer();
analyzer.MarkerDetected += (sender, e) =>
    Console.WriteLine($"{e.Time:F3} с, {e.Value}, {e.Marker.Direction}");

analyzer.Analyze(signal, threshold: 0.5f);
```

Анализатор не хранит состояние между вызовами, не изменяет сигнал и не зависит от WPF/ScottPlot. Без подписчиков анализ выполняется, но не создаёт видимых действий.

## Связанные репозитории

WPF-приложение: https://github.com/makarovaelizaveta533-arch/signals-generator-app-

Оба репозитория клонируются в один родительский каталог, рядом друг с другом:

```
D:\<рабочий каталог>\
├── signals-core\
└── signals-generator-app-\
```

Решение `SignalGenerator.sln` из репозитория приложения ссылается на проект библиотеки по относительному пути `..\signals-core\SignalProcessing.Core\`, поэтому имена каталогов и их взаимное расположение изменять нельзя.

Библиотека собирается самостоятельно, без приложения: решение `SignalProcessing.Core.sln` открывается и собирается независимо.
