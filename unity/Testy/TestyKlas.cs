using System.Linq;
using System.Reflection;
using GraSimply.Logika.Wolny;

namespace GraSimply.Testy
{
    /// <summary>Klasy bohatera Przetrwania: wybór od 3. poziomu i ciosy specjalne każdej klasy.</summary>
    public static class TestyKlas
    {
        public static void Uruchom()
        {
            Harness.Grupa("Klasy bohatera: wybór");
            Wybor();
            Polecana();
            Tabela();
            Harness.Grupa("Klasy bohatera: ciosy specjalne");
            Wojownik();
            Mag();
            Lotrzyk();
            Druid();
            Nekromanta();
            Zapis();
        }

        private static void Rowne(string opis, double oczekiwane, double otrzymane, double tolerancja = 1e-6)
        {
            Harness.BliskoSiebie(opis, oczekiwane, otrzymane, tolerancja);
        }

        private static void Rowne<T>(string opis, T oczekiwane, T otrzymane)
        {
            Harness.Rowne(opis, oczekiwane, otrzymane);
        }

        private static SwiatWolny Swiat()
        {
            var s = new SwiatWolny(42) { WalkaWlaczona = true, Godzina = 8.0 };
            s.Kierunek = (1.0, 0.0);
            return s;
        }

        /// <summary>Noc, bohater z wybraną klasą i pusta okolica.</summary>
        private static SwiatWolny Noc(string klasa)
        {
            SwiatWolny s = Swiat();
            s.DodajDoswiadczenie(250, "test");
            Harness.Sprawdz($"wybór klasy {klasa} przyjęty", s.WybierzKlase(klasa));
            s.Godzina = 22.0;
            s.Aktualizuj(0.02, default);
            s.Wrogowie.Clear();
            return s;
        }

        private static Wrog Dodaj(SwiatWolny s, double dx, double dy = 0.0, TypWroga t = TypWroga.Wojownik)
        {
            var g = new Wrog { Typ = t, X = s.X + dx, Y = s.Y + dy, Hp = 1000, MaxHp = 1000, Nocny = true };
            s.Wrogowie.Add(g);
            return g;
        }

        private static void Czekaj(SwiatWolny s, double sekund)
        {
            for (double t = 0; t < sekund; t += 0.02)
            {
                s.Aktualizuj(0.02, default);
            }
        }

        private static void Uzyj(SwiatWolny s, string id, (int X, int Y)? kursor = null)
        {
            s.Aktualizuj(0.02, new Wejscie { Klik = "s:" + id, Kursor = kursor });
        }

        private static object Prywatna(SwiatWolny s, string nazwa, params object[] argumenty)
        {
            return typeof(SwiatWolny).GetMethod(nazwa, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(s, argumenty);
        }

        private static void Wybor()
        {
            SwiatWolny s = Swiat();
            Harness.Sprawdz("przed 3. poziomem klasa jest odrzucona", !s.WybierzKlase("Mag"));
            Harness.Sprawdz("powód podaje 3. poziom", (s.PowodKlasy("Mag") ?? "").Contains("3."));
            Harness.Sprawdz("klasa wciąż pusta", s.KlasaBohatera == null);

            s.DodajDoswiadczenie(250, "test");
            Harness.Sprawdz("nieznana klasa odrzucona", !s.WybierzKlase("Rycerz") && s.PowodKlasy("Rycerz") != null);
            Harness.Sprawdz("Wędrowiec nie jest klasą do wyboru", !s.WybierzKlase("Wędrowiec"));
            Harness.Sprawdz("na 3. poziomie można wybrać", s.PowodKlasy("Mag") == null);
            Harness.Sprawdz("wybór Maga przyjęty", s.WybierzKlase("Mag"));
            Rowne("klasa zapisana", "Mag", s.KlasaBohatera);
            Harness.Sprawdz("drugi wybór odrzucony", !s.WybierzKlase("Wojownik"));
            Rowne("klasa po drugim wyborze bez zmian", "Mag", s.KlasaBohatera);
            Harness.Sprawdz("powód drugiego wyboru", s.PowodKlasy("Wojownik") != null);
        }

        private static void Polecana()
        {
            var dane = new[]
            {
                ("sila", "Wojownik"), ("kondycja", "Wojownik"), ("zrecznosc", "Lotrzyk"),
                ("madrosc", "Druid"), ("inteligencja", "Mag"), ("charyzma", "Nekromanta"),
            };
            foreach ((string atr, string klasa) in dane)
            {
                SwiatWolny s = Swiat();
                s.Obozowisko.Atrybuty[atr] = 15;
                Rowne($"najwyższy {atr} poleca {klasa}", klasa, s.PolecanaKlasa());
            }
            SwiatWolny r = Swiat();
            r.Obozowisko.Atrybuty["madrosc"] = 14;
            r.Obozowisko.Atrybuty["zrecznosc"] = 14;
            Rowne("remis wygrywa wcześniejszy atrybut", "Lotrzyk", r.PolecanaKlasa());
            Rowne("same dziesiątki: Wojownik (siła pierwsza)", "Wojownik", Swiat().PolecanaKlasa());
        }

        private static void Tabela()
        {
            SwiatWolny s = Swiat();
            Rowne("Wędrowiec: trzy ciosy", 3, s.SpecjalneTeraz.Count);
            Rowne("Wędrowiec Q", "wir", s.SpecjalneTeraz[0].Id);
            Rowne("Wędrowiec C", "szarza", s.SpecjalneTeraz[1].Id);
            Rowne("Wędrowiec V", "okrzyk", s.SpecjalneTeraz[2].Id);
            Rowne("Wędrowiec: maks. HP 100", 100.0, s.MaxHp);

            var oczekiwane = new[]
            {
                ("Wojownik", 120.0, "wir", "szarza", "furia"),
                ("Mag", 85.0, "kula_ognia", "fala_mrozu", "mignienie"),
                ("Lotrzyk", 100.0, "cios_w_plecy", "zaslona_dymna", "grad_nozy"),
                ("Druid", 100.0, "pnacza", "leczenie", "wilcza_szarza"),
                ("Nekromanta", 90.0, "wyssanie", "klatwa", "koscany_pancerz"),
            };
            foreach ((string klasa, double hp, string q, string c, string v) in oczekiwane)
            {
                SwiatWolny k = Swiat();
                k.DodajDoswiadczenie(250, "test");
                k.WybierzKlase(klasa);
                var t = k.SpecjalneTeraz;
                Rowne($"{klasa}: Q", q, t[0].Id);
                Rowne($"{klasa}: C", c, t[1].Id);
                Rowne($"{klasa}: V", v, t[2].Id);
                Harness.Sprawdz($"{klasa}: klawisze Q C V", t[0].Klawisz == "Q" && t[1].Klawisz == "C" && t[2].Klawisz == "V");
                // Atrybuty 10, 3. poziom: 100 + 5 * 2 = 110 przed premią klasy.
                Rowne($"{klasa}: maks. HP", hp + 10.0, k.MaxHp);
                Harness.Sprawdz($"{klasa}: HP nie ponad maks.", k.Hp <= k.MaxHp);
            }
            SwiatWolny l = Swiat();
            l.DodajDoswiadczenie(250, "test");
            l.WybierzKlase("Lotrzyk");
            var czasy = l.SpecjalneTeraz.Select(x => x.Czas).ToArray();
            Harness.Sprawdz("Lotrzyk: czasy odnowienia 8, 14, 10", czasy[0] == 8 && czasy[1] == 14 && czasy[2] == 10);
        }

        private static void Wojownik()
        {
            SwiatWolny s = Noc("Wojownik");
            Wrog g = Dodaj(s, 2.0);
            double przed = s.MnoznikObrazen(g);
            Uzyj(s, "furia");
            Rowne("furia podnosi obrażenia o 50%", przed * 1.5, s.MnoznikObrazen(g));
            Harness.Sprawdz("furia ma odnowienie", s.Odnowienie["furia"] > 15.9);
            Czekaj(s, 10.5);
            Rowne("po 10 s furia gaśnie", przed, s.MnoznikObrazen(g));

            // Wytrzymałość wraca dwa razy szybciej.
            SwiatWolny a = Noc("Wojownik"), b = Noc("Wojownik");
            Uzyj(a, "furia");
            Czekaj(a, 0.6);
            Czekaj(b, 0.6);
            a.Wytrzymalosc = 0;
            b.Wytrzymalosc = 0;
            for (int i = 0; i < 50; i++)
            {
                a.Aktualizuj(0.02, default);
                b.Aktualizuj(0.02, default);
            }
            Harness.Sprawdz("w furii wytrzymałość wraca 2× szybciej", a.Wytrzymalosc > b.Wytrzymalosc * 1.9);
        }

        private static void Mag()
        {
            SwiatWolny s = Noc("Mag");
            Wrog g = Dodaj(s, 5.0);
            Uzyj(s, "kula_ognia");
            Rowne("kula ognia tworzy pocisk", 1, s.Pociski.Count);
            Harness.Sprawdz("pocisk bohatera nie rani bohatera", s.Pociski[0].Bohatera);
            double hp = s.Hp;
            Czekaj(s, 1.0);
            Rowne("kula ognia zadaje 40", 1000 - 40 * s.MnoznikObrazen(g), g.Hp);
            Rowne("pocisk znika po trafieniu", 0, s.Pociski.Count);
            Rowne("własna kula nie rani maga", hp, s.Hp);

            s = Noc("Mag");
            Wrog daleko = Dodaj(s, 12.0);
            Uzyj(s, "kula_ognia");
            Czekaj(s, 2.0);
            Rowne("poza zasięgiem 8 kula nie dolatuje", 1000.0, daleko.Hp);

            s = Noc("Mag");
            Wrog bliski = Dodaj(s, 3.0), dalszy = Dodaj(s, 9.0);
            Uzyj(s, "fala_mrozu");
            Rowne("fala mrozu: 10 obrażeń", 1000 - 10 * s.MnoznikObrazen(bliski), bliski.Hp);
            Harness.Sprawdz("fala mrozu ogłusza w promieniu 4", bliski.Stan == StanWroga.Ogluszony && bliski.Timer > 2.0);
            Rowne("poza promieniem nic się nie dzieje", 1000.0, dalszy.Hp);

            s = Noc("Mag");
            double x = s.X, y = s.Y;
            Uzyj(s, "mignienie", ((int)x + 20, (int)y));
            double d = System.Math.Sqrt((s.X - x) * (s.X - x) + (s.Y - y) * (s.Y - y));
            Harness.Sprawdz($"mignięcie przenosi o 5 kafli ({d:0.00})", System.Math.Abs(d - 5.0) < 0.3);
            Harness.Sprawdz("mignięcie daje chwilę nietykalności", s.Nietykalny);
            Czekaj(s, 0.5);
            Harness.Sprawdz("nietykalność mija", !s.Nietykalny);
        }

        private static void Lotrzyk()
        {
            SwiatWolny s = Noc("Lotrzyk");
            Wrog zwykly = Dodaj(s, 1.2);
            zwykly.KierX = -1;     // patrzy na bohatera
            Uzyj(s, "cios_w_plecy");
            double zwykle = 1000 - zwykly.Hp;

            s = Noc("Lotrzyk");
            Wrog odwrocony = Dodaj(s, 1.2);
            odwrocony.KierX = 1;   // odwrócony plecami
            Uzyj(s, "cios_w_plecy");
            Rowne("cios w plecy ×2,5 przeciw odwróconemu", zwykle * 2.5, 1000 - odwrocony.Hp);

            s = Noc("Lotrzyk");
            Wrog ogluszony = Dodaj(s, 1.2);
            ogluszony.KierX = -1;
            ogluszony.Stan = StanWroga.Ogluszony;
            ogluszony.Timer = 3;
            Uzyj(s, "cios_w_plecy");
            Rowne("cios w plecy ×2,5 przeciw ogłuszonemu", zwykle * 2.5, 1000 - ogluszony.Hp);

            s = Noc("Lotrzyk");
            Wrog bliski = Dodaj(s, 3.0), daleko = Dodaj(s, 8.0);
            bliski.Stan = StanWroga.Zamach;
            bliski.Timer = 0.5;
            Uzyj(s, "zaslona_dymna");
            Harness.Sprawdz("zasłona dymna: wróg w promieniu 5 traci cel", bliski.Stan != StanWroga.Zamach);
            Harness.Sprawdz("zasłona dymna daje nietykalność", s.Nietykalny);
            double bx = bliski.X, dx = daleko.X;
            Czekaj(s, 1.0);
            Rowne("wróg bez celu stoi", bx, bliski.X);
            Harness.Sprawdz("wróg poza promieniem idzie dalej", daleko.X < dx - 0.5);
            Czekaj(s, 3.0);
            Harness.Sprawdz("po 3 s wróg znów idzie", bliski.X < bx - 0.5);

            s = Noc("Lotrzyk");
            Wrog cel = Dodaj(s, 4.0);
            Uzyj(s, "grad_nozy");
            Rowne("grad noży: 3 pociski", 3, s.Pociski.Count);
            Harness.Sprawdz("wachlarz: różne kierunki", s.Pociski.Select(p => p.VY).Distinct().Count() == 3);
            Czekaj(s, 1.0);
            Rowne("środkowy nóż zadaje 18", 1000 - 18 * s.MnoznikObrazen(cel), cel.Hp);
        }

        private static void Druid()
        {
            SwiatWolny s = Noc("Druid");
            Wrog bliski = Dodaj(s, 3.0), daleko = Dodaj(s, 9.0);
            Uzyj(s, "pnacza");
            double bx = bliski.X, dx = daleko.X;
            Czekaj(s, 2.0);
            Rowne("pnącza unieruchamiają wroga w promieniu 4", bx, bliski.X);
            Harness.Sprawdz("wróg poza promieniem idzie", daleko.X < dx - 0.5);
            Czekaj(s, 1.5);
            Harness.Sprawdz("po 3 s pnącza puszczają", bliski.X < bx - 0.1);

            s = Noc("Druid");
            s.Hp = 50;
            Uzyj(s, "leczenie");
            Rowne("leczenie dodaje 30 HP", 80.0, s.Hp, 0.05);
            s = Noc("Druid");
            s.Hp = s.MaxHp - 10;
            s.Odnowienie.Clear();
            Uzyj(s, "leczenie");
            Rowne("leczenie nie przekracza maks. HP", s.MaxHp, s.Hp);

            SwiatWolny a = Noc("Druid"), b = Noc("Druid");
            Uzyj(a, "wilcza_szarza");
            Uzyj(b, "wilcza_szarza");
            double ax = a.X, bx2 = b.X;
            Czekaj(a, 0.6);
            Harness.Sprawdz("wilcza szarza niesie dalej niż 4 kafle", a.X - ax > 4.0);

            SwiatWolny zwykla = Swiat();
            zwykla.Godzina = 22.0;
            zwykla.Aktualizuj(0.02, default);
            zwykla.Wrogowie.Clear();
            double zx = zwykla.X;
            zwykla.Aktualizuj(0.02, new Wejscie { Klik = "s:szarza" });
            Czekaj(zwykla, 0.6);
            Rowne("wilcza szarza jest o połowę dłuższa", (zwykla.X - zx) * 1.5, a.X - ax, 0.6);
        }

        private static void Nekromanta()
        {
            SwiatWolny s = Noc("Nekromanta");
            Wrog g = Dodaj(s, 1.5);
            s.Hp = 50;
            Uzyj(s, "wyssanie");
            double zadane = 1000 - g.Hp;
            Rowne("wyssanie: cios 30", 30 * s.MnoznikObrazen(g), zadane);
            Rowne("wyssanie leczy połowę zadanych", 50 + zadane / 2, s.Hp, 0.05);

            s = Noc("Nekromanta");
            Wrog bliski = Dodaj(s, 4.0), daleko = Dodaj(s, 8.0);
            double przed = s.MnoznikObrazen(bliski);
            Uzyj(s, "klatwa");
            Rowne("klątwa: +50% obrażeń na wroga", przed * 1.5, s.MnoznikObrazen(bliski));
            Rowne("poza promieniem 5 bez klątwy", przed, s.MnoznikObrazen(daleko));
            Czekaj(s, 6.5);
            Rowne("klątwa mija po 6 s", przed, s.MnoznikObrazen(bliski));

            s = Noc("Nekromanta");
            double ranaBez = s.MnoznikRan();
            Rowne("bez pancerza rany pełne", 1.0, ranaBez);
            Uzyj(s, "koscany_pancerz");
            Rowne("kościany pancerz połowi rany", 0.5, s.MnoznikRan());
            s.Hp = 100;
            Prywatna(s, "ZadajBohaterowi", 20.0, s.X + 3, s.Y + 3);
            Rowne("rana 20 kosztuje 10 HP", 90.0, s.Hp);
            Czekaj(s, 8.5);
            Rowne("pancerz mija po 8 s", 1.0, s.MnoznikRan());
        }

        private static void Zapis()
        {
            SwiatWolny s = Swiat();
            s.DodajDoswiadczenie(250, "test");
            s.WybierzKlase("Druid");
            SwiatWolny w = SwiatWolny.ZZapisu(s.DoZapisu());
            Rowne("klasa po wczytaniu", "Druid", w.KlasaBohatera);
            Rowne("ciosy klasy po wczytaniu", "pnacza", w.SpecjalneTeraz[0].Id);
            Harness.Sprawdz("klasy nie da się wybrać drugi raz po wczytaniu", !w.WybierzKlase("Mag"));
        }
    }
}
