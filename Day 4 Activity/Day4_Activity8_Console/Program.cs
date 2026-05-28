namespace Day4_Activity8_Console_
{
    class Program
    {
       static void Main(string[] args)
        {
            Class1.Greet();
            Class1.Greet("Mathu");
            Class1.Greet("Kavy", 3);
        }
    }
    public class Class1
    {
        public static void Greet()
        {
            Console.WriteLine("Hello, guest!");
        }
        public static void Greet(string name)
        {
            Console.WriteLine("Hello " + name);
        }
        public static void Greet(string name, int times)
        {
            for (int i = 1; i <= times; i++)
            {
                Console.WriteLine("Hello " + name + i);
            }
        }
    }
    }
