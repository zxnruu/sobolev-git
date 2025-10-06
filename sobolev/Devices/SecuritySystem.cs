using System.Xml.Linq;
using sobolev.Interfaces;
using sobolev.Models;
using sobolev.Interfaces;
using sobolev.Models;

namespace sobolev.Devices
{
    public class SecuritySystem : Device, ISwitchable, INotifiable
    {
        public bool IsOn { get; private set; }
        public bool AlarmTriggered { get; private set; }

        public SecuritySystem(string id, string name)
            : base(id, name, "Система безопасности")
        {
            IsOn = false;
            AlarmTriggered = false;
        }

        public void TurnOn()
        {
            if (IsOn)
                throw new InvalidOperationException("Система безопасности уже включена");

            IsOn = true;
            AlarmTriggered = false;
            Console.WriteLine($"{Name} система безопасности активирована");
        }

        public void TurnOff()
        {
            if (!IsOn)
                throw new InvalidOperationException("Система безопасности уже выключена");

            IsOn = false;
            AlarmTriggered = false;
            Console.WriteLine($"{Name} система безопасности деактивирована");
        }

        public void TriggerAlarm()
        {
            if (!IsOn)
                throw new InvalidOperationException("Нельзя активировать тревогу при выключенной системе");

            AlarmTriggered = true;
            SendNotification("Сработала сигнализация! Немедленно проверьте дом!");
        }

        public void SendNotification(string message)
        {
            Console.WriteLine($"[СИГНАЛИЗАЦИЯ] {Name}: {message}");
        }

        public override string GetDeviceInfo()
        {
            return $"Система безопасности: {Name} (ID: {Id}), Статус: {(IsOn ? "Вкл" : "Выкл")}, " +
                   $"Тревога: {(AlarmTriggered ? "АКТИВНА" : "Неактивна")}, " +
                   $"Установлена: {InstallationDate:yyyy-MM-dd}";
        }
    }
}