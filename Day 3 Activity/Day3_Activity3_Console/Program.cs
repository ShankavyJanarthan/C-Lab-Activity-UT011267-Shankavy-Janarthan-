namespace Day3_Activity3_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string password = "Csharp";
            string guess = "";

            while (password != guess)
            {
                Console.WriteLine("Enter your password:");
                guess= Console.ReadLine();

                if(password != guess)
                {
                    Console.WriteLine("Try again");
                }
            }
            Console.WriteLine("Access is granded");

        }
    }
}
