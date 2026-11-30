using System;

namespace while03
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bitte geben Sie eine Zahl ein:");
            int zahl = Convert.ToInt32(Console.ReadLine());

            int quersumme = 0;

            while (zahl > 0)
            {
                int ziffer = zahl % 10;
                quersumme = quersumme + ziffer;
                zahl = zahl / 10;
            }

            Console.WriteLine($"Die Quersumme ist {quersumme}");
        }
    }
}
