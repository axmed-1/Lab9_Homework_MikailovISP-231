using HtmlAgilityPack;
using MathLibrary;
using Newtonsoft.Json;
using System.Net.Http;

namespace Lab9_Solutions
{
    internal class Program
    {
        public delegate void Logger(string message);
        static void LogToConsole(string message)
        {
            Console.WriteLine($" {message}");
        }
        static void PrintLength(string? input)
        {
            if (input == null)
            {
                Console.WriteLine("Строка отсутствует (null).");
            }
            else
            {
                Console.WriteLine($"Длина строки '{input}': {input.Length} символов.");
            }
        }

        static async Task Main(string[] args)
        {
            try
            {
               
                Console.WriteLine("Задание 1");
                try
                {
                    MathTools math = new MathTools();
                    int sum = math.Add(120, 20);
                    int product = math.Multiply(120, 2);
                    Console.WriteLine($"Сложение: 120 + 20 = {sum}");
                    Console.WriteLine($"Умножение: 120 * 2 = {product}");
                }
                catch (Exception ex)
                {
                  
                }

           
                Console.WriteLine("\nЗадание 3:");
                try
                {
                    Logger logDelegate = LogToConsole;
                    logDelegate("Привет");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{ex.Message}");
                }

                
                Console.WriteLine("\nЗадание 5");
                try
                {
                    PrintLength("Hello, World!");
                    PrintLength(null);
                    string? testString = null;
                    PrintLength(testString);
                }
                catch (Exception ex)
                {
                   
                }

               
                Console.WriteLine("\nЗадание 4");
                try
                {
                    Thermometer thermometer = new Thermometer();
                    thermometer.TemperatureTooHigh += (warningMessage) =>
                    {
                       
                        Console.WriteLine(warningMessage);
                        
                    };

                    thermometer.Measure(70);
                    thermometer.Measure(110);
                }
                catch (Exception ex)
                {
                   
                }

                Console.WriteLine("\nЗадание 6");
                try
                {
                    SmartLight lamp = new SmartLight();
                    lamp.OnStateChanged += (message) => Console.WriteLine($"{message}");

                    lamp.Toggle();
                    lamp.Toggle();

                    string jsonState = lamp.ToJson();
                    Console.WriteLine($"Состояние лампы {jsonState}");

                    lamp.Toggle();
                    lamp.Brightness = 80;
                    jsonState = lamp.ToJson();
                    Console.WriteLine($"Новое состояние лампы  {jsonState}");

                    SmartLight? restoredLamp = SmartLight.FromJson(jsonState);
                    if (restoredLamp != null)
                    {
                        Console.WriteLine($"Лампа восстановлена  Включена - {restoredLamp.IsOn}, Яркость - {restoredLamp.Brightness}%");
                    }
                }
                catch (Exception ex)
                {
                    
                }

              
                Console.WriteLine("\nЗадание 2");
                try
                {
                    Console.Write("Введите URL сайта (или нажмите Enter для пропуска): ");
                    string? url = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(url))
                    {
                        HttpClient client = new HttpClient();
                        string html = await client.GetStringAsync(url);

                        HtmlDocument doc = new HtmlDocument();
                        doc.LoadHtml(html);

                        var titleNode = doc.DocumentNode.SelectSingleNode("//title");
                        if (titleNode != null)
                        {
                           
                        }
                        else
                        {
                            Console.WriteLine("Заголовок страницы не найден.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("URL не введен, задание пропущено.");
                    }
                }
                catch (Exception ex)
                {
                   
                }

               
            }
            catch (Exception ex)
            {
               
            }
            finally
            {
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }
    }

  
    public class Thermometer
    {
        public event Action<string>? TemperatureTooHigh;

        public void Measure(int currentTemperature)
        {
            Console.WriteLine($"Измерена температура: {currentTemperature}°C");

            if (currentTemperature > 100)
            {
                TemperatureTooHigh?.Invoke($"Внимание! Температура {currentTemperature}°C превышает допустимый порог!");
            }
        }
    }

   
    public class SmartLight
    {
        public bool IsOn { get; private set; }
        public int Brightness { get; set; } = 50;

        public event Action<string>? OnStateChanged;

        public void Toggle()
        {
            IsOn = !IsOn;
            OnStateChanged?.Invoke(IsOn ? "Свет включён" : "Свет выключен");
        }

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this);
        }

        public static SmartLight? FromJson(string json)
        {
            return JsonConvert.DeserializeObject<SmartLight>(json);
        }
    }
}