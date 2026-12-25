using graf1;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace graf1
{
    internal class graf
    {
        public string[] Cvor;
        public List<grana>[] grane;
        public graf() { }

        public void Unos()
        {
            Console.WriteLine("Unesite broj cvorova");
            int n = Convert.ToInt32(Console.ReadLine());
            Cvor = new string[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Unesite ime cvora");
                Cvor[i] = Console.ReadLine();
            }
            grane = new List<grana>[n];
            for (int i = 0; i < n; i++)
            {
                grane[i] = new List<grana>();
                Console.WriteLine($"Sused cvora {i}");
                int sused = Convert.ToInt32(Console.ReadLine());
                while (sused != -1)
                {
                    grana Nova = new grana();
                    Nova.cvor = sused;
                    Console.WriteLine("Unesite tezinu");
                    int tezina = Convert.ToInt32(Console.ReadLine());
                    Nova.tezina = tezina;
                    grane[i].Add(Nova);
                    Console.WriteLine($"Sused cvora {i}");
                    sused = Convert.ToInt32(Console.ReadLine());
                }
            }
        }
        public void Ispis()
        {
            for (int i = 0; i < Cvor.Length; i++)
            {
                Console.WriteLine($"Cvor {i} {Cvor[i]}");
                foreach (grana g in grane[i])
                {
                    Console.WriteLine($"Sused {g.cvor} Tezina {g.tezina}");
                }
            }
        }
        public void Snimi()
        {
            System.IO.StreamWriter sw = new System.IO.StreamWriter("graf.txt");
            sw.WriteLine(Cvor.Length);
            for (int i = 0; i < Cvor.Length; i++)
            {
                sw.WriteLine(Cvor[i]);
            }
            for (int i = 0; i < Cvor.Length; i++)
            {
                foreach (grana g in grane[i])
                {
                    sw.WriteLine($"{g.cvor}");
                    sw.WriteLine($"{g.tezina}");
                }
                sw.WriteLine("-1");
            }
            sw.Close();
        }
        public void Ucitaj()
        {
            System.IO.StreamReader sr = new System.IO.StreamReader("graf.txt");
            int n = Convert.ToInt32(sr.ReadLine());
            Cvor = new string[n];
            for (int i = 0; i < n; i++)
            {
                Cvor[i] = sr.ReadLine();
            }
            grane = new List<grana>[n];
            for (int i = 0; i < n; i++)
            {
                grane[i] = new List<grana>();
                int sused = Convert.ToInt32(sr.ReadLine());
                while (sused != -1)
                {
                    grana Nova = new grana();
                    Nova.cvor = sused;
                    Nova.tezina = Convert.ToInt32(sr.ReadLine());
                    grane[i].Add(Nova);
                    sused = Convert.ToInt32(sr.ReadLine());
                }
            }
            sr.Close();
        }
        public int povezan()
        {
            int KP = 0;
            Queue<int> Red = new Queue<int>();
            int[] P = new int[Cvor.Length];
            for (int i = 0; i < Cvor.Length; i++)
            {
                P[i] = 0;
            }
            for (int i = 0; i < Cvor.Length; i++)
            {
                if (P[i] == 0)
                {
                    KP++;
                    Red.Enqueue(i);
                    while (Red.Count > 0)
                    {
                        int sled = Red.Dequeue();
                        foreach (grana g in grane[sled])
                        {
                            if (P[g.cvor] == 0)
                            {
                                Red.Enqueue(g.cvor);
                            }
                            P[g.cvor] = KP;
                        }
                    }
                }
            }
            return KP;
        }
        public string BF(int poc)
        {
            string rez = "";
            int[] T = new int[Cvor.Length];
            for (int i = 0; i < Cvor.Length; i++)
            {
                T[i] = 99;
            }
            T[poc] = 0;
            List<grana_t> grane_t = new List<grana_t>();
            for (int i = 0; i < Cvor.Length; i++)
            {
                foreach (grana g in grane[i])
                {
                    grana_t Nova = new grana_t();
                    Nova.from = i;
                    Nova.to = g.cvor;
                    Nova.w = g.tezina;
                    grane_t.Add(Nova);
                }
            }
            int iter = 0;
            while (iter < Cvor.Length)
            {
                int bilo = 0;
                for (int i = 0; i < grane_t.Count; i++)
                {
                    if (T[grane_t[i].from] + grane_t[i].w < T[grane_t[i].to])
                    {
                        T[grane_t[i].to] = T[grane_t[i].from] + grane_t[i].w;
                        bilo = 1;
                    }
                }
                if (bilo == 0) break;
                iter++;
            }
            if (iter == Cvor.Length)
            {
                rez = "Postoji negativan ciklus";
            }
            else
            {
                for (int i = 0; i < Cvor.Length; i++)
                {
                    rez += $"Cvor {i} {Cvor[i]} Tezina {T[i]}\n";
                }
            }
            // ispis rezultata
            return rez;
        }
        public void Kruskal()
        {
            List<grana_t> svi = new List<grana_t>();

            for (int i = 0; i < Cvor.Length; i++)
            {
                foreach (grana g in grane[i])
                {
                    grana_t Nova = new grana_t();
                    Nova.from = i;
                    Nova.to = g.cvor;
                    Nova.w = g.tezina;
                    svi.Add(Nova);
                    Console.WriteLine(svi.Count);
                }
            }
            Console.WriteLine(svi.Count);
            int br_oblasti = 0;
            int[] Oblast = new int[Cvor.Length];
            for (int i = 0; i < Cvor.Length; i++)
            {
                Oblast[i] = 0;
            }
            List<grana_t> resenje = new List<grana_t>();
            while (resenje.Count < Cvor.Length - 1)
            {
                int min = svi[0].w;
                int min_index = 0;
                for (int i = 1; i < svi.Count; i++)
                {
                    if (svi[i].w < min)
                    {
                        min = svi[i].w;
                        min_index = i;
                    }
                }
                if ((Oblast[svi[min_index].from] == 0) && (Oblast[svi[min_index].to] == 0))
                {
                    br_oblasti++;
                    Oblast[svi[min_index].from] = br_oblasti;
                    Oblast[svi[min_index].to] = br_oblasti;
                    resenje.Add(svi[min_index]);
                }
                if ((Oblast[svi[min_index].from] == 0) && (Oblast[svi[min_index].to] != 0))
                {
                    Oblast[svi[min_index].from] = Oblast[svi[min_index].to];
                    resenje.Add(svi[min_index]);
                }
                if ((Oblast[svi[min_index].from] != 0) && (Oblast[svi[min_index].to] == 0))
                {
                    Oblast[svi[min_index].to] = Oblast[svi[min_index].from];
                    resenje.Add(svi[min_index]);
                }
                if (Oblast[svi[min_index].from] != (Oblast[svi[min_index].to]))
                {
                    if ((Oblast[svi[min_index].from] != 0) && (Oblast[svi[min_index].to] != 0))
                    {
                        int stara = Oblast[svi[min_index].to];          // sacuvati PRE petlje!
                        int nova = Oblast[svi[min_index].from];
                        for (int i = 0; i < Cvor.Length; i++)
                        {
                            if (Oblast[i] == stara)
                            {
                                Oblast[i] = nova;
                            }
                        }
                    }
                    resenje.Add(svi[min_index]);
                }
                svi.RemoveAt(min_index);
            }
            Console.WriteLine("Resenje");
            foreach (grana_t g in resenje)
            {
                Console.WriteLine($"Grana " + Cvor[g.from] + " - " + Cvor[g.to] + " Tezina:" + g.w.ToString());
            }
        }
        public string Dijkstra(int poc)
        {
            int n = Cvor.Length;
            if (poc < 0 || poc >= n) return "Nepostojeci cvor";
            for (int i = 0; i < n; ++i)
            {
                foreach (grana g in grane[i])
                {
                    if (g.tezina < 0) return "Postoji negativna vrednost dajkstra nece raditi";
                }
            }
            int[] T = new int[n];
            int[] Prethodni = new int[n];
            bool[] Obradjen = new bool[n];
            for (int i = 0; i < n; i++)
            {
                T[i] = int.MaxValue;
                Prethodni[i] = -1;
            }
            T[poc] = 0;

            for (int k = 0; k < n; k++)
            {
                int u = -1;
                for (int i = 0; i < n; i++)
                {
                    if (!Obradjen[i] && T[i] != int.MaxValue && (u == -1 || T[i] < T[u]))
                    {
                        u = i;
                    }
                }
                if (u == -1) break;
                Obradjen[u] = true;

                foreach (grana g in grane[u])
                {
                    if (T[u] + g.tezina < T[g.cvor])
                    {
                        T[g.cvor] = T[u] + g.tezina;
                        Prethodni[g.cvor] = u;
                    }
                }
            }

            string rez = "";
            for (int i = 0; i < n; i++)
            {
                if (T[i] == int.MaxValue)
                {
                    rez += $"Cvor {i} {Cvor[i]} nije dostizan\n";
                    continue;
                }
                string put = Cvor[i];
                for (int p = Prethodni[i]; p != -1; p = Prethodni[p])
                {
                    put = Cvor[p] + " -> " + put;
                }
                rez += $"Cvor {i} {Cvor[i]} Tezina {T[i]} Put: {put}\n";
            }
            return rez;
        }
        public void Prim()
{
    int n = Cvor.Length;
    if (n == 0) return;

    int[] Cena = new int[n];
    int[] Roditelj = new int[n];
    bool[] UStablu = new bool[n];
    for (int i = 0; i < n; i++)
    {
        Cena[i] = int.MaxValue;
        Roditelj[i] = -1;
    }
    Cena[0] = 0;

    int ukupno = 0;
    int broj = 0;
    List<grana_t> resenje = new List<grana_t>();

    for (int k = 0; k < n; k++)
    {
        int u = -1;
        for (int i = 0; i < n; i++)
        {
            if (!UStablu[i] && Cena[i] != int.MaxValue && (u == -1 || Cena[i] < Cena[u]))
            {
                u = i;
            }
        }
        if (u == -1) break;

        UStablu[u] = true;
        broj++;
        if (Roditelj[u] != -1)
        {
            grana_t Nova = new grana_t();
            Nova.from = Roditelj[u];
            Nova.to = u;
            Nova.w = Cena[u];
            resenje.Add(Nova);
            ukupno += Cena[u];
        }

        foreach (grana g in grane[u])
        {
            if (!UStablu[g.cvor] && g.tezina < Cena[g.cvor])
            {
                Cena[g.cvor] = g.tezina;
                Roditelj[g.cvor] = u;
            }
        }
    }

    if (broj < n)
    {
        Console.WriteLine("Graf nije povezan, nema razapinjuceg stabla");
        return;
    }
    Console.WriteLine("Resenje");
    foreach (grana_t g in resenje)
    {
        Console.WriteLine("Grana " + Cvor[g.from] + " - " + Cvor[g.to] + " Tezina:" + g.w);
    }
    Console.WriteLine("Ukupna tezina: " + ukupno);
}
    }
}