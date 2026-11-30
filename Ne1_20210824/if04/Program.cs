using System;

namespace if04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Geben Sie das Gewicht ein:");
            double gewicht = Convert.ToDouble(Console.ReadLine());

            //if (gewicht <= 10.0)
            //{
            //    Console.WriteLine("Die Versandkosten betragen 3,00 Euro");
            //}
            //else
            //{
            //    double kosten = ((gewicht - 10) * .25) + 3;
            //    Console.WriteLine($"Die Versandkosten betragen {kosten} Euro.");
            //}

            double kosten = 3.00;

            if (gewicht > 10)
            {
                kosten = kosten + (gewicht - 10) * .25;
            }

            Console.WriteLine($"Die Versandkosten betragen {kosten} Euro.");
        }
    }
}
