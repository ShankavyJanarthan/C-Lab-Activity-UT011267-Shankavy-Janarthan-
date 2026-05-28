using System.Runtime.Intrinsics.X86;

namespace Day2_Activity3_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your weight (Kg) :");
            double weight=double.Parse(Console.ReadLine());
            Console.WriteLine("Enter your height (m) :");
            double height=double.Parse(Console.ReadLine());
            double Bmi = weight / (height * height);
            Console.WriteLine("BMI :"+Bmi);

            if (weight>0 && height>0)
           
            if (Bmi < 18.5  )
            {
                Console.WriteLine("Underweight");
            }
            else if(Bmi>=18.5 && Bmi<=24.0)
            {
                Console.WriteLine("Normal weight");
            }
            else if(Bmi>=25 && Bmi<=29.9)
            {
                Console.WriteLine("Overweight");
            }
            else
            {
                Console.WriteLine("Obesity");
            }
            else
            {
                Console.WriteLine("Invalid input");
            }
        }
    }
}
