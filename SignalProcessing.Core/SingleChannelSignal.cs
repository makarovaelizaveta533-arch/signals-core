using System;

namespace SignalProcessing.Core
{
    // Сигнал одного канала: значения отсчётов и частота квантования
    public class SingleChannelSignal
    {
        // data: Значения отсчётов. Допускается пустой массив.
        // frequency: Частота квантования, Гц. Должна быть больше нуля.
        public SingleChannelSignal(float[] data, float frequency)
        {
            // Падаем сразу у места ошибки, а не позже, например в TimeTick.
            // null-массив недопустим: без него нельзя построить график.
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (frequency <= 0)
                throw new ArgumentOutOfRangeException(nameof(frequency),
                    "Частота квантования должна быть положительной.");

            Data = data;           // в свойство Data записываем массив, который передали
            Frequency = frequency; // в свойство Frequency записываем частоту, которую передали
        }

        public float[] Data { get; }

        public float Frequency { get; }

        public float[] TimeTick
        {
            get
            {
                // Каждый вызов создаёт новый массив: память не занимается постоянно,
                // выполняется каждый раз, когда кто-то читает signal.TimeTick
                float[] timeTick = new float[Data.Length];

                for (int i = 0; i < Data.Length; i++)
                    timeTick[i] = i / Frequency;

                return timeTick;
            }
        }
    }
}
