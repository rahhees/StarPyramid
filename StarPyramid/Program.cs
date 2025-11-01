using System;

namespace DiamondPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of rows: ");
            int n = int.Parse(Console.ReadLine());

    
            for (int i = 1; i <= n; i++)
            {
                for (int j = i; j < n; j++)
                    Console.Write(" ");

                for (int k = 1; k <= (2 * i - 1); k++)
                    Console.Write("*"); 

                Console.WriteLine();
            }

         
            for (int i = n - 1; i >= 1; i--)
            {
                for (int j = n; j > i; j--)
                    Console.Write(" "); 

                for (int k = 1; k <= (2 * i - 1); k++)
                    Console.Write("*"); 

                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
