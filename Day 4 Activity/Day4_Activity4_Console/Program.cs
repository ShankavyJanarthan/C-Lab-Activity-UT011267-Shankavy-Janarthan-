using System;

namespace Day4_Activity4_Console
{
    internal class Program
    {
        
        public static string ReverseString(string text)
        {
            string reversed = "";
            for (int i = text.Length - 1; i >= 0; i--)
            {
                reversed += text[i];
            }
            return reversed;
        }

      
      
    
        static void Main(string[] args)
        {
            Console.Write("Enter a word: ");
            string word = Console.ReadLine();
            string rev = ReverseString(word);
            Console.WriteLine("Reversed: " + rev);



        }
    }
}