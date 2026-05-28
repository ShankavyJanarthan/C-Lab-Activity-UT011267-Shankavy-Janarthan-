namespace Day3_Activity6_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number");
            int userNumber=int.Parse(Console.ReadLine());

            for (int i = 1; i <= 1000; i++)
            {
                if(i%userNumber==0)

                {
                    Console.WriteLine("First multiple of " + userNumber +" is "+ i);
                    break;
                }
            }
        }
    }
}
