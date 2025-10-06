using System.Xml.Linq;
using sobolev.Interfaces;
using sobolev.Models;
using sobolev.Interfaces;
using sobolev.Models;

namespace sobolev.Devices
{
    public class Lighting : Device, ISwitchable
    {
        public bool IsOn { get; private set; }
        public int Brightness { get; private set; }
        public string Color { get; private set; }

        public Lighting(string id, string name, string color = "Белый")
            : base(id, name, "Освещение")
        {
            Color = color;
            Brightness = 0;
            IsOn = false;
        }

        public void TurnOn()
        {
            if (IsOn)
                throw new InvalidOperationException("Свет уже включен");

            IsOn = true;
            Brightness = 100;
            Console.WriteLine($"{Name} включен с цветом {Color}");
        }

        public void TurnOff()
        {
            if (!IsOn)
                throw new InvalidOperationException("Свет уже выключен");

            IsOn = false;
            Brightness = 0;
            Console.WriteLine($"{Name} выключен");
        }

        public void SetBrightness(int brightness)
        {
            if (brightness < 0 || brightness > 100)
                throw new ArgumentOutOfRangeException(nameof(brightness), "Яркость должна быть от 0 до 100");

            if (!IsOn)
                throw new InvalidOperationException("Нельзя установить яркость при выключенном свете");

            Brightness = brightness;
            Console.WriteLine($"{Name} яркость установлена на {brightness}%");
        }

        public override string GetDeviceInfo()
        {
            return $"Устройство освещения: {Name} (ID: {Id}), Статус: {(IsOn ? "Вкл" : "Выкл")}, " +
                   $"Яркость: {Brightness}%, Цвет: {Color}, Установлено: {InstallationDate:yyyy-MM-dd}";
        }
    }
}