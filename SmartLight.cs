using Newtonsoft.Json;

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