using System.Formats.Asn1;

namespace Day1_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the rectangle width:");
            double width = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter the rectangle height:");
            double height = double.Parse(Console.ReadLine());
            double area = width * height;
            Console.WriteLine("Rectangle area:"+area);
            Console.WriteLine("Enter the radius:");
            double radius = double.Parse(Console.ReadLine());
            double circleArea = Math.PI*radius*radius;
            Console.WriteLine("Circle area:" + circleArea);
        }
    }
}
