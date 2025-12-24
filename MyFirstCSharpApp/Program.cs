using System;

namespace MyFirstCSharpApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the Number");
            int Number = Convert.ToInt32(Console.ReadLine());
            
            if(Number %2 == 0)
            {
                Console.WriteLine(Number + " is the Even");
            }
            else
            {
                Console.WriteLine(Number + " is the Odd");
            }
        }
    }
}

