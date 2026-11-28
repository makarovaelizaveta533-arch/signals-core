using SignalProcessing.Core;
using System;
using System.Collections.Generic; 

public class OnlineFilter
{
    private readonly int windowSize;
    private readonly CircularBuffer<float> buffer;
    private double sum;

    public OnlineFilter(int windowSize)
    {
        if (windowSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(windowSize));

        this.windowSize = windowSize;
        buffer = new CircularBuffer<float>(windowSize);
    }

    public float[] Filter(float[] data)
    {
        if (data == null)
            throw new ArgumentNullException(nameof(data));

        float[] result = new float[data.Length];

        if (data.Length == 0)
            return result;

        if (buffer.Count == 0)
        {
            float firstValue = data[0];

            for (int j = 0; j < windowSize - 1; j++)
            {
                buffer.Add(firstValue);
            }

            sum = (double)(windowSize - 1) * firstValue;
        }

        for (int i = 0; i < data.Length; i++)
        {
            float value = data[i];

            if (buffer.IsFull)
            {
                sum -= buffer[0];
            }

            buffer.Add(value);
            sum += value;

            result[i] = (float)(sum / windowSize);
        }

        return result;
    }

    public void Reset()
    {
        buffer.Clear();
        sum = 0.0;
    }
}
