namespace Day4_Activity2_Console_
{
    internal class Program
    {
        static void GreetUser(string name)
        {
            Console.WriteLine("Hello," + name);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your name:");
            string user_name=Console.ReadLine();

            GreetUser(user_name);
        }
    }
}
