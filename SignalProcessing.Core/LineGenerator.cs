using SignalProcessing.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public sealed class LineGenerator : ISignalGenerator
{
    private readonly float k;
    private readonly float b;

    public LineGenerator(float k, float b)
    {
        this.k = k;
        this.b = b;
    }

    public SingleChannelSignal Generate(SamplingParameters sampling)
    {
        float[] data = new float[sampling.SampleCount];

        for (int i = 0; i < data.Length; i++)
        {
            float t = sampling.TimeAt(i);
            data[i] = k * t + b;
        }

        return new SingleChannelSignal(
            data,
            sampling.SamplingRate);
    }
}

