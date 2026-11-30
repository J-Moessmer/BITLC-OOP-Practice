using System;

namespace switch02
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("(1) Döner");
            Console.WriteLine("(2) Currywurst");
            Console.WriteLine("(3) Pommes Frites");
            Console.WriteLine("(4) Schaschlik");
            Console.WriteLine("(5) Hähnchen");

            int eingabe = Convert.ToInt32(Console.ReadLine());

            switch (eingabe)
            {
                case 1:
                case 2:
                case 3:
                    Console.WriteLine("Sie haben Döner oder Currywurst oder Pommes gewählt");
                    break;
                case 4:
                    Console.WriteLine("Sie haben Schaschlik gewählt");
                    break;
                case 5:
                    Console.WriteLine("Sie haben Hähnchen gewählt");
                    break;
                default:
                    Console.WriteLine("Das ist nicht auf der Karte");
                    break;
            }
        }
    }
}
