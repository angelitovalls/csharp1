namespace opdracht17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hoe groot moet de array zijn?");
            string invoer = Console.ReadLine();

            try
            {
                int lengte = int.Parse(invoer);
                string[] namen = new string[lengte];

                for (int i = 0; i < lengte; i++)
                {
                    namen[i] = "Naam" + (i + 1);
                }

                Console.WriteLine("Array gemaakt met " + lengte + " plekken:");
                foreach (string naam in namen)
                {
                    Console.WriteLine(naam);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Dat is geen geldig getal.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Dat getal is te groot of te klein.");
            }
            catch (Exception)
            {
                Console.WriteLine("Ongeldige lengte .");
            }

            Console.ReadLine();
        }
    }
}