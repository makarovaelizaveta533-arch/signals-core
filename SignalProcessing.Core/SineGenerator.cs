using SignalProcessing.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public sealed class SineGenerator : ISignalGenerator
{
    private readonly float period;
    private readonly float phase;
    private readonly float amplitude;

    public SineGenerator(float period, float phase, float amplitude)
    {
        if (period <= 0)
            throw new ArgumentOutOfRangeException(nameof(period));

        this.period = period;
        this.phase = phase;
        this.amplitude = amplitude;
    }

    public SingleChannelSignal Generate(SamplingParameters sampling)
    {
        float[] data = new float[sampling.SampleCount];

        for (int i = 0; i < data.Length; i++)
        {
            float t = sampling.TimeAt(i);

            data[i] = amplitude *
                (float)Math.Sin(
                    2.0 * Math.PI / period * (t - phase));
        }

        return new SingleChannelSignal(
            sampling.SamplingRate,
            data);
    }
}


