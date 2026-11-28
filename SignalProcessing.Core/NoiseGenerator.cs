using SignalProcessing.Core;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public sealed class NoiseGenerator : ISignalGenerator
{
    private readonly float range;
    private readonly Random random;

    public NoiseGenerator(
        float range,
        Func<Random> randomFactory = null)
    {
        if (range < 0)
            throw new ArgumentOutOfRangeException(nameof(range));

        this.range = range;
        random = randomFactory == null
            ? new Random()
            : randomFactory();
    }

    public SingleChannelSignal Generate(SamplingParameters sampling)
    {
        float[] data = new float[sampling.SampleCount];

        for (int i = 0; i < data.Length; i++)
        {
            data[i] = (float)(
                (2.0 * random.NextDouble() - 1.0) * range);
        }

        return new SingleChannelSignal(
            sampling.SamplingRate,
            data);
    }
}
