namespace opdracht19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Klant> klanten = Klant.Initialiseer();

            // 1) sorteren op naam en tonen
            var gesorteerd = klanten.OrderBy(k => k.Naam);
            foreach (Klant klant in gesorteerd)
            {
                Console.WriteLine(klant.Naam);
            }

            // 2) telefoonnummer begint met 0612345
            var gefilterd = klanten.Where(k => k.Telefoonnummer.StartsWith("0612345"));
            foreach (Klant klant in gefilterd)
            {
                Console.WriteLine(klant.Naam + " - " + klant.Telefoonnummer);
            }

            // 3) aantal klanten
            Console.WriteLine("Aantal klanten: " + klanten.Count());

            // 4) eerste klant in de gesorteerde lijst
            Console.WriteLine("Eerste klant: " + gesorteerd.First().Naam);
        }
    }
}