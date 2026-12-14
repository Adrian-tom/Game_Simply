using System;
using System.Collections.Generic;
using System.Linq;

namespace GraSimply.Logika.Wolny
{
    /// <summary>
    /// Klasy bohatera Przetrwania: wybór raz na grę od 3. poziomu, premia do HP i trzy własne ciosy specjalne
    /// (klawisze Q, C, V; jak dotąd tylko nocą). Wędrowiec, czyli bohater bez klasy, ma wir, szarżę i okrzyk.
    /// </summary>
    public sealed partial class SwiatWolny
    {
        public const int PoziomWyboruKlasy = 3;

        /// <summary>Klasy do wyboru, w kolejności z panelu postaci.</summary>
        public static readonly string[] Klasy = { "Wojownik", "Mag", "Lotrzyk", "Druid", "Nekromanta" };

        private static readonly Dictionary<string, double> PremieHpKlas = new Dictionary<string, double>
        {
            { "Wojownik", 20 }, { "Mag", -15 }, { "Lotrzyk", 0 }, { "Druid", 0 }, { "Nekromanta", -10 },
        };

        private static readonly Dictionary<string, string> OpisyKlas = new Dictionary<string, string>
        {
            { "Wojownik", "Wytrzymały, +20 HP. Furia: 10 s większe obrażenia i szybszy oddech." },
            { "Mag", "Kruchy, -15 HP. Kula ognia, fala mrozu, mignięcie." },
            { "Lotrzyk", "Cios w plecy, zasłona dymna i grad noży." },
            { "Druid", "Pnącza, leczenie i wilcza szarża." },
            { "Nekromanta", "-10 HP. Wyssanie życia, klątwa i kościany pancerz." },
        };

        private static readonly (string Id, string Nazwa, string Klawisz, double Czas)[] SpecjalneWojownika =
        {
            ("wir", "Wir", "Q", 8.0), ("szarza", "Szarża", "C", 10.0), ("furia", "Furia", "V", 16.0),
        };

        private static readonly (string Id, string Nazwa, string Klawisz, double Czas)[] SpecjalneMaga =
        {
            ("kula_ognia", "Kula ognia", "Q", 8.0), ("fala_mrozu", "Fala mrozu", "C", 12.0), ("mignienie", "Mignięcie", "V", 10.0),
        };

        private static readonly (string Id, string Nazwa, string Klawisz, double Czas)[] SpecjalneLotrzyka =
        {
            ("cios_w_plecy", "Cios w plecy", "Q", 8.0), ("zaslona_dymna", "Zasłona dymna", "C", 14.0), ("grad_nozy", "Grad noży", "V", 10.0),
        };

        private static readonly (string Id, string Nazwa, string Klawisz, double Czas)[] SpecjalneDruida =
        {
            ("pnacza", "Pnącza", "Q", 12.0), ("leczenie", "Leczenie", "C", 16.0), ("wilcza_szarza", "Wilcza szarża", "V", 10.0),
        };

        private static readonly (string Id, string Nazwa, string Klawisz, double Czas)[] SpecjalneNekromanty =
        {
            ("wyssanie", "Wyssanie", "Q", 8.0), ("klatwa", "Klątwa", "C", 14.0), ("koscany_pancerz", "Kościany pancerz", "V", 16.0),
        };

        private double _furia, _koscanyPancerz;

        /// <summary>Ciosy specjalne dostępne teraz: Wędrowiec ma wir, szarżę i okrzyk, klasa ma własne.</summary>
        public IReadOnlyList<(string Id, string Nazwa, string Klawisz, double Czas)> SpecjalneTeraz
        {
            get
            {
                switch (KlasaBohatera)
                {
                    case "Wojownik": return SpecjalneWojownika;
                    case "Mag": return SpecjalneMaga;
                    case "Lotrzyk": return SpecjalneLotrzyka;
                    case "Druid": return SpecjalneDruida;
                    case "Nekromanta": return SpecjalneNekromanty;
                    default: return Specjalne;
                }
            }
        }

        /// <summary>Id ciosu specjalnego przypisanego do klawisza (Q, C, V) w bieżącej klasie; null, gdy brak.</summary>
        public string SpecjalDlaKlawisza(string klawisz)
        {
            foreach ((string id, string _, string k, double _) in SpecjalneTeraz)
            {
                if (k == klawisz)
                {
                    return id;
                }
            }
            return null;
        }

        /// <summary>Krótki, prawdziwy opis klasy do panelu postaci.</summary>
        public static string OpisKlasy(string klasa)
        {
            return klasa != null && OpisyKlas.TryGetValue(klasa, out string opis) ? opis : "";
        }

        /// <summary>Klasa pasująca do najwyższego atrybutu; remis wygrywa wcześniejszy w <see cref="Atrybuty.Kolejnosc"/>.</summary>
        public string PolecanaKlasa()
        {
            string naj = Logika.Atrybuty.Kolejnosc[0];
            foreach (string a in Logika.Atrybuty.Kolejnosc)
            {
                if (Atr(a) > Atr(naj))
                {
                    naj = a;
                }
            }
            switch (naj)
            {
                case "zrecznosc": return "Lotrzyk";
                case "madrosc": return "Druid";
                case "inteligencja": return "Mag";
                case "charyzma": return "Nekromanta";
                default: return "Wojownik";
            }
        }

        /// <summary>Dlaczego klasy nie można teraz wybrać; null = można.</summary>
        public string PowodKlasy(string klasa)
        {
            if (klasa == null || Array.IndexOf(Klasy, klasa) < 0)
            {
                return "Nie ma takiej klasy.";
            }
            if (KlasaBohatera != null)
            {
                return "Klasę wybrano już raz i nie da się jej zmienić.";
            }
            if (PoziomBohatera < PoziomWyboruKlasy)
            {
                return $"Klasę wybierzesz od {PoziomWyboruKlasy}. poziomu.";
            }
            return null;
        }

        /// <summary>Wybór klasy: raz na grę, od 3. poziomu. Zwraca false z wpisem w dzienniku, gdy się nie da.</summary>
        public bool WybierzKlase(string klasa)
        {
            string powod = PowodKlasy(klasa);
            if (powod != null)
            {
                Pisz(powod);
                return false;
            }
            KlasaBohatera = klasa;
            PotrzebnyZapis = true;
            Hp = Math.Min(Hp, MaxHp);
            Pisz($"Wybierasz klasę: {klasa}.");
            return true;
        }

        /// <summary>Premia do maks. HP wynikająca z klasy.</summary>
        private double PremiaHpKlasy()
        {
            return KlasaBohatera != null && PremieHpKlas.TryGetValue(KlasaBohatera, out double p) ? p : 0;
        }

        /// <summary>Mnożnik obrażeń zadawanych wrogowi: furia Wojownika i klątwa Nekromanty na wrogu.</summary>
        private double MnoznikObrazenKlasy(Wrog cel)
        {
            double m = _furia > 0 ? 1.5 : 1.0;
            if (cel != null && cel.Klatwa > 0)
            {
                m *= 1.5;
            }
            return m;
        }

        /// <summary>Mnożnik ran odnoszonych przez bohatera: kościany pancerz Nekromanty.</summary>
        private double MnoznikRanKlasy()
        {
            return _koscanyPancerz > 0 ? 0.5 : 1.0;
        }

        /// <summary>Jak szybko wraca wytrzymałość: w furii dwa razy szybciej.</summary>
        private double MnoznikOddechuKlasy()
        {
            return _furia > 0 ? 2.0 : 1.0;
        }

        /// <summary>Czasy trwania efektów klas: furia, pancerz, unieruchomienie, utrata celu i klątwa wrogów.</summary>
        private void KrokKlas(double dt)
        {
            _furia = Math.Max(0, _furia - dt);
            _koscanyPancerz = Math.Max(0, _koscanyPancerz - dt);
            foreach (Wrog g in Wrogowie)
            {
                g.Unieruchomiony = Math.Max(0, g.Unieruchomiony - dt);
                g.TraciCel = Math.Max(0, g.TraciCel - dt);
                g.Klatwa = Math.Max(0, g.Klatwa - dt);
            }
        }

        private IEnumerable<Wrog> ZywiWPromieniu(double promien)
        {
            return Wrogowie.Where(g => g.Stan != StanWroga.Martwy && Dystans(g.X, g.Y, X, Y) <= promien).ToList();
        }

        /// <summary>Bohater patrzy w stronę kursora (kafel pod myszą), jeśli ten jest znany.</summary>
        private void ObrocDoKursora()
        {
            if (_kursor.HasValue)
            {
                double kx = _kursor.Value.X + 0.5 - X, ky = _kursor.Value.Y + 0.5 - Y, d = Math.Sqrt(kx * kx + ky * ky);
                if (d > 0.05)
                {
                    Kierunek = (kx / d, ky / d);
                }
            }
        }

        private void Wystrzel(double kat, double predkosc, double zasieg, double obrazenia)
        {
            double c = Math.Cos(kat), s = Math.Sin(kat);
            double vx = (Kierunek.X * c - Kierunek.Y * s), vy = (Kierunek.X * s + Kierunek.Y * c);
            double d = Math.Max(1e-6, Math.Sqrt(vx * vx + vy * vy));
            vx /= d;
            vy /= d;
            Pociski.Add(new Pocisk
            {
                X = X + vx * 0.6, Y = Y + vy * 0.6, VX = vx * predkosc, VY = vy * predkosc,
                Zycie = zasieg / predkosc, Obrazenia = obrazenia, Bohatera = true,
            });
        }

        /// <summary>Cios specjalny klasy; skutek następuje od razu, a animacja akcji tylko go pokazuje.</summary>
        private void UzyjSpecjalaKlasy(string id)
        {
            ObrocDoKursora();
            switch (id)
            {
                case "furia":
                    _furia = 10.0;
                    Zacznij(AkcjaBohatera.Zaklecie, 0.4);
                    Pisz("Furia! Bijesz mocniej i szybciej łapiesz oddech.");
                    break;
                case "kula_ognia":
                    Wystrzel(0, 12.0, 8.0, 40);
                    Zacznij(AkcjaBohatera.Rzut, 0.4);
                    break;
                case "fala_mrozu":
                    foreach (Wrog g in ZywiWPromieniu(4.0))
                    {
                        ZadajWrogowi(g, 10, false);
                        Oglusz(g, 2.5);
                    }
                    Zdarzenia.Add(new ZdarzenieWalki { X = X, Y = Y, Rodzaj = "okrzyk" });
                    Zacznij(AkcjaBohatera.Zaklecie, 0.5);
                    break;
                case "mignienie":
                    for (int i = 0; i < 20; i++)
                    {
                        Ruch(Kierunek.X * 0.25, Kierunek.Y * 0.25);
                    }
                    _nietykalny = Math.Max(_nietykalny, 0.3);
                    Zacznij(AkcjaBohatera.Zaklecie, 0.3);
                    break;
                case "cios_w_plecy":
                    CiosWPlecy();
                    Zacznij(AkcjaBohatera.Sztych, 0.45);
                    break;
                case "zaslona_dymna":
                    foreach (Wrog g in ZywiWPromieniu(5.0))
                    {
                        g.TraciCel = 3.0;
                        if (g.Stan == StanWroga.Zamach)
                        {
                            g.Stan = StanWroga.Idzie;
                        }
                    }
                    _nietykalny = Math.Max(_nietykalny, 0.5);
                    Zacznij(AkcjaBohatera.Zaklecie, 0.4);
                    break;
                case "grad_nozy":
                    foreach (double kat in new[] { -0.26, 0.0, 0.26 })
                    {
                        Wystrzel(kat, 14.0, 8.4, 18);
                    }
                    Zacznij(AkcjaBohatera.Rzut, 0.4);
                    break;
                case "pnacza":
                    foreach (Wrog g in ZywiWPromieniu(4.0))
                    {
                        g.Unieruchomiony = 3.0;
                    }
                    Zacznij(AkcjaBohatera.Zaklecie, 0.5);
                    break;
                case "leczenie":
                    Hp = Math.Min(MaxHp, Hp + 30);
                    Zacznij(AkcjaBohatera.Zaklecie, 0.5);
                    Pisz("Leczysz się: +30 HP.");
                    break;
                case "wilcza_szarza":
                    Zacznij(AkcjaBohatera.Szarza, 0.45);
                    _nietykalny = Math.Max(_nietykalny, 0.5);
                    break;
                case "wyssanie":
                    Wyssij();
                    Zacznij(AkcjaBohatera.Sztych, 0.45);
                    break;
                case "klatwa":
                    foreach (Wrog g in ZywiWPromieniu(5.0))
                    {
                        g.Klatwa = 6.0;
                    }
                    Zacznij(AkcjaBohatera.Zaklecie, 0.5);
                    break;
                case "koscany_pancerz":
                    _koscanyPancerz = 8.0;
                    Zacznij(AkcjaBohatera.Zaklecie, 0.4);
                    Pisz("Kościany pancerz: rany o połowę mniejsze.");
                    break;
            }
        }

        /// <summary>Najbliższy wróg w przedniej połowie przed bohaterem, w zasięgu ręki.</summary>
        private Wrog WrogPrzedBohaterem(double zasieg)
        {
            Wrog naj = null;
            double najD = double.MaxValue;
            foreach (Wrog g in ZywiWPromieniu(zasieg))
            {
                double dx = g.X - X, dy = g.Y - Y, d = Math.Sqrt(dx * dx + dy * dy);
                double kier = d < 1e-6 ? 1.0 : (dx * Kierunek.X + dy * Kierunek.Y) / d;
                if (kier >= 0.35 && d < najD)
                {
                    naj = g;
                    najD = d;
                }
            }
            return naj;
        }

        /// <summary>Ciężki cios ×2,5 przeciw ogłuszonemu albo odwróconemu plecami; inaczej zwykły ciężki.</summary>
        private void CiosWPlecy()
        {
            Wrog g = WrogPrzedBohaterem(1.85);
            if (g == null)
            {
                return;
            }
            bool odwrocony = g.KierX * Kierunek.X + g.KierY * Kierunek.Y > 0.3;
            bool slaby = g.Stan == StanWroga.Ogluszony || odwrocony;
            ZadajWrogowi(g, slaby ? 42 * 2.5 : 42, true);
            if (slaby)
            {
                Zdarzenia.Add(new ZdarzenieWalki { X = g.X, Y = g.Y, Rodzaj = "riposta" });
            }
        }

        /// <summary>Cios 30, połowa zadanych obrażeń leczy bohatera.</summary>
        private void Wyssij()
        {
            Wrog g = WrogPrzedBohaterem(2.5);
            if (g == null)
            {
                return;
            }
            double przed = g.Hp;
            ZadajWrogowi(g, 30, false);
            double zadane = przed - Math.Max(0, g.Hp);
            Hp = Math.Min(MaxHp, Hp + zadane / 2);
        }
    }
}
