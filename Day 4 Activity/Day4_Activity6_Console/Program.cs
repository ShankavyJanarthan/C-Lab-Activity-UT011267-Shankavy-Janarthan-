using System;

public static class TempConverter
{
    
    public static double CelsiusToFahrenheit(double celsius)
    {
        return (celsius * 9 / 5) + 32;
    }

   
    public static double FahrenheitToCelsius(double fahrenheit)
    {
        return (fahrenheit - 32) * 5 / 9;
    }
}

class Program
{
    static void Main(string[] args)
    {
        double fahrenheit = TempConverter.CelsiusToFahrenheit(25);
        double celsius = TempConverter.FahrenheitToCelsius(77);

        Console.WriteLine("25°C in Fahrenheit = " + fahrenheit);
        Console.WriteLine("77°F in Celsius = " + celsius);
    }
}