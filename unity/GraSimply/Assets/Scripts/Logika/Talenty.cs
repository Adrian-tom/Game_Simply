using System;
using System.Collections.Generic;
using System.Linq;

namespace GraSimply.Logika
{
    /// <summary>
    /// Drzewko talentów: sześć gałęzi po pięć węzłów (wzór: <c>game/talenty.py</c>). Węzeł wymaga poprzedniego
    /// w tej samej gałęzi, a węzły 3–5 także poziomu postaci. Opisy mówią tylko to, co talent naprawdę robi w Przetrwaniu.
    /// Gałąź Umysł jest zablokowana do etapu rozmów.
    /// </summary>
    public static class Talenty
    {
        /// <summary>Minimalny poziom bohatera dla n-tego węzła gałęzi (1–5).</summary>
        public static readonly Dictionary<int, int> ProgPoziomu = new Dictionary<int, int>
        {
            { 1, 1 }, { 2, 1 }, { 3, 4 }, { 4, 7 }, { 5, 10 },
        };

        /// <summary>Powód blokady gałęzi Umysł (talenty rozmów działają dopiero od etapu rozmów).</summary>
        public const string PowodUmyslu = "działa od etapu rozmów";

        public static readonly (string Id, string Nazwa, (string Klucz, string Nazwa, string Opis)[] Wezly)[] Galezie =
        {
            ("wojaczka", "Wojaczka", new[]
            {
                ("twarda_skora", "Twarda skóra", "Rany −10%."),
                ("kontra", "Kontra", "Riposta ×3,2 zamiast ×2,6."),
                ("zabojca_potworow", "Zabójca potworów", "+20% obrażeń przeciw wojownikom i magom."),
                ("zahartowany_w_boju", "Zahartowany w boju", "Zachwianie po ciosie o połowę krótsze."),
                ("nieustepliwy", "Nieustępliwy", "Raz na dobę w walce zamiast paść zostajesz z 1 HP."),
            }),
            ("przetrwanie", "Przetrwanie", new[]
            {
                ("oszczedny", "Oszczędny", "Głód spada o 25% wolniej."),
                ("tropiciel", "Tropiciel", "Co drugi zbiór daje +1 sztukę."),
                ("hartowany", "Hartowany", "Utrata HP z głodu i zmęczenia o połowę mniejsza."),
                ("polowy_medyk", "Polowy medyk", "Regeneracja HP dwa razy szybsza."),
                ("szosty_zmysl", "Szósty zmysł", "Stojący wróg rusza z 6 kafli zamiast 9."),
            }),
            ("przywodztwo", "Przywództwo", new[]
            {
                ("gospodarz", "Gospodarz", "+10% produkcji całej osady."),
                ("charyzmatyczny_wodz", "Charyzmatyczny wódz", "+10 do docelowego morale osadników."),
                ("strateg", "Strateg", "Strzały wież i ciosy strażników +25%."),
                ("architekt", "Architekt", "Materiały etapów budowy −20% (zaokrąglenie w górę)."),
                ("legenda_osady", "Legenda osady", "Szansa na przybysza +15 punktów procentowych."),
            }),
            ("rzemioslo", "Rzemiosło i alchemia", new[]
            {
                ("zielarz", "Zielarz", "Jedzenie przywraca 30% więcej."),
                ("eksperymentator", "Eksperymentator", "Zlecenia w zakładach o 30% szybciej."),
                ("mistrz_kuzni", "Mistrz kuźni", "Miecz +50% zamiast +35%, zbroja −35% zamiast −25%."),
                ("alchemik", "Alchemik", "30% szans na dodatkową sztukę wyrobu."),
                ("kamien_filozoficzny", "Kamień filozoficzny", "Ciosy specjalne odnawiają się o 30% szybciej."),
            }),
            ("handel", "Handel", new[]
            {
                ("targowanie", "Targowanie", "Ceny handlu o 10% korzystniejsze."),
                ("konwoj", "Konwój", "Ryzyko napadu na karawanę −40%."),
                ("siec_kupcow", "Sieć kupców", "Karawany przywożą o 25% więcej złota."),
                ("lichwiarz", "Lichwiarz", "Dochód z targu +50%."),
                ("ksiaze_kupiecki", "Książę kupiecki", "Ładowność karawan ×2."),
            }),
            ("umysl", "Umysł", new[]
            {
                ("wewnetrzny_glos", "Wewnętrzny głos", "Głosy umiejętności odzywają się częściej (bierne testy +2)."),
                ("drugie_podejscie", "Drugie podejście", "+1 do wszystkich testów w rozmowach."),
                ("czytanie_ludzi", "Czytanie ludzi", "+2 do perswazji, oszustwa i zastraszania."),
                ("gleboka_mysl", "Głęboka myśl", "+1 miejsce w gabinecie myśli, przyswajanie szybsze o połowę."),
                ("epifania", "Epifania", "Raz na rozmowę możesz powtórzyć nieudany test."),
            }),
        };

        /// <summary>Czy gałąź jest zablokowana (na razie tylko Umysł).</summary>
        public static bool GalezZablokowana(string idGalezi)
        {
            return idGalezi == "umysl";
        }

        /// <summary>Gałąź i numer węzła (od 1) dla klucza talentu; null dla nieznanego klucza.</summary>
        public static (string Galaz, int Stopien)? Znajdz(string klucz)
        {
            foreach (var g in Galezie)
            {
                for (int i = 0; i < g.Wezly.Length; i++)
                {
                    if (g.Wezly[i].Klucz == klucz)
                    {
                        return (g.Id, i + 1);
                    }
                }
            }
            return null;
        }

        /// <summary>Nazwa i opis węzła; null dla nieznanego klucza.</summary>
        public static (string Nazwa, string Opis)? Opis(string klucz)
        {
            foreach (var g in Galezie)
            {
                foreach (var w in g.Wezly)
                {
                    if (w.Klucz == klucz)
                    {
                        return (w.Nazwa, w.Opis);
                    }
                }
            }
            return null;
        }
    }
}
