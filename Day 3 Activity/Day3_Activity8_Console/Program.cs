namespace Day3_Activity8_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many rows :");
            int rows=int.Parse(Console.ReadLine());

            for (int i = 1; i <= rows; i++)
            {
                for (int asterisks  = 1; asterisks <= i; asterisks++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

        }
    }
}
