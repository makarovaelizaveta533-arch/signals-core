using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    public interface ISignalGenerator
    {
        SingleChannelSignal Generate(SamplingParameters sampling);

    }
}
