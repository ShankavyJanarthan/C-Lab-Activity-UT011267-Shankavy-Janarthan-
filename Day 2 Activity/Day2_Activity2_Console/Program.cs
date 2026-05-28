using System.Transactions;

namespace Day2_Activity2_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your marks:");
            int marks=int.Parse(Console.ReadLine());
            if (marks > 0 && marks < 100)
            {
                if (marks >= 90)
                {
                    Console.WriteLine("Grade: A");
                }
                else if (marks >= 80)
                {
                    Console.WriteLine("Grade: B");
                }
                else if (marks >= 70)
                {
                    Console.WriteLine("Grade: C");
                }
                else if (marks >= 60)
                {
                    Console.WriteLine("Grade: D");
                }
                else
                {
                    Console.WriteLine("Grade: F");
                }
            }
            else
            {
                Console.WriteLine("Invalid marks");
            }
        }
    }
}
