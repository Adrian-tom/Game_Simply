using System;
using System.IO;
using System.Text;
using System.Text.Json;
using GraSimply.Grafika;

namespace GraSimply.Testy
{
    /// <summary>
    /// Punkt wejścia testów portu. Czyta wzorce z <c>unity/Testy/wzorce</c>
    /// (zrzucone przez <c>unity/narzedzia/wzorce.py</c>) i porównuje je
    /// z wynikami C#. Kod wyjścia 0 = wszystko zgodne.
    /// </summary>
    public static class Program
    {
        public static int Main(string[] argumenty)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Testy zgodności z Pythonem mówią o stylu klasycznym — przypinamy
            // go jawnie, żeby zmiana domyślnego stylu gry ich nie przestawiła.
            Styl.Aktywny = Styl.Klasyczny;

            if (argumenty.Length >= 1 && argumenty[0] == "--podglad")
            {
                string cel = argumenty.Length >= 2 ? argumenty[1] : "podglad";
                if (argumenty.Length >= 3)
                {
                    Styl.Aktywny = argumenty[2] == "mroczny" ? Styl.Mroczny
                                 : argumenty[2] == "hybrydowy" ? Styl.Hybrydowy
                                 : Styl.Klasyczny;
                }
                Console.WriteLine($"Renderuję klatki podglądu ({Styl.Aktywny.Nazwa}) do {cel}…");
                return Podglad.Zapisz(cel);
            }

            if (argumenty.Length >= 2 && argumenty[0] == "--wolny")
            {
                return PodgladWolny.Zapisz(argumenty[1]);
            }

            if (argumenty.Length >= 2 && argumenty[0] == "--zapis-miasta")
            {
                return TestyTrybuMiasta.ZapisStartowy(argumenty[1], argumenty.Length >= 3 ? int.Parse(argumenty[2]) : 0);
            }

            if (argumenty.Length >= 1 && argumenty[0] == "--przebieg")
            {
                return SymulacjaWolna.Przebieg(long.Parse(argumenty[1]), int.Parse(argumenty[2]), int.Parse(argumenty[3]));
            }

            if (argumenty.Length >= 1 && argumenty[0] == "--symulacja")
            {
                int swiatow = argumenty.Length >= 2 ? int.Parse(argumenty[1]) : 30;
                int dni = argumenty.Length >= 3 ? int.Parse(argumenty[2]) : 4;
                return SymulacjaWolna.Raport(swiatow, dni);
            }

            string katalog = KatalogWzorcow(argumenty);
            Console.WriteLine($"Wzorce: {katalog}");

            TestyLosowania.Uruchom(Wczytaj(katalog, "losowanie.json"));
            TestyMapy.Uruchom(Wczytaj(katalog, "mapa.json"));
            TestyPostaci.Uruchom(Wczytaj(katalog, "postac.json"));
            TestyWalki.Uruchom(Wczytaj(katalog, "wrogowie.json"));
            TestyRuchu.Uruchom(Wczytaj(katalog, "ruch.json"));
            TestyOsady.Uruchom(Wczytaj(katalog, "osada.json"));
            TestyChodzenia.Uruchom();
            TestyWolnego.Uruchom();
            TestyOsadyWolnej.Uruchom();
            TestyKafelkowWolnych.Uruchom();
            TestyGrafiki3D.Uruchom();
            TestyWalkiWolnej.Uruchom();
            TestyObronyZapisu.Uruchom();
            TestyLudziWolnych.Uruchom();
            TestyRzemiosla.Uruchom();
            TestyCelow.Uruchom();
            TestyMiasta.Uruchom();
            TestyTrybuMiasta.Uruchom();
            TestyGospodarki.Uruchom();
            TestyKonsoli.Uruchom();
            TestyEksploracji.Uruchom();
            TestyInterfejsu.Uruchom();
            TestyHybrydy.Uruchom();
            TestyPostaciWolnej.Uruchom();
            TestyTalentow.Uruchom();
            TestyKlas.Uruchom();
            TestyPochodzenia.Uruchom();
            TestyPaneluPostaci.Uruchom();
            TestyPoprawek.Uruchom();

            string piksele = Path.Combine(katalog, "piksele.json");
            if (File.Exists(piksele))
            {
                TestyGrafiki.Uruchom(Wczytaj(katalog, "piksele.json"),
                                     Wczytaj(katalog, "kafle.json"),
                                     Wczytaj(katalog, "sprite.json"));
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("(pominięto testy grafiki — brak wzorców, " +
                                  "uruchom wzorce.py z zainstalowanym pygame)");
            }

            return Harness.Podsumuj();
        }

        private static string KatalogWzorcow(string[] argumenty)
        {
            if (argumenty.Length > 0)
            {
                return argumenty[0];
            }
            // Z katalogu bin/... wracamy do źródeł projektu testowego.
            var katalog = new DirectoryInfo(AppContext.BaseDirectory);
            while (katalog != null)
            {
                string kandydat = Path.Combine(katalog.FullName, "wzorce");
                if (Directory.Exists(kandydat))
                {
                    return kandydat;
                }
                katalog = katalog.Parent;
            }
            throw new DirectoryNotFoundException(
                "Nie znalazłem katalogu wzorce/. Uruchom unity/narzedzia/wzorce.py " +
                "albo podaj ścieżkę jako argument.");
        }

        private static JsonElement Wczytaj(string katalog, string nazwa)
        {
            string sciezka = Path.Combine(katalog, nazwa);
            using var strumien = File.OpenRead(sciezka);
            using JsonDocument dokument = JsonDocument.Parse(strumien);
            return dokument.RootElement.Clone();
        }
    }
}
