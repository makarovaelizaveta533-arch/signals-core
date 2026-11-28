using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    public abstract class GeneratorParameters
    {
    }

    public sealed class SineParameters : GeneratorParameters
    {
        public float Period { get; set; }
        public float Phase { get; set; }
        public float Amplitude { get; set; }
    }

    public sealed class LineParameters : GeneratorParameters
    {
        public float K { get; set; }
        public float B { get; set; }
    }

    public sealed class NoiseParameters : GeneratorParameters
    {
        public float Range { get; set; }
    }
}
