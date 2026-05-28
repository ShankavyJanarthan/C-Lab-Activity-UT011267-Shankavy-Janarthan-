namespace Day3_Activity2_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Multiplication Table Generator");

            Console.WriteLine("Enter a number");
            int num = int.Parse(Console.ReadLine());

            PrintMultiplicationTable(num);
        }

      
        public static void PrintMultiplicationTable(int num)
        {
            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine($"{i} X {num} = {num * i}");
            }
        }
    }
}