using System.Reflection.Metadata;

namespace Day1_Activity2_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("First Name");
            string first_name=Console.ReadLine();
            Console.WriteLine("Last Name");
            string last_name=Console.ReadLine();
            Console.WriteLine("Favorite Color");
            string color=Console.ReadLine();
            Console.Write("User Bio: " + first_name +" "+ last_name + "'s" + " favourite color is " + color);
        }
    }
}
