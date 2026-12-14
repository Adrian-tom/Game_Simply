using System;
using System.Collections.Generic;
using System.Linq;

namespace GraSimply.Logika.Wolny
{
    /// <summary>
    /// Pochodzenie bohatera (wspomnienie przy pierwszym ognisku) i cechy zdobywane za wydarzenia.
    /// Dane i opisy z game/pochodzenie.py; przenosimy tylko skutki, które w Przetrwaniu naprawdę działają:
    /// atrybut, biegłość, maks. HP, złoto, surowiec i karma.
    /// </summary>
    public sealed partial class SwiatWolny
    {
        /// <summary>Jeden skutek pochodzenia: typ (atrybut, biegosc, hp, zloto, surowiec, karma), klucz i wartość.</summary>
        public readonly struct SkutekPochodzenia
        {
            public readonly string Typ;
            public readonly string Klucz;
            public readonly int Ile;

            public SkutekPochodzenia(string typ, string klucz, int ile)
            {
                Typ = typ;
                Klucz = klucz;
                Ile = ile;
            }
        }

        private sealed class DanePochodzenia
        {
            public string Nazwa;
            public string Opis;
            public SkutekPochodzenia[] Skutki;
        }

        private static SkutekPochodzenia SkAt(string k, int n) { return new SkutekPochodzenia("atrybut", k, n); }
        private static SkutekPochodzenia SkBieg(string k) { return new SkutekPochodzenia("biegosc", k, 0); }
        private static SkutekPochodzenia SkHp(int n) { return new SkutekPochodzenia("hp", "", n); }
        private static SkutekPochodzenia SkZl(int n) { return new SkutekPochodzenia("zloto", "", n); }
        private static SkutekPochodzenia SkSur(string k, int n) { return new SkutekPochodzenia("surowiec", k, n); }
        private static SkutekPochodzenia SkKar(int n) { return new SkutekPochodzenia("karma", "", n); }

        /// <summary>Kolejność pochodzeń jak w <c>KOLEJNOSC_POCHODZEN</c>.</summary>
        public static readonly string[] KolejnoscPochodzen =
        {
            "zolnierz", "szlachcic", "sierota", "pustelnik", "uczony", "przestepca",
            "rzemieslnik", "lowca", "akolita", "banita", "zeglarz", "artysta",
        };

        private static readonly Dictionary<string, DanePochodzenia> Pochodzenia = new Dictionary<string, DanePochodzenia>
        {
            { "zolnierz", new DanePochodzenia { Nazwa = "Żołnierz", Opis = "Służyłeś w szeregach. Znasz rozkazy, marsz i zapach krwi.",
                Skutki = new[] { SkAt("sila", 1), SkAt("kondycja", 1), SkBieg("zastraszanie"), SkHp(12) } } },
            { "szlachcic", new DanePochodzenia { Nazwa = "Szlachcic", Opis = "Dwór, intrygi i pełna sakiewka. Słowa bywają ostrzejsze od miecza.",
                Skutki = new[] { SkAt("charyzma", 2), SkBieg("perswazja"), SkZl(40) } } },
            { "sierota", new DanePochodzenia { Nazwa = "Sierota uliczna", Opis = "Uliczne zaułki nauczyły cię kraść, kłamać i znikać.",
                Skutki = new[] { SkAt("zrecznosc", 1), SkAt("charyzma", 1), SkBieg("zwinne_palce"), SkZl(15) } } },
            { "pustelnik", new DanePochodzenia { Nazwa = "Pustelnik", Opis = "Lata z dala od ludzi. Słyszysz las lepiej niż plotki.",
                Skutki = new[] { SkAt("madrosc", 2), SkBieg("przetrwanie"), SkSur("ziola", 3) } } },
            { "uczony", new DanePochodzenia { Nazwa = "Uczony", Opis = "Księgi, pergaminy i bezsenne noce. Umysł jest twoją bronią.",
                Skutki = new[] { SkAt("inteligencja", 2), SkBieg("spostrzegawczosc") } } },
            { "przestepca", new DanePochodzenia { Nazwa = "Przestępca", Opis = "Prawo zna cię z imienia — i niekoniecznie z dobrej strony.",
                Skutki = new[] { SkAt("zrecznosc", 1), SkBieg("oszustwo"), SkZl(25), SkKar(-1) } } },
            { "rzemieslnik", new DanePochodzenia { Nazwa = "Rzemieślnik", Opis = "Dłonie twarde od pracy. Znasz wartość surowca i uczciwej roboty.",
                Skutki = new[] { SkAt("kondycja", 1), SkSur("drewno", 3), SkSur("kamien", 2), SkSur("ruda", 1) } } },
            { "lowca", new DanePochodzenia { Nazwa = "Łowca", Opis = "Tropy, sidła i cisza przed strzałem. Dzicz to twój dom.",
                Skutki = new[] { SkAt("madrosc", 1), SkAt("zrecznosc", 1), SkBieg("przetrwanie"), SkSur("skora", 2) } } },
            { "akolita", new DanePochodzenia { Nazwa = "Akolita", Opis = "Służyłeś w świątyni. Wiara — albo nawyk — wciąż cię prowadzi.",
                Skutki = new[] { SkAt("madrosc", 1), SkAt("charyzma", 1), SkKar(2) } } },
            { "banita", new DanePochodzenia { Nazwa = "Banita", Opis = "Wygnany, ale nie złamany. Świat poza prawem hartuje.",
                Skutki = new[] { SkAt("sila", 1), SkBieg("zastraszanie"), SkHp(8) } } },
            { "zeglarz", new DanePochodzenia { Nazwa = "Żeglarz", Opis = "Liny, fale i równowaga na kołyszącym się pokładzie.",
                Skutki = new[] { SkAt("zrecznosc", 2), SkBieg("akrobatyka"), SkZl(20) } } },
            { "artysta", new DanePochodzenia { Nazwa = "Artysta", Opis = "Pieśń, pędzel albo scena. Ludzie otwierają się, gdy ich rozbawisz.",
                Skutki = new[] { SkAt("charyzma", 1), SkBieg("perswazja"), SkZl(20) } } },
        };

        /// <summary>Cecha zdobywana za wydarzenia: kiedy przychodzi (licznik i próg) i co robi.</summary>
        public sealed class OpisCechy
        {
            public string Klucz;
            public string Nazwa;
            public string Opis;
            public string Licznik;   // null = warunek liczony osobno (opiekun)
            public int Prog;
            public string Warunek;
        }

        public static readonly OpisCechy[] CechyZdarzen =
        {
            new OpisCechy { Klucz = "zabojca", Nazwa = "Zabójca", Opis = "obrażenia zadawane wrogom +10%", Licznik = "zabici", Prog = 50, Warunek = "50 zabitych wrogów" },
            new OpisCechy { Klucz = "twardziel", Nazwa = "Twardziel", Opis = "maks. HP +18", Licznik = "noce_z_rzedu", Prog = 5, Warunek = "5 przeżytych nocy bez śmierci" },
            new OpisCechy { Klucz = "niezlomny", Nazwa = "Niezłomny", Opis = "rany odnoszone przez bohatera −10%", Licznik = "smierci", Prog = 10, Warunek = "10 śmierci" },
            new OpisCechy { Klucz = "zbieracz", Nazwa = "Zbieracz", Opis = "co piąty zbiór daje +1 sztukę", Licznik = "zbiory", Prog = 200, Warunek = "200 zbiorów" },
            new OpisCechy { Klucz = "budowniczy", Nazwa = "Budowniczy", Opis = "praca bohatera przy budowie +15%", Licznik = "budowle", Prog = 10, Warunek = "10 ukończonych budowli" },
            new OpisCechy { Klucz = "kupiec", Nazwa = "Kupiec", Opis = "ceny handlu o 5% korzystniejsze", Licznik = "karawany", Prog = 5, Warunek = "5 karawan, które wróciły" },
            new OpisCechy { Klucz = "opiekun", Nazwa = "Opiekun", Opis = "morale osadników +5 docelowo", Licznik = null, Prog = 8, Warunek = "8 osadników naraz" },
            new OpisCechy { Klucz = "nocny_marek", Nazwa = "Nocny marek", Opis = "wytrzymałość nocą wraca o 25% szybciej", Licznik = "noce", Prog = 10, Warunek = "10 przeżytych nocy" },
        };

        /// <summary>Liczniki zdarzeń (zabici, zbiory, noce itd.), zapisywane w liniach <c>licznik klucz wartość</c>.</summary>
        public readonly Dictionary<string, int> LicznikiZdarzen = new Dictionary<string, int>();

        /// <summary>Trzy pochodzenia do wyboru po pierwszym ognisku; pusta, gdy nie ma czego wybierać.</summary>
        public readonly List<string> WspomnieniaDoWyboru = new List<string>();

        public int LicznikZdarzen(string klucz)
        {
            return LicznikiZdarzen.TryGetValue(klucz, out int v) ? v : 0;
        }

        /// <summary>Nazwa pochodzenia do pokazania graczowi; nieznany klucz wraca bez zmian.</summary>
        public static string NazwaPochodzenia(string klucz)
        {
            return klucz != null && Pochodzenia.TryGetValue(klucz, out DanePochodzenia d) ? d.Nazwa : klucz;
        }

        /// <summary>Nazwa, opis i skutki pochodzenia (tylko te, które działają w tej grze).</summary>
        public static string OpisPochodzenia(string klucz)
        {
            if (klucz == null || !Pochodzenia.TryGetValue(klucz, out DanePochodzenia d))
            {
                return "";
            }
            return $"{d.Nazwa}. {d.Opis} Skutki: {OpisSkutkow(klucz)}.";
        }

        /// <summary>Same skutki pochodzenia, po przecinku (np. „+1 Siła, +12 maks. HP”); do krótkiego wiersza w panelu postaci.</summary>
        public static string OpisSkutkow(string klucz)
        {
            if (klucz == null || !Pochodzenia.TryGetValue(klucz, out DanePochodzenia d))
            {
                return "";
            }
            var skutki = new List<string>();
            foreach (SkutekPochodzenia s in d.Skutki)
            {
                switch (s.Typ)
                {
                    case "atrybut": skutki.Add($"+{s.Ile} {Logika.Atrybuty.Opisy[s.Klucz].Nazwa}"); break;
                    case "biegosc": skutki.Add($"biegłość: {s.Klucz.Replace('_', ' ')}"); break;
                    case "hp": skutki.Add($"+{s.Ile} maks. HP"); break;
                    case "zloto": skutki.Add($"+{s.Ile} zł"); break;
                    case "surowiec": skutki.Add($"+{s.Ile} {NazwaSurowca(s.Klucz)}"); break;
                    case "karma": skutki.Add($"karma {(s.Ile >= 0 ? "+" : "−")}{Math.Abs(s.Ile)}"); break;
                }
            }
            return string.Join(", ", skutki);
        }

        /// <summary>Wybór pochodzenia z listy wspomnień; true, gdy przyjęty. Nakłada skutki i czyści listę.</summary>
        public bool WybierzPochodzenie(string klucz)
        {
            if (klucz == null || !WspomnieniaDoWyboru.Contains(klucz) || !Pochodzenia.TryGetValue(klucz, out DanePochodzenia d))
            {
                return false;
            }
            Gracz g = Obozowisko;
            foreach (SkutekPochodzenia s in d.Skutki)
            {
                switch (s.Typ)
                {
                    case "atrybut":
                        g.Atrybuty[s.Klucz] = Math.Min(Logika.Atrybuty.MaxAtrybut, Atr(s.Klucz) + s.Ile);
                        break;
                    case "biegosc":
                        g.BiegleSkille = g.BiegleSkille ?? new List<string>();
                        if (!g.BiegleSkille.Contains(s.Klucz))
                        {
                            g.BiegleSkille.Add(s.Klucz);
                        }
                        break;
                    case "zloto":
                        g.Zloto += s.Ile;
                        break;
                    case "surowiec":
                        g.Surowce[s.Klucz] = g.Surowce.Wez(s.Klucz) + s.Ile;
                        break;
                    case "karma":
                        g.Karma += s.Ile;
                        break;
                }
            }
            g.Pochodzenie = klucz;
            // Premia HP z pochodzenia podnosi maksimum, więc bohater dostaje ją od razu także do obecnego HP.
            int premiaHp = d.Skutki.Where(s => s.Typ == "hp").Sum(s => s.Ile);
            Hp = Math.Min(MaxHp, Hp + premiaHp);
            WspomnieniaDoWyboru.Clear();
            PotrzebnyZapis = true;
            Pisz($"Wspominasz, skąd pochodzisz: {d.Nazwa}.");
            return true;
        }

        /// <summary>Pierwsze ognisko: raz na grę losuje trzy różne pochodzenia do wyboru.</summary>
        private void PierwszeOgnisko()
        {
            if (LicznikZdarzen("wspomnienie") > 0)
            {
                return;
            }
            LicznikiZdarzen["wspomnienie"] = 1;
            var pula = KolejnoscPochodzen.ToList();
            for (int i = 0; i < 3; i++)
            {
                int j = _rng.Zakres(i, pula.Count);
                (pula[i], pula[j]) = (pula[j], pula[i]);
                WspomnieniaDoWyboru.Add(pula[i]);
            }
            Pisz("Przy ognisku wracają wspomnienia. Skąd pochodzisz? Wybierz jedno z trzech.");
        }

        // ------------------------------------------------------------------ //
        //  Cechy z wydarzeń                                                    //
        // ------------------------------------------------------------------ //

        /// <summary>Zwiększa licznik wydarzenia i sprawdza, czy bohater zdobywa cechę.</summary>
        public void ZdarzenieCechy(string licznik, int ile = 1)
        {
            LicznikiZdarzen[licznik] = LicznikZdarzen(licznik) + ile;
            SprawdzCechy();
        }

        /// <summary>Nadaje każdą cechę, której próg osiągnięto; każda tylko raz.</summary>
        public void SprawdzCechy()
        {
            foreach (OpisCechy c in CechyZdarzen)
            {
                if (Obozowisko.Cechy.Contains(c.Klucz))
                {
                    continue;
                }
                int stan = c.Licznik != null ? LicznikZdarzen(c.Licznik) : Osada.Osadnicy(Obozowisko).Count;
                if (stan >= c.Prog)
                {
                    Obozowisko.Cechy.Add(c.Klucz);
                    PotrzebnyZapis = true;
                    Pisz($"Zdobywasz cechę: {c.Nazwa} ({c.Opis}).");
                }
            }
        }

        private bool MaCeche(string cecha)
        {
            return Obozowisko.Cechy.Contains(cecha);
        }

        /// <summary>Zgon bohatera: liczy się do niezłomnego i przerywa serię nocy twardziela.</summary>
        private void ZgonCech()
        {
            LicznikiZdarzen["noce_z_rzedu"] = 0;
            LicznikiZdarzen["zgon_nocy"] = CzyNoc ? 1 : 0;
            ZdarzenieCechy("smierci");
        }

        /// <summary>Świt: przeżyta noc (bez śmierci) liczy się do twardziela i nocnego marka.</summary>
        private void NocPrzezyta()
        {
            if (LicznikZdarzen("zgon_nocy") > 0)
            {
                LicznikiZdarzen["zgon_nocy"] = 0;
                SprawdzCechy();
                return;
            }
            LicznikiZdarzen["noce_z_rzedu"] = LicznikZdarzen("noce_z_rzedu") + 1;
            ZdarzenieCechy("noce");
        }

        /// <summary>Ukończona budowa (poza palisadą): liczy się do budowniczego; gotowe ognisko budzi wspomnienie.</summary>
        private void BudowlaGotowa(string klucz)
        {
            if (klucz == "ognisko")
            {
                PierwszeOgnisko();
            }
            if (klucz != "palisada")
            {
                ZdarzenieCechy("budowle");
            }
        }

        /// <summary>Jeden zbiór: liczy się do zbieracza, a z cechą co piąty daje +1 sztukę pierwszego plonu.</summary>
        public void ZbiorCech(OpisZbioru opis)
        {
            ZdarzenieCechy("zbiory");
            if (MaCeche("zbieracz") && LicznikZdarzen("zbiory") % 5 == 0)
            {
                string plon = opis.Plon.First().Key;
                Dodaj(plon, 1);
                Pisz($"Zbieracz: dodatkowa sztuka ({Nazwa(plon)}).");
            }
        }

        /// <summary>Mnożnik cen handlu: kupiec dostaje o 5% więcej za sprzedaż i płaci o 5% mniej przy zakupie.</summary>
        public double MnoznikCenKupca(bool kupno)
        {
            return !MaCeche("kupiec") ? 1.0 : kupno ? 0.95 : 1.05;
        }

        /// <summary>Mnożnik pracy bohatera przy budowie.</summary>
        public double MnoznikPracyBohatera()
        {
            return MaCeche("budowniczy") ? 1.15 : 1.0;
        }

        /// <summary>Mnożnik odzyskiwania wytrzymałości w spoczynku: nocny marek nocą wraca szybciej.</summary>
        public double MnoznikOdpoczynkuCech()
        {
            return MaCeche("nocny_marek") && CzyNoc ? 1.25 : 1.0;
        }

        /// <summary>Premia do maks. HP wynikająca z pochodzenia i cech.</summary>
        private double PremiaHpPochodzeniaICech()
        {
            double premia = MaCeche("twardziel") ? 18 : 0;
            string klucz = Obozowisko.Pochodzenie;
            if (klucz != null && Pochodzenia.TryGetValue(klucz, out DanePochodzenia d))
            {
                premia += d.Skutki.Where(s => s.Typ == "hp").Sum(s => s.Ile);
            }
            return premia;
        }

        /// <summary>Mnożnik obrażeń zadawanych wrogowi wynikający z cech.</summary>
        private double MnoznikObrazenCech()
        {
            return MaCeche("zabojca") ? 1.1 : 1.0;
        }

        /// <summary>Mnożnik ran odnoszonych przez bohatera wynikający z cech.</summary>
        private double MnoznikRanCech()
        {
            return MaCeche("niezlomny") ? 0.9 : 1.0;
        }
    }
}
