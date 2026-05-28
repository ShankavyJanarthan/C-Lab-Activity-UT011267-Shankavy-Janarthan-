namespace Day2_Activity5_Console_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double basePrice = 12.50;
            Console.WriteLine("Base ticket prize =" + basePrice);

            Console.Write("Enter your age -");
            int age=int.Parse(Console.ReadLine());

            Console.WriteLine("Are you a student (yes/no)");
            string choice=Console.ReadLine();

            double finalprice = basePrice;
            if (age <= 12 || age >= 65)
            {
                finalprice = basePrice * 0.50;
                Console.WriteLine("50% discount applied");
            }
            else if (choice == "yes")
            {
                finalprice = basePrice * 0.25;
                Console.WriteLine("25% discount applied");
            }
            else
            {
                Console.WriteLine("No discount");
            }

            Console.WriteLine("Final price =" + finalprice);

        }
    }
}
