using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace poligon392026B
{
    internal class Poligon
    {
        public int br_temena;
        public Tacka[] teme;
        public Poligon(int n)
        {
            br_temena = n;
            teme = new Tacka[n];
        }
        public Poligon(int n, Tacka[] temena)
        {
            br_temena = n;
            teme = new Tacka[n];
            for (int i = 0; i < br_temena; i++)
            {
                teme[i] = temena[i];
            }
        }
        public static Poligon unos()
        {
            Console.WriteLine("Koliko temena?");
            int n = Convert.ToInt32(Console.ReadLine());
            Poligon novi = new Poligon(n);
            for (int i = 0; i < n; i++)
            {
                novi.teme[i] = new Tacka();
                Console.WriteLine("T[{0}].x =", i + 1);
                novi.teme[i].x = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("y koord tacke T({0})=", i + 1);
                novi.teme[i].y = Convert.ToDouble(Console.ReadLine());
            }
            return novi;
        }
        public void stampa()
        {
            Console.WriteLine("Poligon ima {0} temena", br_temena);
            for (int i = 0; i < br_temena; i++)
            {
                Console.WriteLine("Koordinate {0}. tacke su x={1} i y={2}", i + 1, teme[i].x, teme[i].y);
            }
        }
        public void snimi()
        {
            StreamWriter izlaz = new StreamWriter("poligon.txt");
            izlaz.WriteLine(br_temena);
            for (int i = 0; i < br_temena; i++)
            {
                izlaz.WriteLine(teme[i].x);
                izlaz.WriteLine(teme[i].y);
            }
            izlaz.Close();
        }
        public static Poligon ucitaj()
        {
            StreamReader ulaz = new StreamReader("poligon.txt");
            int n = Convert.ToInt32(ulaz.ReadLine());
            Poligon novi = new Poligon(n);
            for (int i = 0; i < n; i++)
            {
                novi.teme[i] = new Tacka();
                novi.teme[i].x = Convert.ToDouble(ulaz.ReadLine());
                novi.teme[i].y = Convert.ToDouble(ulaz.ReadLine());
            }
            return novi;
        }
        public double obim()
        {
            Vektor a;
            double obim = 0;
            for (int i = 0; i < br_temena - 1; i++)
            {
                a = new Vektor(teme[i], teme[i + 1]);
                obim += a.duzina();
            }
            a = new Vektor(teme[br_temena - 1], teme[0]);
            obim += a.duzina();
            return obim;
        }
        public bool prost()
        {
            for (int i = 0; i < br_temena - 1; i++)
            {
                for (int j = i + 1; j < br_temena; j++)
                {
                    if (Tacka.jednake(teme[i], teme[j]))
                    {
                        return false;
                    }
                }
            }
            Vektor[] stranica = new Vektor[br_temena];
            for (int i = 0; i < br_temena - 1; i++)
            {
                stranica[i] = new Vektor(teme[i], teme[i + 1]);
            }
            stranica[br_temena - 1] = new Vektor(teme[br_temena - 1], teme[0]);
            for (int i = 0; i < br_temena; i++)
            {
                int kraj;
                if (i == 0) kraj = br_temena - 1;
                else kraj = br_temena;
                for (int j = i + 2; j < kraj; j++)
                {
                    if (Vektor.seku_se(stranica[i], stranica[j]))
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        public bool konveksan()
        {
            int brojac = 0;
            for (int i = 0; i < br_temena; i++)
            {
                Vektor prvi = new Vektor(teme[i], teme[(i + 1) % br_temena]);
                Vektor drugi = new Vektor(teme[(i + 1) % br_temena], teme[(i + 2) % br_temena]);
                if (Vektor.VP(prvi, drugi) > 0) brojac++;
            }
            if ((brojac == br_temena) || (brojac == 0)) return true;
            return false;
        }
        public double povrsina()
        {
            double plus = 0, minus = 0;
            for (int i = 0; i < br_temena; i++)
            {
                plus += teme[i].x * teme[(i + 1) % br_temena].y;
                minus += teme[i].y * teme[(i + 1) % br_temena].x;
            }
            return Math.Abs(plus - minus) / 2;
        }
        public bool tacka_u(Tacka T)
        {
            bool dalijeu = false;
            Tacka kraj = new Tacka(int.MaxValue, T.y);
            Vektor v = new Vektor(T, kraj);
            int br = 0;
            for (int i = 0; i < br_temena; i++)
            {
                if ((teme[i].y > T.y) != (T.y < teme[(i + 1) % br_temena].y))
                {
                    if ((teme[i].y == teme[(i + 1) % br_temena].y) && (teme[i].y == T.y))
                    {
                        if (Ravan.SIS(v, teme[(i - 1 + br_temena) % br_temena], teme[(i + 1) % br_temena]) == -1)
                        {
                            br++;
                        }
                    }
                    double vrednost_str = teme[i].x + ((T.y - teme[i].y) * (teme[(i + 1) % br_temena].x - teme[i].x) / (teme[(i + 1) % br_temena].y - teme[i].y));
                    if (vrednost_str > T.x)
                    {
                        br++;
                    }
                }
            }
            if (br % 2 != 0) { dalijeu = true; }
            return dalijeu;
        }
        public bool da_li_je_deltoid()
        {
            if (br_temena < 4) { Console.WriteLine("Nije deltoid"); return false; }
            Vektor prvi = new Vektor(teme[0], teme[1]);
            Vektor drugi = new Vektor(teme[1], teme[2]);
            Vektor treci = new Vektor(teme[0], teme[3]);
            Vektor cetvrti = new Vektor(teme[2], teme[3]);
            if (prvi.duzina() != drugi.duzina())
            {
                if (prvi.duzina() == treci.duzina())
                {
                    if (drugi.duzina() == cetvrti.duzina())
                    {
                        Console.WriteLine("Jeste deltoid");
                        return true;
                    }
                    else
                    {
                        Console.WriteLine("Nije deltoid");
                        return false;
                    }
                }
                else
                {
                    Console.WriteLine("Nije deltoid");
                    return false;
                }
            }
            else
            {
                if (treci.duzina() == cetvrti.duzina())
                {
                    Console.WriteLine("Jeste deltoid");
                    return true;
                }
                else
                {
                    Console.WriteLine("Nije deltoid");
                    return false;
                }
            }
        }
        public bool da_li_je_pravougaonik()
        {
            if (br_temena < 4) { Console.WriteLine("Nije deltoid"); return false; }
            Vektor a1 = new Vektor(teme[0], teme[1]);
            Vektor a2 = new Vektor(teme[2], teme[3]);
            Vektor b2 = new Vektor(teme[0], teme[3]);
            Vektor b1 = new Vektor(teme[1], teme[2]);
            if ((a1.duzina() == a2.duzina()) && (Vektor.VP(a1, a2) == 0))
            {
                if ((b1.duzina() == b2.duzina()) && (Vektor.VP(b1, b2) == 0))
                {
                    Console.WriteLine("Jeste pravougaonik");
                    return true;
                }
                else
                {
                    Console.WriteLine("Nije pravougaonik");
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Nije pravougaonik");
                return false;
            }
        }
        public bool da_li_je_pravougli_trapez()
        {
            if (br_temena < 4) { Console.WriteLine("Nije deltoid"); return false; }
            Vektor a = new Vektor(teme[0], teme[1]);
            Vektor c = new Vektor(teme[2], teme[3]);
            Vektor d = new Vektor(teme[0], teme[3]);
            Vektor b = new Vektor(teme[1], teme[2]);
            if ((Vektor.SP(a, d) == 0) && (Vektor.SP(c, d) == 0) && (Vektor.VP(a, c) == 0))
            {
                Console.WriteLine("Jeste pravougli trapez");
                return true;
            }
            else
            {
                if ((Vektor.SP(c, b) == 0) && (Vektor.SP(c, d) == 0) && (Vektor.VP(b, d) == 0))
                {
                    Console.WriteLine("Jeste pravougli trapez");
                    return true;
                }
                else
                {
                    Console.WriteLine("Nije pravougli trapez");
                    return false;
                }
            }
        }
    }
}
