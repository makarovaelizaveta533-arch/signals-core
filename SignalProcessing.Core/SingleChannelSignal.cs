using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core 
{
    //(частота + значения)
    public class SingleChannelSignal
    {
        // Конструктор. Вызывается при: new SingleChannelSignal(частота, массив)
        public SingleChannelSignal(float freq, float[] value)
        {
            Freq = freq;   // сколько отсчетов в сек
            Value = value; // сами отсчеты
        }

        //get = можно читать. запись только через конструктор
        public float Freq { get; }

        public float[] Value { get; }

        // TimeTick = массив времён для графика (ось X)
        // Если Value содержит 5 отсчётов, а Freq = 100, то TimeTick = {0; 0.01; 0.02; 0.03; 0.04} в секундах.
        public float[] TimeTick
        {
            get // при каждом обращении к TimeTick выполняется этот код
            {
                // Новый массив той же длины, что и Value
                float[] timeTick = new float[Value.Length];

                // Цикл по всем точкам
                for (int i = 0; i < Value.Length; i++)
                {
                    // Время точки = её номер / частота
                    timeTick[i] = i / Freq;
                }
                return timeTick;
            }
        }
    }
}
