using System;

namespace while07
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Zahlenraten\n");

            Console.WriteLine("Wie viele Spiele wollen Sie machen?");
            int spiele = Convert.ToInt32(Console.ReadLine());

            // Festlegen der Obergrenze des Zahlenbereichs
            Console.WriteLine("Wo soll die Obergrenze liegen?");
            int obergrenze = Convert.ToInt32(Console.ReadLine());

            // Festlegen der maximalen Anzahl Versuche
            Console.WriteLine("Wie viele Versuche möchten Sie haben?");
            int versuche = Convert.ToInt32(Console.ReadLine());

            // Variable für gewonnene Spiele
            int gewonnen = 0;

            // FOR-Schleife für die Spiele
            for (int i = 0; i < spiele; i++)
            {
                Console.WriteLine($"\nSpiel {i + 1}:\n");

                Console.WriteLine($"Ich denke an eine Zahl zwischen 1 und {obergrenze}");

                // Generieren einer zufälligen Zahl zwischen 1 und der Obergrenze
                Random rnd = new Random();
                int zahl = rnd.Next(1, obergrenze + 1);

                // Variablen für die Verarbeitung in der Schleife
                int eingabe;
                int zaehler = 0;
                bool erraten = false;

                // Schleife für Versuche
                do
                {
                    Console.WriteLine("Bitte geben Sie eine Zahl ein:");
                    eingabe = Convert.ToInt32(Console.ReadLine());

                    // Switch für die Bewertung der Differenz zwischen 
                    // Eingabe und Zufallszahl
                    switch (eingabe - zahl)
                    {
                        case 0:
                            Console.WriteLine("Richtig!");
                            erraten = true;
                            break;
                        case 1:
                        case -1:
                            Console.WriteLine("Heiss");
                            break;
                        case 2:
                        case -2:
                            Console.WriteLine("Warm");
                            break;
                        default:
                            Console.WriteLine("Kalt");
                            break;
                    }

                    // Anzahl Versuche mitzählen
                    zaehler = zaehler + 1;
                } while (!erraten && zaehler < versuche);

                // Ausgabe am Spielende
                if (erraten)
                {
                    Console.WriteLine("Sie haben richtig geraten!");
                    Console.WriteLine($"Sie haben {zaehler} Versuche gebraucht");
                    gewonnen = gewonnen + 1;
                }
                else
                {
                    Console.WriteLine("Sie haben nicht richtig geraten.");
                    Console.WriteLine($"Die gesuchte Zahl war {zahl}");
                }
            }

            Console.WriteLine($"Sie haben {gewonnen} von {spiele} gewonnen.");
        }
    }
}
