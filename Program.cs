using System;
using System.Collections.Generic;

namespace FactoryAlert
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Sensor> sensores = new List<Sensor>();

            sensores.Add(new SensorTemperatura("TEMP-001", 80));
            sensores.Add(new SensorPresion("PRES-001"));

            Console.WriteLine("Sistema FactoryAlert");
            Console.WriteLine("");

            foreach (Sensor sensor in sensores)
            {
                if (sensor is SensorTemperatura)
                {
                    Console.WriteLine(sensor.EvaluarLectura(95));
                }
                else
                {
                    Console.WriteLine(sensor.EvaluarLectura(10));
                    Console.WriteLine(sensor.EvaluarLectura(15));
                    Console.WriteLine(sensor.EvaluarLectura(20));
                }
            }
            Console.WriteLine("");
            Console.WriteLine("Fin del monitoreo");

            Console.ReadKey();
        }
    }
}