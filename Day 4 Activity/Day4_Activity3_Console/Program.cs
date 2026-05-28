namespace Day4_Activity3_Console
{
    internal class Program
    {
     
        static int Add(int a, int b)
        {
            return a + b; 
        }

        static int Sub(int a, int b)
        {
            return a - b; 
        }

        static int Multiply(int a, int b)
        {
            return a * b; 
        }

        static double Divide(double a, double b)
        {
            return a / b; 
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number 1");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the number 2");
            int b = int.Parse(Console.ReadLine());

        
            Console.WriteLine("SUM = " + Add(a, b));
            Console.WriteLine("SUB = " + Sub(a, b));
            Console.WriteLine("MULTIPLY = " + Multiply(a, b));
            Console.WriteLine("DIV = " + Divide(a, b));
        }
    }
}
