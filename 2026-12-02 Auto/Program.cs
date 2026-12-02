namespace EinfAutoKlasse
{

    class Programm
    {
        [STAThread]
        static void Main()
        {
            Auto Auto1 = new Auto();

            Auto1.SetMarke("Renault");
            Console.WriteLine(Auto1.GetMarke());
        }
    }

    class Auto
    {

        private string marke = string.Empty;
        private bool gestartet;
        public void Anlasser()
        {
            gestartet = !gestartet;
        }

        public bool IstAn()
        {
            return gestartet;
        }
        public string GetMarke()
        {
            return marke;
        }

        public void SetMarke(string m)
        {
            marke = m;
        }
    }
}
