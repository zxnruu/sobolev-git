using System;
using System.Xml.Linq;
using sobolev.Interfaces;
using sobolev.Models;
using sobolev.Interfaces;
using sobolev.Models;

namespace sobolev.Devices
{
    public class Thermostat : Device, ISwitchable, ISensor
    {
        public bool IsOn { get; private set; }
        public double CurrentTemperature { get; private set; }
        public double TargetTemperature { get; private set; }
        public string SensorType => "Температура";

        public Thermostat(string id, string name, double initialTemp = 20.0)
            : base(id, name, "Термостат")
        {
            CurrentTemperature = initialTemp;
            TargetTemperature = 22.0;
            IsOn = true;
        }

        public void TurnOn()
        {
            if (IsOn)
                throw new InvalidOperationException("Термостат уже включен");

            IsOn = true;
            Console.WriteLine($"{Name} включен");
        }

        public void TurnOff()
        {
            if (!IsOn)
                throw new InvalidOperationException("Термостат уже выключен");

            IsOn = false;
            Console.WriteLine($"{Name} выключен");
        }

        public double GetReading()
        {
            if (!IsOn)
                throw new InvalidOperationException("Нельзя получить показания с выключенного термостата");

            var random = new Random();
            CurrentTemperature = TargetTemperature + (random.NextDouble() - 0.5) * 2;
            return CurrentTemperature;
        }

        public void SetTargetTemperature(double temperature)
        {
            if (temperature < 10 || temperature > 30)
                throw new ArgumentOutOfRangeException(nameof(temperature), "Температура должна быть между 10°C и 30°C");

            TargetTemperature = temperature;
            Console.WriteLine($"{Name} целевая температура установлена на {temperature}°C");
        }

        public override string GetDeviceInfo()
        {
            return $"Термостат: {Name} (ID: {Id}), Статус: {(IsOn ? "Вкл" : "Выкл")}, " +
                   $"Текущая: {CurrentTemperature:F1}°C, Целевая: {TargetTemperature}°C, " +
                   $"Установлен: {InstallationDate:yyyy-MM-dd}";
        }
    }
}