using System;

namespace for04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Geben Sie eine Zahl ein:");
            int n = Convert.ToInt32(Console.ReadLine());

            int summe = 0;

            for (int i = 1; i <= n; i++)
            {
                summe = summe + i;
            }

            Console.WriteLine($"Die Summe von 1 bis {n} ist {summe}");
        }
    }
}
