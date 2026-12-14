using System.Linq;
using System.Reflection;
using GraSimply.Logika;
using GraSimply.Logika.Wolny;

namespace GraSimply.Testy
{
    /// <summary>Bohater Przetrwania: doświadczenie, atrybuty od używania, maks. HP, mnożniki, pasek stanu i zapis.</summary>
    public static class TestyPostaciWolnej
    {
        public static void Uruchom()
        {
            Harness.Grupa("Postać Przetrwania: fundament");
            Doswiadczenie();
            Atrybuty();
            MaxHp();
            Obrazenia();
            PasekStanu();
            Zapis();
        }

        private static SwiatWolny Swiat()
        {
            return new SwiatWolny(42) { WalkaWlaczona = true, Godzina = 8.0 };
        }

        private static object Prywatna(SwiatWolny s, string nazwa, params object[] argumenty)
        {
            MethodInfo m = typeof(SwiatWolny).GetMethod(nazwa, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            return m.Invoke(s, argumenty);
        }

        private static void Doswiadczenie()
        {
            SwiatWolny s = Swiat();
            Harness.Rowne("start: 1. poziom", 1, s.PoziomBohatera);
            Harness.Sprawdz("start: bez klasy", s.KlasaBohatera == null);
            for (int i = 0; i < 5; i++)
            {
                s.DodajDoswiadczenie(5, "test");
            }
            Harness.Rowne("5 razy po 5 daje 25 XP", 25, s.Obozowisko.Exp);
            Harness.Rowne("25 XP to wciąż 1. poziom", 1, s.PoziomBohatera);

            s.DodajDoswiadczenie(225, "test");
            Harness.Rowne("250 XP daje 3. poziom", 3, s.PoziomBohatera);
            Harness.Rowne("dwa awanse dają 2 punkty talentu", 2, s.Obozowisko.PunktyTalentow);
            Harness.Sprawdz("awans trafia do dziennika", s.Dziennik.Any(d => d.Contains("poziom")));

            s.DodajDoswiadczenie(1000000, "test");
            Harness.Rowne("poziom nie przekracza 11", 11, s.PoziomBohatera);
            Harness.Rowne("10 awansów to 10 punktów talentu", 10, s.Obozowisko.PunktyTalentow);

            // Zabicie wroga i zbiór dają doświadczenie.
            var dane = new[] { (TypWroga.Slugus, 5), (TypWroga.Lotr, 10), (TypWroga.Mag, 12), (TypWroga.Wojownik, 25) };
            foreach ((TypWroga typ, int xp) in dane)
            {
                SwiatWolny w = Swiat();
                var g = new Wrog { Typ = typ, X = 3, Y = 3, Hp = 10, MaxHp = 10 };
                w.Wrogowie.Add(g);
                Prywatna(w, "ZadajWrogowi", g, 9999.0, false, true);
                Harness.Rowne($"zabity {typ} daje {xp} XP", xp, w.Obozowisko.Exp);
            }
        }

        private static void Atrybuty()
        {
            SwiatWolny s = Swiat();
            Harness.Rowne("start: siła 10", 10, s.Atr("sila"));
            for (int i = 0; i < 39; i++)
            {
                s.UzyjAtrybutu("sila");
            }
            Harness.Rowne("39 użyć to jeszcze siła 10", 10, s.Atr("sila"));
            s.UzyjAtrybutu("sila");
            Harness.Rowne("40 użyć daje siłę 11", 11, s.Atr("sila"));

            for (int i = 0; i < 25; i++)
            {
                s.UzyjAtrybutu("zrecznosc");
            }
            Harness.Rowne("25 uników daje zręczność 11", 11, s.Atr("zrecznosc"));

            s.Obozowisko.Atrybuty["sila"] = Logika.Atrybuty.MaxAtrybut;
            for (int i = 0; i < 200; i++)
            {
                s.UzyjAtrybutu("sila");
            }
            Harness.Rowne("atrybut nie przekracza 20", 20, s.Atr("sila"));
        }

        private static void MaxHp()
        {
            SwiatWolny s = Swiat();
            Harness.BliskoSiebie("Wędrowiec 1. poziomu ma 100 HP", 100.0, s.MaxHp);
            s.DodajDoswiadczenie(250, "test");
            Harness.BliskoSiebie("po 2 awansach 110 HP", 110.0, s.MaxHp);

            // Kondycja 20 to +30 HP: leczenie sięga powyżej 100.
            SwiatWolny z = Swiat();
            z.WalkaWlaczona = false;
            z.Obozowisko.Atrybuty["kondycja"] = 20;
            Harness.BliskoSiebie("kondycja 20 daje 130 HP", 130.0, z.MaxHp);
            z.Hp = 60.0;
            for (int i = 0; i < 40000 && z.Hp < z.MaxHp - 1e-9; i++)
            {
                z.Glod = z.Energia = 100.0;
                z.Aktualizuj(0.5, new Wejscie());
            }
            Harness.BliskoSiebie("regeneracja dochodzi do MaxHp, nie do 100", 130.0, z.Hp);

            z.Hp = 0.0;
            Prywatna(z, "Smierc");
            Harness.BliskoSiebie("pobudka po śmierci to 70% MaxHp", 91.0, z.Hp);
        }

        private static void Obrazenia()
        {
            SwiatWolny s = Swiat();
            var cel = new Wrog { Typ = TypWroga.Slugus, Hp = 10, MaxHp = 10 };
            Harness.BliskoSiebie("siła 10: obrażenia bez zmian", 1.0, s.MnoznikObrazen(cel));
            s.Obozowisko.Atrybuty["sila"] = 15;
            Harness.BliskoSiebie("siła 15 daje 1,2", 1.2, s.MnoznikObrazen(cel), 1e-9);
            Harness.BliskoSiebie("rany bez zmian", 1.0, s.MnoznikRan());
            Harness.Sprawdz("zaślepka ratunku nie ratuje", !s.UratujPrzedSmiercia());
            Harness.Rowne("zaślepka klas zostawia trzy ciosy specjalne", 3, s.SpecjalneTeraz.Count);
        }

        private static void PasekStanu()
        {
            SwiatWolny s = Swiat();
            s.DodajDoswiadczenie(250, "test");
            StanHud hud = WidokWolny.Hud(s);
            Harness.Rowne("pasek: poziom bohatera", s.PoziomBohatera, hud.Poziom);
            Harness.Rowne("pasek: Wędrowiec", "Wędrowiec", hud.Klasa);
            Harness.Rowne("pasek: maks. HP", 110, hud.MaxHp);
        }

        private static void Zapis()
        {
            SwiatWolny s = Swiat();
            s.DodajDoswiadczenie(450, "test");
            s.Obozowisko.Atrybuty["madrosc"] = 12;
            for (int i = 0; i < 10; i++)
            {
                s.UzyjAtrybutu("zrecznosc");
            }
            s.Obozowisko.Talenty.Add("test_talent");
            s.Obozowisko.Cechy.Add("test_cecha");
            s.Obozowisko.Pochodzenie = "test_pochodzenie";
            string tekst = s.DoZapisu();
            Harness.Sprawdz("zapis ma linię postaci", tekst.Contains("\npostac\t"));

            SwiatWolny w = SwiatWolny.ZZapisu(tekst);
            Harness.Rowne("XP po wczytaniu", s.Obozowisko.Exp, w.Obozowisko.Exp);
            Harness.Rowne("poziom po wczytaniu", s.PoziomBohatera, w.PoziomBohatera);
            Harness.Rowne("punkty talentów po wczytaniu", s.Obozowisko.PunktyTalentow, w.Obozowisko.PunktyTalentow);
            Harness.Rowne("mądrość po wczytaniu", 12, w.Atr("madrosc"));
            Harness.Sprawdz("talent po wczytaniu", w.Obozowisko.Talenty.Contains("test_talent"));
            Harness.Sprawdz("cecha po wczytaniu", w.Obozowisko.Cechy.Contains("test_cecha"));
            Harness.Rowne("pochodzenie po wczytaniu", "test_pochodzenie", w.Obozowisko.Pochodzenie);
            Harness.Sprawdz("klasa Wędrowca po wczytaniu", w.KlasaBohatera == null);
            Harness.Rowne("zapis wczytanego świata jest taki sam", tekst, w.DoZapisu());

            // Licznik użyć przeżywa zapis: 10 + 15 = 25 użyć daje zręczność 11.
            for (int i = 0; i < 15; i++)
            {
                w.UzyjAtrybutu("zrecznosc");
            }
            Harness.Rowne("licznik użyć po wczytaniu", 11, w.Atr("zrecznosc"));

            // Klasa też przeżywa zapis.
            s.KlasaBohatera = "Mag";
            Harness.Rowne("klasa po wczytaniu", "Mag", SwiatWolny.ZZapisu(s.DoZapisu()).KlasaBohatera);

            // Zapis w wersji 5: bez linii postaci, atrybutów, talentów i cech.
            string stary = string.Join("\n", Swiat().DoZapisu().Split('\n')
                .Where(l => !(l.StartsWith("postac\t") || l.StartsWith("atrybut\t") || l.StartsWith("talent\t") || l.StartsWith("cecha\t"))))
                .Replace("SimplyPrzetrwanie\t6", "SimplyPrzetrwanie\t5");
            SwiatWolny st = SwiatWolny.ZZapisu(stary);
            Harness.Rowne("zapis v5: 1. poziom", 1, st.PoziomBohatera);
            Harness.Rowne("zapis v5: siła 10", 10, st.Atr("sila"));
            Harness.Rowne("zapis v5: wszystkie atrybuty 10", 6, Logika.Atrybuty.Kolejnosc.Count(k => st.Atr(k) == 10));
            Harness.Sprawdz("zapis v5: bez klasy", st.KlasaBohatera == null);
            Harness.BliskoSiebie("zapis v5: 100 HP", 100.0, st.MaxHp);
        }
    }
}
