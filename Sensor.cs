using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryAlert
{
    public class Sensor
    {
        private string _id;

        public string Id
        {
            get { return _id; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _id = "SIN-ID";
                }
                else
                {
                    _id = value;
                }
            }
        }

        public string Estado { get; set; }

        public Sensor(string id)
        {
            Id = id;
            Estado = "Ok";
        }

        public virtual string EvaluarLectura(double valor)
        {
            return $"Sensor {Id}: lectura registrada ({valor}). Estado: {Estado}.";
        }
    }
}