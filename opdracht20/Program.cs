namespace opdracht20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<double> cijfers = new List<double>();
            string invoer = "";

            while (invoer != "stop")
            {
                Console.WriteLine("Voer een cijfer in 1 - 10 of zeg stop");
                invoer = Console.ReadLine();

                if (invoer != "stop")
                {
                    double cijfer;
                    if (double.TryParse(invoer, out cijfer) && cijfer >= 1.0 && cijfer <= 10.0)
                    {
                        cijfers.Add(cijfer);
                    }
                    else
                    {
                        Console.WriteLine("Ongeldig cijfer.");
                    }
                }
            }

            if (cijfers.Count > 0)
            {
                Console.WriteLine("Gemiddelde: " + cijfers.Average());
                Console.WriteLine("Hoogste: " + cijfers.Max());
                Console.WriteLine("Laagste: " + cijfers.Min());
                Console.WriteLine("Aantal voldoendes: " + cijfers.Where(c => c >= 5.5).Count());

                Console.WriteLine("Alle cijfers van hoog naar laag:");
                foreach (double c in cijfers.OrderByDescending(c => c))
                {
                    Console.WriteLine(c);
                }
            }

            Console.ReadLine();
        }
    }
}