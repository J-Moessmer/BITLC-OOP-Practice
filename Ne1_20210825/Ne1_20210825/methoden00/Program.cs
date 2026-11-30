using System;

namespace methoden00
{
    class Program
    {
        static void Main(string[] args)
        {
            SaySomething("Hello", "World!", 5);
            SaySomething("Hallo", "Welt!", 5);

            int z1 = 7;
            int z2 = 5;
            
            Console.WriteLine(Dividieren(z1, z2));

            double d1 = 7;
            double d2 = 5;

            Console.WriteLine(Dividieren(d1, d2));
        }

        static int Dividieren(int zahl1, int zahl2)
        {
            int ergebnis = zahl1 / zahl2;

            return ergebnis;
        }

        static double Dividieren(double zahl1, double zahl2)
        {
            double ergebnis = zahl1 / zahl2;

            return ergebnis;
        }

        static void SaySomething(string text1, string text2, int anzahl)
        {
            for (int i = 0; i < anzahl; i++)
            {
                Console.WriteLine(text1 + " " + text2);
            }
        }

    }
}
