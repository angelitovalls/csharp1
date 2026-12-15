namespace opdracht18
{
    class Klant
    {
        private int id;
        private string naam;
        private string telefoonnummer;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Naam
        {
            get { return naam; }
            set { naam = value; }
        }

        public string Telefoonnummer
        {
            get { return telefoonnummer; }
            set { telefoonnummer = value; }
        }

        public static List<Klant> Initialiseer()
        {
            List<Klant> lijst = new List<Klant>();

            Klant klant1 = new Klant();
            klant1.Id = 1;
            klant1.Naam = "Marijke";
            klant1.Telefoonnummer = 0612345678;
            lijst.Add(klant1);

            Klant klant2 = new Klant();
            klant2.Id = 2;
            klant2.Naam = "Jan";
            klant2.Telefoonnummer = 0612345677;
            lijst.Add(klant2);

            Klant klant3 = new Klant();
            klant3.Id = 3;
            klant3.Naam = "Tim";
            klant3.Telefoonnummer = 0612345666;
            lijst.Add(klant3);

            Klant klant4 = new Klant();
            klant4.Id = 4;
            klant4.Naam = "Matt";
            klant4.Telefoonnummer = 0612345555;
            lijst.Add(klant4);

            Klant klant5 = new Klant();
            klant5.Id = 5;
            klant5.Naam = "Jeff";
            klant5.Telefoonnummer = 0612344444;
            lijst.Add(klant5);

            return lijst;
        }
    }

    class klant
    {
        static void Main(string[] args)
        {
            List<Klant> klanten = Klant.Initialiseer();

            foreach (Klant k in klanten)
            {
                Console.WriteLine(k.Id + " Naam  " + k.Naam + " Nummer  " + k.Telefoonnummer);
            }
        }
    }
}