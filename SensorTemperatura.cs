using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryAlert
{
    public class SensorTemperatura : Sensor
    {
        public double LimiteCritico { get; set; }

        public SensorTemperatura(string id, double limiteCritico)
            : base(id)
        {
            LimiteCritico = limiteCritico;
        }

        public override string EvaluarLectura(double valor)
        {
            if (valor > LimiteCritico)
            {
                Estado = "Peligro";

                return $"SENSOR {Id}: TEMPERATURA CRÍTICA ({valor} °C). ESTADO: {Estado}."
                    .ToUpper();
            }

            Estado = "Ok";

            return $"Sensor {Id}: temperatura normal ({valor} °C). Estado: {Estado}.";
        }
    }
}