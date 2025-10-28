using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sensor_Overvågning
{
    //trin 1
    public class Sensor
    {
        public string Name { get; set; }
        public double Value { get; set; }
        private readonly Random rng = new Random();
        public Sensor(string name)
        {
            Name = name;
        }
        public void Measure()
        {
            Value = Math.Round(rng.NextDouble() * 50 - 10, 1); // -10..40        }
        }
    }
}
