using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace FactoryAlert
{
    public class SensorPresion : Sensor
    {
        public List<double> HistorialLecturas { get; set; }

        public SensorPresion(string id)
            : base(id)
        {
            HistorialLecturas = new List<double>();
        }

        public override string EvaluarLectura(double valor)
        {
            HistorialLecturas.Add(valor);

            string mensaje = $"Sensor {Id}: presión registrada ({valor} bar). Estado: {Estado}.";

            int cantidad = HistorialLecturas.Count;

            if (cantidad >= 3)
            {
                double ultima = HistorialLecturas[cantidad - 1];
                double penultima = HistorialLecturas[cantidad - 2];
                double antepenultima = HistorialLecturas[cantidad - 3];

                if (antepenultima < penultima && penultima < ultima)
                {
                    Estado = "Alerta";

                    mensaje = $"Sensor {Id}: Tendencia inestable. Estado: {Estado}.";
                }
            }

            return mensaje;
        }
    }
}