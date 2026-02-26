using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lufthansa {
    internal class Program {
        public struct Csomag {
            public string azonosito;
            public double suly;
            public double terfogat;
        }

        public struct csaladiCsomag {
            public string csaladAzonosito;
            public double osszSuly;
            public double osszTerfogat;
            public List<Csomag> csomagok;
        }

        public struct kontener {
            public int azonosito;
            public int erokar;
            public double suly;
            public double terfogat;
            public List<csaladiCsomag> csomagok;
        }

        static Dictionary<string, csaladiCsomag> beolvas(string fajlNev)
        {
            Dictionary<string, csaladiCsomag> csaladiCsomagok = new Dictionary<string, csaladiCsomag>();
            StreamReader sr = new StreamReader(fajlNev);
            while (!sr.EndOfStream)
            {
                string sor = sr.ReadLine().Replace(".", ",");
                string[] adatok = sor.Split(';');
                double beSuly = Convert.ToDouble(adatok[2]);
                double beTerfogat = Convert.ToDouble(adatok[3]);
                Csomag ujCsomag = new Csomag { azonosito = adatok[0], suly = beSuly, terfogat = beTerfogat };

                if (csaladiCsomagok.ContainsKey(adatok[1]))
                {
                    csaladiCsomag cs = csaladiCsomagok[adatok[1]];
                    cs.osszSuly += beSuly;
                    cs.osszTerfogat += beTerfogat;
                    cs.csomagok.Add(ujCsomag);
                    csaladiCsomagok[adatok[1]] = cs;
                }
                else
                {
                    csaladiCsomag cs = new csaladiCsomag();
                    cs.csaladAzonosito = adatok[1];
                    cs.osszSuly = beSuly;
                    cs.osszTerfogat = beTerfogat;
                    cs.csomagok = new List<Csomag>();
                    cs.csomagok.Add(ujCsomag);
                    csaladiCsomagok.Add(adatok[1], cs);
                }
            }
            sr.Close();
            return csaladiCsomagok;
        }

        static kontener[] initKontener() {
            kontener[] k = new kontener[5];
            for (int i = 0; i < 5; i++) {
                kontener kk = new kontener();
                kk.azonosito = i + 1;
                kk.erokar = i - 2;
                kk.suly = 0;
                kk.terfogat = 0;
                kk.csomagok = new List<csaladiCsomag>();
                k[i] = kk;
            }
            return k;
        }

        static string legnehezebbK(Dictionary<string, csaladiCsomag> cs, int k)
        {
            List<csaladiCsomag> cscs = new List<csaladiCsomag>();
            foreach (KeyValuePair<string, csaladiCsomag> c in cs)
            {
                cscs.Add(c.Value);
            }
            for (int i = 0; i < cscs.Count - 1; i++)
            {
                for (int j = i + 1; j < cscs.Count; j++)
                {
                    if (cscs[i].osszSuly < cscs[j].osszSuly)
                    {
                        (cscs[i], cscs[j]) = (cscs[j], cscs[i]);
                    }
                }
            }
            return cscs[k - 1].csaladAzonosito;
        }

        static double sulypont(kontener[] k) {
            double so = 0;
            double o = 0;
            for (int i = 0; i < k.Length; i++) {
                so += k[i].suly * k[i].erokar;
                o += k[i].suly;
            }
            return so / o;
        }

        static int legjobbKontener(kontener[] k, csaladiCsomag cs)
        {
            int legjobb = -1;
            double legjobbSulypont = double.MaxValue;

            for (int i = 0; i < k.Length; i++)
            {
                if (belefer(k[i], cs))
                {
                    kontener[] temp = (kontener[])k.Clone();
                    kontener tempK = temp[i];
                    tempK.suly += cs.osszSuly;
                    tempK.terfogat += cs.osszTerfogat;
                    temp[i] = tempK;

                    double ujSulypont = Math.Abs(sulypont(temp));
                    if (ujSulypont < legjobbSulypont)
                    {
                        legjobbSulypont = ujSulypont;
                        legjobb = i;
                    }
                }
            }
            return legjobb;
        }

        static bool belefer(kontener k, csaladiCsomag cs)
        {
            return k.suly + cs.osszSuly <= 1500 && k.terfogat + cs.osszTerfogat <= 6;
        }

        static void betesz(ref kontener k, csaladiCsomag cs)
        {
            k.suly += cs.osszSuly;
            k.terfogat += cs.osszTerfogat;
            k.csomagok.Add(cs);
        }

        static void rakod(kontener[] k, Dictionary<string, csaladiCsomag> csaladiCsomagok)
        {
            List<csaladiCsomag> rendezett = new List<csaladiCsomag>(csaladiCsomagok.Values);
            for (int i = 0; i < rendezett.Count - 1; i++)
            {
                int maxIdx = i;
                for (int j = i + 1; j < rendezett.Count; j++)
                {
                    if (rendezett[j].osszSuly > rendezett[maxIdx].osszSuly)
                    {
                        maxIdx = j;
                    }
                }
                if (maxIdx != i)
                {
                    (rendezett[i], rendezett[maxIdx]) = (rendezett[maxIdx], rendezett[i]);
                }
            }

            foreach (csaladiCsomag cs in rendezett)
            {
                int legjobb = legjobbKontener(k, cs);
                if (legjobb != -1)
                {
                    kontener kk = k[legjobb];
                    betesz(ref kk, cs);
                    k[legjobb] = kk;
                }
            }
        }

        static void kiirasKontener(kontener[] k)
        {
            Console.WriteLine("--- LUFTHANSA JÁRAT RAKODÁSI TERV ---");
            foreach (kontener kk in k)
            {
                Console.WriteLine($"Konténer {kk.azonosito} (Erőkar: {kk.erokar}): " +
                    $"{kk.suly} kg / {kk.terfogat} m^3 - {kk.csomagok.Count} család");
            }

            double sp = sulypont(k);
            Console.WriteLine($"\nA repülőgép VÉGSŐ súlypontja (CG): {sp}");
            if (Math.Abs(sp) < 0.5)
            {
                Console.WriteLine("A gép tökéletes egyensúlyban van. Felszállás engedélyezve!");
            }
            else
            {
                Console.WriteLine("A gép NEM egyensúlyban van. Felszállás nem engedélyezett!");
            }
        }

        static void Main(string[] args)
        {
            Dictionary<string, csaladiCsomag> csaladiCsomagok = beolvas("../../csomagok.csv");
            kontener[] k = initKontener();
            rakod(k, csaladiCsomagok);
            kiirasKontener(k);
        }
    }
}
