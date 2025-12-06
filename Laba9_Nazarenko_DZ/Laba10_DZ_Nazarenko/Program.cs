

////zad 3
//using System;

//public delegate void Logger(string message);
//class Program
//{
//    static void LogToConsole(string message)
//    {
//        Console.WriteLine($"[LOG] {message}");
//    }

//    static void Main()
//    {
//        Logger logger = LogToConsole;
//        logger("Привет, это моё первое сообщение через делегат!");
//    }
//}


//zad4
//class Thermometer
//{
//    public event Action<string> TemperatureTooHigh;

//    public void Measure(int value)
//    {
//        if (value > 100)
//        {
//            TemperatureTooHigh?.Invoke($"Температура {value}°C слишком высока!");
//        }
//        else
//        {
//            Console.WriteLine($"Температура нормальная: {value}°C");
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Thermometer thermometer = new Thermometer();
//        thermometer.TemperatureTooHigh += (message) => Console.WriteLine($"[ВНИМАНИЕ] {message}");

//        thermometer.Measure(95);
//        thermometer.Measure(105);
//    }
//}


//zad5
//class Program
//{
//    static void PrintLength(string? input)
//    {
//        if (input == null)
//        {
//            Console.WriteLine("Строка отсутствует (null)");
//        }
//        else
//        {
//            Console.WriteLine($"Длина строки: {input.Length}");
//        }
//    }

//    static void Main()
//    {
//        PrintLength("Привет");
//        PrintLength(null);
//    }
//}


//zad6
using Newtonsoft.Json;

class SmartLight
{
    private bool _isOn;
    private int _brightness = 100;

    public bool IsOn
    {
        get => _isOn;
        set
        {
            if (_isOn != value)
            {
                _isOn = value;
                OnStateChanged?.Invoke(this);
            }
        }
    }

    public int Brightness
    {
        get => _brightness;
        set => _brightness = Math.Clamp(value, 0, 100);
    }

    public event Action<SmartLight>? OnStateChanged;

    public void Toggle()
    {
        IsOn = !IsOn;
    }

    public string ToJson()
    {
        return JsonConvert.SerializeObject(this);
    }

    public static SmartLight FromJson(string json)
    {
        return JsonConvert.DeserializeObject<SmartLight>(json) ?? new SmartLight();
    }
}

class Program
{
    static void Main()
    {
        SmartLight light = new SmartLight();

        light.OnStateChanged += (l) =>
        {
            Console.WriteLine($"Свет {(l.IsOn ? "включён" : "выключен")}, яркость: {l.Brightness}%");
        };

        light.Toggle();
        light.Brightness = 80;
        light.Toggle();

        // Сериализация
        string json = light.ToJson();
        Console.WriteLine($"JSON: {json}");

        // Десериализация
        SmartLight light2 = SmartLight.FromJson(json);
        Console.WriteLine($"Свет после загрузки: {light2.IsOn}, яркость: {light2.Brightness}");
    }
}