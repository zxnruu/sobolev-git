using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartHomeSystem
{
    // Интерфейсы (Interfaces)
    public interface ISwitchable
    {
        void TurnOn();
        void TurnOff();
        bool IsOn { get; }
    }

    public interface ISensor
    {
        double GetReading();
        string SensorType { get; }
    }

    public interface INotifiable
    {
        void SendNotification(string message);
    }

    // Абстрактный класс Устройство (Device)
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

    // Конкретные классы устройств (Concrete device classes)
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

            // Имитация показаний температуры с некоторой вариацией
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
            // Имитация обнаружения движения (30% шанс)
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
            GetReading(); // Обновление статуса движения
            if (MotionDetected)
            {
                SendNotification("Обнаружено движение во время тестирования!");
            }
        }
    }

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

    // Система управления умным домом (Smart Home Management System)
    public class SmartHomeManager
    {
        private List<Device> _devices;
        private Dictionary<string, List<string>> _deviceLogs;

        public SmartHomeManager()
        {
            _devices = new List<Device>();
            _deviceLogs = new Dictionary<string, List<string>>();
        }

        public void AddDevice(Device device)
        {
            if (device == null)
                throw new ArgumentNullException(nameof(device), "Устройство не может быть null");

            if (_devices.Any(d => d.Id == device.Id))
                throw new InvalidOperationException($"Устройство с ID {device.Id} уже существует");

            _devices.Add(device);
            _deviceLogs[device.Id] = new List<string>();
            LogAction(device.Id, $"Устройство добавлено: {device.Name}");

            Console.WriteLine($"Устройство '{device.Name}' успешно добавлено");
        }

        public void RemoveDevice(string deviceId)
        {
            var device = _devices.FirstOrDefault(d => d.Id == deviceId);
            if (device == null)
                throw new KeyNotFoundException($"Устройство с ID {deviceId} не найдено");

            _devices.Remove(device);
            _deviceLogs.Remove(deviceId);
            Console.WriteLine($"Устройство '{device.Name}' удалено");
        }

        public Device GetDevice(string deviceId)
        {
            var device = _devices.FirstOrDefault(d => d.Id == deviceId);
            if (device == null)
                throw new KeyNotFoundException($"Устройство с ID {deviceId} не найдено");

            return device;
        }

        public void DisplayAllDevices()
        {
            if (!_devices.Any())
            {
                Console.WriteLine("Нет устройств в системе");
                return;
            }

            Console.WriteLine("\nВСЕ УСТРОЙСТВА УМНОГО ДОМА");
            foreach (var device in _devices.OrderBy(d => d.DeviceType))
            {
                Console.WriteLine(device.GetDeviceInfo());
            }
            Console.WriteLine("\n");
        }

        public void DisplayDevicesByType(string deviceType)
        {
            var filteredDevices = _devices.Where(d => d.DeviceType.Equals(deviceType, StringComparison.OrdinalIgnoreCase));

            if (!filteredDevices.Any())
            {
                Console.WriteLine($"Нет устройств типа '{deviceType}'");
                return;
            }

            Console.WriteLine($"\nУСТРОЙСТВА ТИПА: {deviceType.ToUpper()} ===");
            foreach (var device in filteredDevices)
            {
                Console.WriteLine(device.GetDeviceInfo());
            }
            Console.WriteLine("\n");
        }

        public void TestAllDevices()
        {
            Console.WriteLine("\nТЕСТИРОВАНИЕ ВСЕХ УСТРОЙСТВ");
            foreach (var device in _devices)
            {
                try
                {
                    device.TestDevice();
                    LogAction(device.Id, "Тестирование пройдено успешно");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при тестировании {device.Name}: {ex.Message}");
                    LogAction(device.Id, $"Ошибка тестирования: {ex.Message}");
                }
            }
        }

        public void GetSensorReadings()
        {
            Console.WriteLine("\nПОКАЗАНИЯ ДАТЧИКОВ");
            foreach (var device in _devices.OfType<ISensor>())
            {
                try
                {
                    var reading = device.GetReading();
                    Console.WriteLine($"Датчик {((Device)device).Name}: {reading:F2} ({((ISensor)device).SensorType})");
                    LogAction(((Device)device).Id, $"Получено показание: {reading:F2}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка получения показаний с {((Device)device).Name}: {ex.Message}");
                }
            }
        }

        private void LogAction(string deviceId, string action)
        {
            if (_deviceLogs.ContainsKey(deviceId))
            {
                _deviceLogs[deviceId].Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: {action}");
            }
        }

        public void ShowDeviceLogs(string deviceId)
        {
            if (_deviceLogs.ContainsKey(deviceId))
            {
                Console.WriteLine($"\n=== ЖУРНАЛ УСТРОЙСТВА {deviceId} ===");
                foreach (var logEntry in _deviceLogs[deviceId])
                {
                    Console.WriteLine(logEntry);
                }
            }
            else
            {
                Console.WriteLine("Журнал для указанного устройства не найден");
            }
        }
    }

    // Главный класс программы (Main Program Class)
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var smartHome = new SmartHomeManager();
            bool running = true;

            // Инициализация демо-устройств
            InitializeDemoDevices(smartHome);

            Console.WriteLine("СИСТЕМА УПРАВЛЕНИЯ УМНЫМ ДОМОМ\n");

            while (running)
            {
                try
                {
                    DisplayMenu();
                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            smartHome.DisplayAllDevices();
                            break;
                        case "2":
                            AddNewDevice(smartHome);
                            break;
                        case "3":
                            RemoveDevice(smartHome);
                            break;
                        case "4":
                            ControlDevice(smartHome);
                            break;
                        case "5":
                            smartHome.TestAllDevices();
                            break;
                        case "6":
                            smartHome.GetSensorReadings();
                            break;
                        case "7":
                            ShowDeviceLogs(smartHome);
                            break;
                        case "8":
                            DisplayDevicesByType(smartHome);
                            break;
                        case "0":
                            running = false;
                            Console.WriteLine("Выход из системы...");
                            break;
                        default:
                            Console.WriteLine("Неверный выбор. Попробуйте снова.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

                Console.WriteLine();
            }
        }

        static void InitializeDemoDevices(SmartHomeManager smartHome)
        {
            try
            {
                smartHome.AddDevice(new Lighting("L1", "Гостиная свет", "Теплый белый"));
                smartHome.AddDevice(new Lighting("L2", "Кухня свет", "Холодный белый"));
                smartHome.AddDevice(new Thermostat("T1", "Главный термостат", 21.5));
                smartHome.AddDevice(new MotionSensor("M1", "Прихожая датчик"));
                smartHome.AddDevice(new MotionSensor("M2", "Кухня датчик"));
                smartHome.AddDevice(new SecuritySystem("S1", "Охранная система"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка инициализации демо-устройств: {ex.Message}");
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("1. Показать все устройства");
            Console.WriteLine("2. Добавить новое устройство");
            Console.WriteLine("3. Удалить устройство");
            Console.WriteLine("4. Управление устройством");
            Console.WriteLine("5. Протестировать все устройства");
            Console.WriteLine("6. Получить показания датчиков");
            Console.WriteLine("7. Показать журнал устройства");
            Console.WriteLine("8. Показать устройства по типу");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите опцию: ");
        }

        static void AddNewDevice(SmartHomeManager smartHome)
        {
            Console.WriteLine("\nТипы устройств: 1-Освещение, 2-Термостат, 3-Датчик движения, 4-Система безопасности");
            Console.Write("Выберите тип устройства: ");
            var typeChoice = Console.ReadLine();

            Console.Write("Введите ID устройства: ");
            var id = Console.ReadLine();

            Console.Write("Введите название устройства: ");
            var name = Console.ReadLine();

            try
            {
                switch (typeChoice)
                {
                    case "1":
                        Console.Write("Введите цвет света: ");
                        var color = Console.ReadLine();
                        smartHome.AddDevice(new Lighting(id, name, color ?? "Белый"));
                        break;
                    case "2":
                        smartHome.AddDevice(new Thermostat(id, name));
                        break;
                    case "3":
                        smartHome.AddDevice(new MotionSensor(id, name));
                        break;
                    case "4":
                        smartHome.AddDevice(new SecuritySystem(id, name));
                        break;
                    default:
                        Console.WriteLine("Неверный тип устройства");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка добавления устройства: {ex.Message}");
            }
        }

        static void RemoveDevice(SmartHomeManager smartHome)
        {
            Console.Write("Введите ID устройства для удаления: ");
            var deviceId = Console.ReadLine();

            try
            {
                smartHome.RemoveDevice(deviceId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления устройства: {ex.Message}");
            }
        }

        static void ControlDevice(SmartHomeManager smartHome)
        {
            Console.Write("Введите ID устройства для управления: ");
            var deviceId = Console.ReadLine();

            try
            {
                var device = smartHome.GetDevice(deviceId);
                Console.WriteLine($"Управление устройством: {device.Name}");

                if (device is ISwitchable switchable)
                {
                    Console.WriteLine("1. Включить");
                    Console.WriteLine("2. Выключить");
                    Console.Write("Выберите действие: ");
                    var action = Console.ReadLine();

                    if (action == "1") switchable.TurnOn();
                    else if (action == "2") switchable.TurnOff();
                }

                if (device is Lighting lighting)
                {
                    Console.Write("Установить яркость (0-100): ");
                    if (int.TryParse(Console.ReadLine(), out int brightness))
                    {
                        lighting.SetBrightness(brightness);
                    }
                }
                else if (device is Thermostat thermostat)
                {
                    Console.Write("Установить целевую температуру: ");
                    if (double.TryParse(Console.ReadLine(), out double temp))
                    {
                        thermostat.SetTargetTemperature(temp);
                    }
                }
                else if (device is SecuritySystem security)
                {
                    Console.WriteLine("Активировать тревогу? (y/n): ");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        security.TriggerAlarm();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка управления устройством: {ex.Message}");
            }
        }

        static void ShowDeviceLogs(SmartHomeManager smartHome)
        {
            Console.Write("Введите ID устройства для просмотра журнала: ");
            var deviceId = Console.ReadLine();
            smartHome.ShowDeviceLogs(deviceId);
        }

        static void DisplayDevicesByType(SmartHomeManager smartHome)
        {
            Console.Write("Введите тип устройства (Освещение/Термостат/Датчик движения/Система безопасности): ");
            var deviceType = Console.ReadLine();
            smartHome.DisplayDevicesByType(deviceType);
        }
    }
}