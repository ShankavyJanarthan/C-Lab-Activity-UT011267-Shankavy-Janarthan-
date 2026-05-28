using System.Diagnostics.CodeAnalysis;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Day3_Activity4_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter the number");
            int number = int.Parse(Console.ReadLine());

            int sum =0;
            int i = 1;


            if (number > 0)
            {
                while (i <= number)
                {
                    sum = sum + i;
                    i = i + 1;

                }
                Console.WriteLine(sum);
            }
            else
            {
                {
                    Console.WriteLine("Error");
                }


            }



        }
    }
}
