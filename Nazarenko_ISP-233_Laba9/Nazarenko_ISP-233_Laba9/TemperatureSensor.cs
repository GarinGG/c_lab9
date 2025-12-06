using static Nazarenko_ISP_233_Laba9.Person;
public delegate void TempetatureEventHandler(string message);
public delegate void MotionEventHandler(string message);
public class TemperatureSensor
{
    public event TempetatureEventHandler OnOverheat;
    public void CheckTemperature(int currentTemp)
    {
        if (currentTemp > 30) {
            OnOverheat?.Invoke($"!! Ткмпература критическая: {currentTemp}C");
    }
}
