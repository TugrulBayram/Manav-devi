using System;
using System.Collections;

namespace ManavÖdevi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList meyveler = new ArrayList()
            {
                "Elma","Armut","Muz","Kiraz","Çilek"
            };

            ArrayList sebzeler = new ArrayList()
            {
                "Domates","Salatalık","Patates","Soğan","Biber"
            };

            ArrayList manavUrun = new ArrayList();
            ArrayList manavKilo = new ArrayList();

            string cevap = "E";

            while (cevap.ToUpper() == "E")
            {
                Console.WriteLine("Meyve mi Sebze mi?");
                string tur = Console.ReadLine();

                if (tur.ToLower() == "meyve")
                {
                    Console.WriteLine("Meyveler");

                    for (int i = 0; i < meyveler.Count; i++)
                    {
                        Console.WriteLine((i + 1) + " - " + meyveler[i]);
                    }

                    Console.Write("Seçiminiz : ");
                    int secim = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Kaç kilo : ");
                    int kilo = Convert.ToInt32(Console.ReadLine());

                    manavUrun.Add(meyveler[secim - 1]);
                    manavKilo.Add(kilo);

                    Console.WriteLine("Ürün manava eklendi.");
                }

                else if (tur.ToLower() == "sebze")
                {
                    Console.WriteLine("Sebzeler");

                    for (int i = 0; i < sebzeler.Count; i++)
                    {
                        Console.WriteLine((i + 1) + " - " + sebzeler[i]);
                    }

                    Console.Write("Seçiminiz : ");
                    int secim = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Kaç kilo : ");
                    int kilo = Convert.ToInt32(Console.ReadLine());

                    manavUrun.Add(sebzeler[secim - 1]);
                    manavKilo.Add(kilo);

                    Console.WriteLine("Ürün manava eklendi.");
                }

                Console.Write("Başka arzunuz var mı? (E/H): ");
                cevap = Console.ReadLine();
            }

            Console.WriteLine();
            Console.WriteLine("Manavın Elindeki Ürünler");

            for (int i = 0; i < manavUrun.Count; i++)
            {
                Console.WriteLine(manavUrun[i] + " - " + manavKilo[i] + " kg");
            }
        }
    }
}