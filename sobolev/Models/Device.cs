using System;

namespace sobolev.Models
{
    public abstract class Device
    {
        public string Id { get; protected set; }
        public string Name { get; protected set; }
        public string DeviceType { get; protected set; }
        public DateTime InstallationDate { get; protected set; }

        protected Device(string id, string name, string deviceType)
        {
            if (string.IsNullOrEmpty(id))
                throw new ArgumentException("ID устройства не может быть пустым");

            if (string.IsNullOrEmpty(name))
                throw new ArgumentException("Название устройства не может быть пустым");

            Id = id;
            Name = name;
            DeviceType = deviceType;
            InstallationDate = DateTime.Now;
        }

        public abstract string GetDeviceInfo();

        public virtual void TestDevice()
        {
            Console.WriteLine($"Тестирование устройства: {Name} ({DeviceType})");
        }
    }
}