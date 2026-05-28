namespace Day1_Activity4_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number1:");
            int num1=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the number2:");
            int num2 = int.Parse(Console.ReadLine());
            int sum = num1 + num2;
            Console.WriteLine("Sum:"+sum);
            int difference = num1 - num2;
            Console.WriteLine("Difference:"+difference);
            int production = num1 * num2;
            Console.WriteLine("Production:"+production);
            int quotient = num1 / num2;
            Console.WriteLine("Quotient:"+quotient);

        }
    }
}
