using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    public sealed class SamplingParameters
    {
        public float SamplingRate { get; } // частота квантования, Гц
        public float Duration { get; } // длительность, с
        public int SampleCount { get; }
        public SamplingParameters(float samplingRate, float duration)
        {
            if (samplingRate <= 0 ||
                float.IsNaN(samplingRate) ||
                float.IsInfinity(samplingRate))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(samplingRate),
                    "Sampling rate must be positive.");
            }

            if (duration <= 0 ||
                float.IsNaN(duration) ||
                float.IsInfinity(duration))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(duration),
                    "Duration must be positive.");
            }

            SamplingRate = samplingRate;
            Duration = duration;

            // Число отсчётов за указанную длительность.
            // Дробная часть отбрасывается.
            SampleCount = (int)(SamplingRate * Duration);
        }

        public float TimeAt(int index)
        {
            if (index < 0 || index >= SampleCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            return index / SamplingRate;
        }
    }
}