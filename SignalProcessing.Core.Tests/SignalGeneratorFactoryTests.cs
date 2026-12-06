using System;
using Xunit;

namespace SignalProcessing.Core.Tests
{
    public class SignalGeneratorFactoryTests
    {
        // Заглушка: наследник GeneratorParameters без ветви в фабрике.
        private sealed class FakeParameters : GeneratorParameters { }

        [Fact]
        public void Create_SineParameters_ReturnsSineGenerator()
        {
            var parameters = new SineParameters { Period = 1, Phase = 0, Amplitude = 1 };

            ISignalGenerator generator = SignalGeneratorFactory.Create(parameters);

            // Точный тип, а не просто «реализует интерфейс».
            Assert.IsType<SineGenerator>(generator);
        }

        [Fact]
        public void Create_LineParameters_ReturnsLineGenerator()
        {
            ISignalGenerator generator =
                SignalGeneratorFactory.Create(new LineParameters { K = 2, B = 1 });

            Assert.IsType<LineGenerator>(generator);
        }

        [Fact]
        public void Create_NoiseParameters_ReturnsNoiseGenerator()
        {
            ISignalGenerator generator =
                SignalGeneratorFactory.Create(new NoiseParameters { Range = 1 });

            Assert.IsType<NoiseGenerator>(generator);
        }

        [Fact]
        public void Create_Null_ThrowsArgumentNullException()
        {
            // null обрабатывается отдельно от switch с шаблонами типов.
            Assert.Throws<ArgumentNullException>(
                () => SignalGeneratorFactory.Create(null));
        }

        [Fact]
        public void Create_UnsupportedParameters_ThrowsNotSupportedException()
        {
            // Неподдерживаемый тип: не null, но и не известный фабрике.
            Assert.Throws<NotSupportedException>(
                () => SignalGeneratorFactory.Create(new FakeParameters()));
        }
    }
}
