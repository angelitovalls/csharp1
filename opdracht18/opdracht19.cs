using System;
using System.Collections.Generic;
using System.Text;

namespace opdracht18
{
    internal class opdracht19
    {
        static void Main(string[] args)
        {
            List<Klant> klanten = Klant.Initialiseer();

            
            var gesorteerd = klanten.OrderBy(k => k.Naam);
            Console.WriteLine("Gesorteerd op naam:");
            foreach (Klant k in gesorteerd)
            {
                Console.WriteLine(k.Naam);
            }

            
            var gefilterd = klanten.Where(k => k.Telefoonnummer.StartsWith("0612345"));
            Console.WriteLine("\nNummer begint met 0612345:");
            foreach (Klant k in gefilterd)
            {
                Console.WriteLine(k.Naam + " " + k.Telefoonnummer);
            }

            
            Console.WriteLine("\nAantal klanten: " + klanten.Count());

        
            Console.WriteLine("Eerste klant: " + gesorteerd.First().Naam);
        }
    }
}