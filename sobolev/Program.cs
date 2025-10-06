using System;
using System.Collections.Generic;
using System.Linq;
using sobolev.Devices;
using sobolev.Models;
using sobolev.Devices;
using sobolev.Models;

namespace sobolev
{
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

            Console.WriteLine($"\nУСТРОЙСТВА ТИПА: {deviceType.ToUpper()}");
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
            foreach (var device in _devices.OfType<sobolev.Interfaces.ISensor>())
            {
                try
                {
                    var reading = device.GetReading();
                    Console.WriteLine($"Датчик {((Device)device).Name}: {reading:F2} ({((sobolev.Interfaces.ISensor)device).SensorType})");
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
                Console.WriteLine($"\nЖУРНАЛ УСТРОЙСТВА {deviceId}");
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

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var smartHome = new SmartHomeManager();
            bool running = true;

            InitializeDemoDevices(smartHome);

            Console.WriteLine("СИСТЕМА УПРАВЛЕНИЯ УМНЫМ ДОМОМ \n");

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

                if (device is sobolev.Interfaces.ISwitchable switchable)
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