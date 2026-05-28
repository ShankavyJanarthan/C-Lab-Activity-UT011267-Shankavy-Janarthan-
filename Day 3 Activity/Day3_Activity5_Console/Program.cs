using System.Xml.Serialization;

namespace Day3_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
   
        {
            string choice;
            do
            {
                Console.WriteLine("Menu");
                Console.WriteLine("1.Say Hello");
                Console.WriteLine("2.Say Goodbye");
                Console.WriteLine("3.Exit");

                Console.Write("Enter your choice:");
                choice = Console.ReadLine();


                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Hello have a nice day");
                        break;

                    case "2":
                        Console.WriteLine("Good byee!! see you later");
                        break;
                    case "3":
                        Console.WriteLine("Exiting programme");
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            } while (  choice != "3");
                
        }
    }
}
