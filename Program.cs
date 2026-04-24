using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace autok_mozgasa
{
    class Jeladas
    {
        public string Rendszam { get; set; }
        public int Ora { get; set; }
        public int Perc { get; set; }
        public int Sebesseg { get; set; }
        public int IdoPercben => Ora * 60 + Perc;
    }

    class Program
    {   
        static void Main(string[] args)
        { 
            List<Jeladas> jeladasok = new List<Jeladas>();
            try
            {
                foreach (var sor in File.ReadAllLines("jeladas.txt"))
                {
                    var adatok = sor.Split('\t');
                    jeladasok.Add(new Jeladas
                    {
                        Rendszam = adatok[0],
                        Ora = int.Parse(adatok[1]),
                        Perc = int.Parse(adatok[2]),
                        Sebesseg = int.Parse(adatok[3])
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba a fájl beolvasásakor: " + ex.Message);
                return;
            }

            
            Console.WriteLine("2. feladat:");
            var utolso = jeladasok.Last();
            Console.WriteLine($"Az utolsó jeladás időpontja {utolso.Ora}:{utolso.Perc}, a jármű rendszáma {utolso.Rendszam}");

            Console.WriteLine("3. feladat:");
            string ElsoRendszam = jeladasok[0].Rendszam;
            var elsoJarmuIdopontjai = jeladasok
                .Where(j => j.Rendszam == ElsoRendszam)
                .Select(j => $"{j.Ora}:{j.Perc}");
            Console.WriteLine($"Az első jármű: {ElsoRendszam}");
            Console.WriteLine($"Jeladásainak időpontjai: {string.Join(" ", elsoJarmuIdopontjai)}");

            
            Console.WriteLine("4. feladat:");
            Console.Write("Kérem, adja meg az órát: ");
            int beOra = int.Parse(Console.ReadLine());
            Console.Write("Kérem, adja meg a percet: ");
            int bePerc = int.Parse(Console.ReadLine());

            int szamlalo = jeladasok.Count(j => j.Ora == beOra && j.Perc == bePerc);
            Console.WriteLine($"A jeladások száma: {szamlalo}");

            Console.WriteLine("5. feladat:");
            int maxSebesseg = jeladasok.Max(j => j.Sebesseg);
            var maxSebesseguek = jeladasok
                .Where(j => j.Sebesseg == maxSebesseg)
                .Select(j => j.Rendszam)
                .Distinct();
            Console.WriteLine($"A legnagyobb sebesség km/h: {maxSebesseg}");
            Console.WriteLine($"A járművek: {string.Join(" ", maxSebesseguek)}");

            Console.WriteLine("6. feladat:");
            Console.Write("Kérem, adja meg a rendszámot: ");
            string beRendszam = Console.ReadLine();

            var autoJeladasai = jeladasok.Where(j => j.Rendszam == beRendszam).ToList();

            if (autoJeladasai.Count == 0)
            {
                Console.WriteLine("Nem szerepel a bekért rendszámmal jármű.");
            }
            else
            {
                double tavolsag = 0.0;
                for (int i = 0; i < autoJeladasai.Count; i++)
                {
                    Console.WriteLine($"{autoJeladasai[i].Ora}:{autoJeladasai[i].Perc} {tavolsag:F1} km");


                    if (i < autoJeladasai.Count - 1)
                    {
                        double idokulonbsegOra = (autoJeladasai[i + 1].IdoPercben - autoJeladasai[i].IdoPercben) / 60.0;
                        tavolsag += autoJeladasai[i].Sebesseg * idokulonbsegOra;
                    }
                }
            }

            using (StreamWriter sw = new StreamWriter("ido.txt"))
            {
                var rendszamok = jeladasok.Select(j => j.Rendszam).Distinct();
                foreach (var rsz in rendszamok)
                {
                    var jarmuAdatok = jeladasok.Where(j => j.Rendszam == rsz).ToList();
                    var elsoJel = jarmuAdatok.First();
                    var utolsoJel = jarmuAdatok.Last();
                    sw.WriteLine($"{rsz} {elsoJel.Ora} {elsoJel.Perc} {utolsoJel.Ora} {utolsoJel.Perc}");
                }
            }
        }
    }
}