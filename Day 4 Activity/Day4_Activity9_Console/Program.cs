using System;

namespace Day4_Activity9_Console
{
    class program
    {

        static void Main(string[] args)
        {

            double num1 = 10;

            Console.WriteLine($"IS {num1} Positive? {validator.IsPositive(num1)}");

            int num3 = 15;
            int min = 10;
            int max = 30;
            Console.WriteLine($"IS {num3} in range 10-30? {validator.IsInRange(num3, min, max)}");

            string password = "abc123";
            Console.WriteLine($"IS {password} password length correct? {validator.IsPasswordValid(password)}");
        }
    }
    public static class validator
    {
        public static bool IsPositive(double number)
        {
            if (number > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsInRange(int number, int min, int max)
        {
            if (number >= min && number <= max)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static bool IsPasswordValid(string password)
        {
            if (password.Length >= 8)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}

