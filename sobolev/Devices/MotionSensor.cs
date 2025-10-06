using System.Xml.Linq;
using  sobolev.Interfaces;
using sobolev.Models;
using sobolev.Interfaces;
using sobolev.Models;

namespace sobolev.Devices
{
    public class MotionSensor : Device, ISensor, INotifiable
    {
        public bool MotionDetected { get; private set; }
        public string SensorType => "Движение";
        private Random _random;

        public MotionSensor(string id, string name)
            : base(id, name, "Датчик движения")
        {
            _random = new Random();
            MotionDetected = false;
        }

        public double GetReading()
        {
            MotionDetected = _random.NextDouble() < 0.3;
            return MotionDetected ? 1 : 0;
        }

        public void SendNotification(string message)
        {
            if (MotionDetected)
            {
                Console.WriteLine($"[ОПОВЕЩЕНИЕ] Датчик движения {Name}: {message}");
            }
        }

        public override string GetDeviceInfo()
        {
            return $"Датчик движения: {Name} (ID: {Id}), Обнаружено движение: {MotionDetected}, " +
                   $"Установлен: {InstallationDate:yyyy-MM-dd}";
        }

        public override void TestDevice()
        {
            base.TestDevice();
            GetReading();
            if (MotionDetected)
            {
                SendNotification("Обнаружено движение во время тестирования!");
            }
        }
    }
}