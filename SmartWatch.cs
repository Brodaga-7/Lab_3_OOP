using System;
using System.Collections.Generic;

namespace Lab1_SmartWatch
{
    public class SmartWatch
    {
        // Статичний лічильник створених екземплярів
        private static int _createdObjectsCount = 0;
        public static int CreatedObjectsCount => _createdObjectsCount;

        // Приватні поля даних
        private string _modelName = "Unknown";
        private double _price;
        private int _batteryLevel;
        private DateTime _manufactureDate;
        private WatchOS _osType;

        // Властивості з валідацією вхідних даних
        public Guid Id { get; private set; }
        public bool IsWaterproof { get; set; } = false;

        public string ModelName
        {
            get { return _modelName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва не може бути порожньою.");
                _modelName = value;
            }
        }

        public double Price
        {
            get { return _price; }
            set
            {
                if (value < 0) throw new ArgumentException("Ціна не може бути від'ємною.");
                _price = value;
            }
        }

        public int BatteryLevel
        {
            get { return _batteryLevel; }
            set
            {
                if (value < 0 || value > 100) throw new ArgumentException("Заряд батареї має бути в межах 0-100%.");
                _batteryLevel = value;
            }
        }

        public DateTime ManufactureDate
        {
            get { return _manufactureDate; }
            set
            {
                if (value > DateTime.Now) throw new ArgumentException("Дата не може бути в майбутньому.");
                _manufactureDate = value;
            }
        }

        public WatchOS OsType { get; set; }

        // Обчислювана властивість (статус гарантії)
        public string WarrantyStatus
        {
            get
            {
                var ageInDays = (DateTime.Now - ManufactureDate).TotalDays;
                return ageInDays < 365 ? "Active" : "Expired";
            }
        }

        // Конструктори класу
        public SmartWatch()
        {
            Id = Guid.NewGuid();
            _modelName = "Unknown";
            _batteryLevel = 100;
            _manufactureDate = DateTime.Today;
            _osType = WatchOS.Unknown;
            _createdObjectsCount++;
        }

        public SmartWatch(string modelName, double price) 
            : this(modelName, price, 100, DateTime.Today, WatchOS.Unknown, false) { }

        public SmartWatch(string modelName, double price, int batteryLevel, DateTime date, WatchOS os, bool isWaterproof)
        {
            Id = Guid.NewGuid();
            ModelName = modelName;
            Price = price;
            BatteryLevel = batteryLevel;
            ManufactureDate = date;
            OsType = os;
            IsWaterproof = isWaterproof;
            _createdObjectsCount++;
        }

        // Статичний метод порівняння двох об'єктів
        public static string CompareBattery(SmartWatch w1, SmartWatch w2)
        {
            if (w1.BatteryLevel > w2.BatteryLevel) return $"{w1.ModelName} має більше заряду.";
            if (w1.BatteryLevel < w2.BatteryLevel) return $"{w2.ModelName} має більше заряду.";
            return "Рівень заряду однаковий.";
        }

        // Методи парсингу рядка в об'єкт (Parse та TryParse)
        public static SmartWatch Parse(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                throw new ArgumentException("Рядок не може бути порожнім.");

            string[] parts = s.Split(';');
            if (parts.Length != 6)
                throw new FormatException("Некоректний формат рядка. Має бути 6 значень через ';'.");

            try
            {
                return new SmartWatch(
                    parts[0].Trim(),
                    double.Parse(parts[1]),
                    int.Parse(parts[2]),
                    DateTime.Parse(parts[3]),
                    (WatchOS)Enum.Parse(typeof(WatchOS), parts[4]),
                    bool.Parse(parts[5])
                );
            }
            catch (Exception ex)
            {
                throw new FormatException($"Помилка при перетворенні: {ex.Message}");
            }
        }

        public static bool TryParse(string s, out SmartWatch obj)
        {
            try
            {
                obj = Parse(s);
                return true;
            }
            catch
            {
                obj = null;
                return false;
            }
        }

        // Рядкове представлення об'єкта
        public override string ToString()
        {
            return $"{ModelName};{Price};{BatteryLevel};{ManufactureDate:yyyy-MM-dd};{OsType};{IsWaterproof}";
        }

        // Методи, що реалізують поведінку об'єкта (Зарядка, Встановлення ПЗ, Дзвінок)
        public void Charge(int minutes)
        {
            int chargeAmount = minutes / 2;
            BatteryLevel = Math.Min(100, BatteryLevel + chargeAmount);
            Console.WriteLine($"[Результат] Новий рівень заряду: {BatteryLevel}%");
        }

        public void InstallApp(string appName)
        {
            if (BatteryLevel < 10) Console.WriteLine("[Помилка] Низький заряд.");
            else { BatteryLevel -= 5; Console.WriteLine($"[Успіх] '{appName}' встановлена."); }
        }

        public void InstallApp(string appName, double sizeMb) { InstallApp(appName); }
        public void InstallApp(List<string> appNames) { foreach (var a in appNames) InstallApp(a); }
        public void MakeCall(string phoneNumber) => Console.WriteLine($"[Дзвінок] {phoneNumber}...");
    }
}