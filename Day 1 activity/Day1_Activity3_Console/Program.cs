namespace Day1_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a temperature in Celsius:");
            double celcius=double.Parse (Console.ReadLine());
            double fahrenheit =(celcius * 9 / 5) + 32;
            Console.WriteLine(celcius + "°C" + " is equal to " + fahrenheit + "°C");


        }
    }
}
