namespace Sensor_Overvågning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //trin 2
            Predicate<double> isCritical = v => v < 0 || v > 35;
            Func<double, double> convertToF = c => Math.Round(c * 9.0 / 5 + 32, 1);
            Action<string> log = msg => Console.WriteLine($"[LOG] {msg}");

            //trin3
            var tempSensor = new Sensor("Temperatur");

            for (int i = 0; i < 10; i++)
            {
                tempSensor.Measure();
                double c = tempSensor.Value;
                double f = convertToF(c);

                log($"{tempSensor.Name}: {c}°C / {f}°F");

                if (isCritical(c))
                    log("Advarsel: Temperaturen er uden for normalområdet!");

                Thread.Sleep(300);
            }

            Console.WriteLine("---------------------------------------------------------");

            //trin 4
            //changing the critical temperature range
            isCritical = v => v > 38;
            log = msg => Console.WriteLine($"ALARM: {msg}");
            for (int i = 0; i < 5; i++)
            {
                tempSensor.Measure();
                double c = tempSensor.Value;
                double f = convertToF(c);
                log($"{tempSensor.Name}: {c}°C / {f}°F");
                if (isCritical(c))
                    log("Advarsel: Ny temperaturen er for højet!");
                Thread.Sleep(300);
            }









            Console.ReadLine();
        }
    }
}
