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