using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GraSimply.Logika;
using GraSimply.Logika.Wolny;

namespace GraSimply.Testy
{
    /// <summary>Poprawki po końcowym przeglądzie etapu „postać”: klawisze klas, źródło obrażeń, handel, legenda, zapis, panele i zaczepy atrybutów.</summary>
    public static class TestyPoprawek
    {
        public static void Uruchom()
        {
            Harness.Grupa("Poprawki po przeglądzie etapu 1");
            KlawiszeKlas();
            ObrazeniaWiezy();
            HandelBezPetli();
            LegendaOsady();
            ZapisPochodzenia();
            WyborKlasyZapis();
            PanelePostaci();
            NieznanaCecha();
            ZaczepyAtrybutow();
        }

        private static SwiatWolny Swiat()
        {
            var s = new SwiatWolny(42) { WalkaWlaczona = true, Godzina = 8.0 };
            s.Kierunek = (1.0, 0.0);
            return s;
        }

        private static object Prywatna(SwiatWolny s, string nazwa, params object[] argumenty)
        {
            return typeof(SwiatWolny).GetMethod(nazwa, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(s, argumenty);
        }

        private static void Czekaj(SwiatWolny s, double sekund, Wejscie w = default)
        {
            for (double t = 0; t < sekund; t += 0.02)
            {
                s.Aktualizuj(0.02, w);
            }
        }

        // ------------------------------------------------------------------ //

        private static void KlawiszeKlas()
        {
            Harness.Rowne("Wędrowiec: Q to wir", "wir", Swiat().SpecjalDlaKlawisza("Q"));
            Harness.Rowne("Wędrowiec: C to szarża", "szarza", Swiat().SpecjalDlaKlawisza("C"));
            Harness.Rowne("Wędrowiec: V to okrzyk", "okrzyk", Swiat().SpecjalDlaKlawisza("V"));
            Harness.Sprawdz("nieznany klawisz nic nie daje", Swiat().SpecjalDlaKlawisza("X") == null);

            foreach (string klasa in SwiatWolny.Klasy)
            {
                foreach (string klawisz in new[] { "Q", "C", "V" })
                {
                    SwiatWolny s = Swiat();
                    s.DodajDoswiadczenie(250, "test");
                    s.WybierzKlase(klasa);
                    s.Godzina = 22.0;
                    s.Aktualizuj(0.02, default);
                    s.Wrogowie.Clear();
                    (string id, _, _, _) = s.SpecjalneTeraz.First(x => x.Klawisz == klawisz);
                    string rozwiazany = s.SpecjalDlaKlawisza(klawisz);
                    Harness.Rowne($"{klasa}: klawisz {klawisz} to {id}", id, rozwiazany);
                    Harness.Sprawdz($"{klasa}: klawisz {klawisz} nie jest ciosem Wędrowca", klasa == "Wojownik" || (rozwiazany != "wir" && rozwiazany != "szarza" && rozwiazany != "okrzyk"));
                    s.Aktualizuj(0.02, new Wejscie { Klik = "s:" + rozwiazany });
                    Harness.Sprawdz($"{klasa}: klawisz {klawisz} uruchamia cios ({id})", s.Odnowienie.TryGetValue(id, out double o) && o > 0);
                }
            }
        }

        // ------------------------------------------------------------------ //

        private static void ObrazeniaWiezy()
        {
            // Wieża zabija wroga: bohater nie dostaje XP, siły ani licznika cechy.
            SwiatWolny s = Swiat();
            s.Obozowisko.Atrybuty["sila"] = 20;
            s.Budowle[((int)s.X + 4, (int)s.Y)] = "wieza";
            var g = new Wrog { Typ = TypWroga.Slugus, X = s.X + 5.5, Y = s.Y + 0.5, Hp = 1, MaxHp = 1 };
            s.Wrogowie.Add(g);
            s.Aktualizuj(0.05, default);
            Harness.Sprawdz("wieża zabiła wroga", g.Stan == StanWroga.Martwy);
            Harness.Rowne("zabójstwo wieży nie daje XP", 0, s.Obozowisko.Exp);
            Harness.Rowne("zabójstwo wieży nie ćwiczy siły", 0, s.LicznikiAtrybutow.TryGetValue("sila", out int l) ? l : 0);
            Harness.Rowne("zabójstwo wieży nie liczy się do cechy", 0, s.LicznikZdarzen("zabici"));

            // Siła bohatera nie podbija strzału wieży.
            SwiatWolny d = Swiat();
            d.Obozowisko.Atrybuty["sila"] = 20;
            d.Budowle[((int)d.X + 4, (int)d.Y)] = "wieza";
            var w = new Wrog { Typ = TypWroga.Slugus, X = d.X + 5.5, Y = d.Y + 0.5, Hp = 100, MaxHp = 100 };
            d.Wrogowie.Add(w);
            d.Aktualizuj(0.05, default);
            Harness.BliskoSiebie("strzał wieży ma stałe obrażenia", 100.0 - SwiatWolny.ObrazeniaWiezy, w.Hp, 1e-6);

            // Klątwa na wrogu działa na wszystkich.
            SwiatWolny k = Swiat();
            k.Budowle[((int)k.X + 4, (int)k.Y)] = "wieza";
            var kw = new Wrog { Typ = TypWroga.Slugus, X = k.X + 5.5, Y = k.Y + 0.5, Hp = 100, MaxHp = 100, Klatwa = 5 };
            k.Wrogowie.Add(kw);
            k.Aktualizuj(0.05, default);
            Harness.BliskoSiebie("klątwa wzmacnia też wieżę", 100.0 - SwiatWolny.ObrazeniaWiezy * 1.5, kw.Hp, 1e-6);

            // Cios bohatera wciąż daje XP, siłę i licznik.
            SwiatWolny b = Swiat();
            var gb = new Wrog { Typ = TypWroga.Slugus, X = b.X + 1.2, Y = b.Y, Hp = 1, MaxHp = 1 };
            b.Wrogowie.Add(gb);
            Czekaj(b, 1.0, new Wejscie { Cios = true });
            Harness.Sprawdz("bohater zabił wroga", gb.Stan == StanWroga.Martwy);
            Harness.Sprawdz("zabójstwo bohatera daje XP", b.Obozowisko.Exp > 0);
            Harness.Sprawdz("zabójstwo bohatera ćwiczy siłę", b.LicznikiAtrybutow.TryGetValue("sila", out int ls) && ls > 0);
            Harness.Rowne("zabójstwo bohatera liczy się do cechy", 1, b.LicznikZdarzen("zabici"));
        }

        // ------------------------------------------------------------------ //

        private static SwiatWolny ZKarawanseraju()
        {
            var s = new SwiatWolny(42) { WalkaWlaczona = true, BudowaZEtapami = true, Godzina = 9.0, ObozZalozony = true };
            s.Szczebel = 2;
            s.Budowle[(-10, -10)] = "ognisko";
            s.Budowle[(-12, -10)] = "chata";
            s.Budowle[(-14, -10)] = "chata";
            s.Obozowisko.Surowce["zywnosc"] = 200;
            s.Budowle[(20, 30)] = "karawanseraj";
            s.PrzeliczMiejsca();
            return s;
        }

        private static void Doby(SwiatWolny s, int ile)
        {
            for (int i = 0; i < ile; i++)
            {
                s.Godzina = 23.999;
                s.Aktualizuj(0.1, new Wejscie());
            }
        }

        private static void HandelBezPetli()
        {
            SwiatWolny s = ZKarawanseraju();
            s.Obozowisko.Talenty.Add("targowanie");
            s.Obozowisko.Talenty.Add("siec_kupcow");
            s.Obozowisko.Cechy.Add("kupiec");
            foreach (PartnerHandlowy p in SwiatWolny.Partnerzy)
            {
                foreach (string r in SwiatWolny.CenySurowcow.Keys)
                {
                    Harness.Sprawdz($"{p.Id}/{r}: kupno nie tańsze od sprzedaży", s.Cena(p.Id, r, kupno: true) >= s.Cena(p.Id, r));
                }
            }

            for (int ziarno = 0; ziarno < 6; ziarno++)
            {
                SwiatWolny t = ZKarawanseraju();
                t.Obozowisko.Talenty.Add("targowanie");
                t.Obozowisko.Talenty.Add("siec_kupcow");
                t.Obozowisko.Cechy.Add("kupiec");
                t.Obozowisko.Surowce["drewno"] = 100;
                t.Aktualizuj(0.02, new Wejscie { Klik = "t:otworz" });
                t.Aktualizuj(0.02, new Wejscie { Klik = "t:p:brzezie" });
                for (int i = 0; i < 4; i++)
                {
                    t.Aktualizuj(0.02, new Wejscie { Klik = "t:+:drewno" });
                }
                int wyslane = t.Ladunek.Wez("drewno");
                Harness.Sprawdz("karawana ma towar", wyslane > 0);
                for (int i = 0; i < 20 && t.ZakupHandlu != "drewno"; i++)
                {
                    t.Aktualizuj(0.02, new Wejscie { Klik = "t:zakup" });
                }
                Harness.Rowne("zakup ustawiony na drewno", "drewno", t.ZakupHandlu);
                t.Aktualizuj(0.02, new Wejscie { Klik = "t:wyslij" });
                Harness.Rowne("karawana wyjechała", 1, t.Karawany.Count);
                int przed = t.Obozowisko.Surowce.Wez("drewno");
                Doby(t, 3);
                int wrocilo = t.Obozowisko.Surowce.Wez("drewno") - przed;
                Harness.Sprawdz($"zakup z karawany nie mnoży towaru ({wrocilo} <= {wyslane})", wrocilo <= wyslane);
            }
        }

        // ------------------------------------------------------------------ //

        private static void LegendaOsady()
        {
            // Przetrwanie: Legenda daje tylko szansę przybysza, bez osobnego darmowego osadnika.
            int sława = 0;
            for (int i = 0; i < 600; i++)
            {
                Gracz g = new SwiatWolny(100 + i).Obozowisko;
                g.Talenty.Add("legenda_osady");
                g.Chaty = 1000;
                (List<string> kronika, _) = Osada.DzienOsady(g, new Losowanie(i));
                sława += kronika.Count(l => l.Contains("sława"));
            }
            Harness.Rowne("przetrwanie: Legenda nie dodaje darmowego osadnika", 0, sława);

            // Fabuła bez zmian.
            int fabula = 0;
            for (int i = 0; i < 600; i++)
            {
                var g = new Gracz("Test", "Wojownik", new Losowanie(i));
                g.Talenty.Add("legenda_osady");
                g.Chaty = 1000;
                (List<string> kronika, _) = Osada.DzienOsady(g, new Losowanie(i));
                fabula += kronika.Count(l => l.Contains("sława"));
            }
            Harness.Sprawdz($"fabuła: Legenda wciąż przyciąga osadników ({fabula})", fabula > 0);
        }

        // ------------------------------------------------------------------ //

        private static void ZapisPochodzenia()
        {
            SwiatWolny s = Swiat();
            s.WspomnieniaDoWyboru.AddRange(new[] { "akolita", "szlachcic", "sierota" });
            s.WybierzPochodzenie("akolita");
            int karma = s.Obozowisko.Karma;
            Harness.Sprawdz("akolita ma karmę", karma != 0);
            SwiatWolny w = SwiatWolny.ZZapisu(s.DoZapisu());
            Harness.Rowne("karma po wczytaniu", karma, w.Obozowisko.Karma);

            SwiatWolny b = Swiat();
            b.WspomnieniaDoWyboru.AddRange(new[] { "szlachcic", "akolita", "sierota" });
            b.WybierzPochodzenie("szlachcic");
            List<string> biegle = b.Obozowisko.BiegleSkille.ToList();
            Harness.Sprawdz("szlachcic zna perswazję", biegle.Contains("perswazja"));
            SwiatWolny bw = SwiatWolny.ZZapisu(b.DoZapisu());
            Harness.RowneCiagi("biegłości po wczytaniu", biegle, bw.Obozowisko.BiegleSkille);

            // Brak wierszy (stary zapis) zostawia wartości domyślne.
            string stary = string.Join("\n", b.DoZapisu().Split('\n').Where(l => !l.StartsWith("karma\t") && !l.StartsWith("biegly\t")));
            SwiatWolny sw = SwiatWolny.ZZapisu(stary);
            Harness.Rowne("stary zapis: karma domyślna", 0, sw.Obozowisko.Karma);
            Harness.Sprawdz("stary zapis: biegłości domyślne", sw.Obozowisko.BiegleSkille != null);
        }

        private static void WyborKlasyZapis()
        {
            SwiatWolny s = Swiat();
            s.DodajDoswiadczenie(250, "test");
            s.PotrzebnyZapis = false;
            s.WybierzKlase("Mag");
            Harness.Sprawdz("wybór klasy prosi o zapis", s.PotrzebnyZapis);
        }

        // ------------------------------------------------------------------ //

        private static SwiatWolny Miasto()
        {
            var s = new SwiatWolny(42) { WalkaWlaczona = true, BudowaZEtapami = true, Godzina = 9.0, ObozZalozony = true };
            s.Szczebel = SwiatWolny.Szczeble.Length - 1;
            s.Budowle[(-10, -10)] = "ognisko";
            s.Budowle[(-12, -10)] = "namiot";
            s.KameraX = s.X;
            s.KameraY = s.Y;
            return s;
        }

        private static void PanelePostaci()
        {
            SwiatWolny s = Swiat();
            s.Aktualizuj(0.02, new Wejscie { Klik = "p:otworz" });
            Harness.Sprawdz("panel postaci otwarty", s.PostacOtwarta && s.PanelOtwarty);
            s.Aktualizuj(0.02, new Wejscie { Panel = true });
            Harness.Sprawdz("Tab zamyka panel postaci", !s.PanelOtwarty && !s.PostacOtwarta);

            SwiatWolny m = Miasto();
            Harness.Sprawdz("miasto: kamera miejska", m.KameraMiejska);
            Harness.Sprawdz("kamera: jest kafelek Postać", KafelkiWolne.Z(m).Akcje.Any(a => a.Id == "p:otworz"));
            m.Aktualizuj(0.02, new Wejscie { Klik = "p:otworz" });
            Harness.Sprawdz("kamera: klawisz P otwiera panel", m.PostacOtwarta && m.PanelOtwarty);
            m.Aktualizuj(0.02, new Wejscie { Klik = "a:bohater" });
            Harness.Sprawdz("wezwanie bohatera zamyka panel postaci", !m.PanelOtwarty && !m.PostacOtwarta);

            SwiatWolny z = Swiat();
            z.Aktualizuj(0.02, new Wejscie { Klik = "p:otworz" });
            Prywatna(z, "ZalozMiasto");
            Harness.Sprawdz("założenie miasta zamyka panel postaci", !z.PanelOtwarty && !z.PostacOtwarta && !z.HandelOtwarty && !z.BadaniaOtwarte);
        }

        private static void NieznanaCecha()
        {
            SwiatWolny s = Swiat();
            s.Obozowisko.Cechy.Add("nieznana_cecha");
            List<string> panel = null;
            bool rzucilo = false;
            try
            {
                panel = WidokWolny.Panel(s);
                s.Aktualizuj(0.02, new Wejscie { Klik = "p:otworz" });
                panel = WidokWolny.Panel(s);
            }
            catch (Exception)
            {
                rzucilo = true;
            }
            Harness.Sprawdz("nieznana cecha nie wywala panelu postaci", !rzucilo && panel != null && panel.Count > 0);
        }

        // ------------------------------------------------------------------ //

        private static int Licznik(SwiatWolny s, string atr)
        {
            return s.LicznikiAtrybutow.TryGetValue(atr, out int l) ? l : 0;
        }

        private static SwiatWolny PrzyDrzewie()
        {
            var probny = new SwiatWolny(42);
            var kandydaci = new List<(int X, int Y)>();
            for (int x = -60; x <= 60; x++)
            {
                for (int y = -60; y <= 60; y++)
                {
                    if (probny.ObiektNa(x, y) == Obiekt.Drzewo)
                    {
                        kandydaci.Add((x, y));
                    }
                }
            }
            foreach ((int X, int Y) k in kandydaci.OrderBy(k => k.X * k.X + k.Y * k.Y))
            {
                var s = new SwiatWolny(42) { Godzina = 8.0 };
                s.X = k.X + 0.5 - 1.0;
                s.Y = k.Y + 0.5;
                s.Kierunek = (1.0, 0.0);
                if (!s.Zajety((int)Math.Floor(s.X), (int)Math.Floor(s.Y)) && s.ZnajdzCel() == k)
                {
                    return s;
                }
            }
            throw new InvalidOperationException("brak odosobnionego drzewa");
        }

        private static void ZaczepyAtrybutow()
        {
            // Zbiór: 1 XP i mądrość.
            SwiatWolny z = PrzyDrzewie();
            Czekaj(z, 1.2, new Wejscie { Dzialaj = true });
            Harness.Rowne("zbiór daje 2 drewna", 2, z.Ile("drewno"));
            Harness.Rowne("zbiór daje 1 XP", 1, z.Obozowisko.Exp);
            Harness.Rowne("zbiór liczy się do mądrości", 1, Licznik(z, "madrosc"));

            // Praca na placu budowy: kondycja.
            var b = new SwiatWolny(42) { WalkaWlaczona = true, BudowaZEtapami = true, Godzina = 8.0 };
            b.Plecak["drewno"] = 400;
            b.Plecak["kamien"] = 200;
            b.Plecak["wlokno"] = 100;
            (int, int)? miejsce = null;
            for (int x = 1; x <= 2 && miejsce == null; x++)
            {
                for (int y = -1; y <= 1 && miejsce == null; y++)
                {
                    if (b.PowodBudowy("namiot", x, y) == null) { miejsce = (x, y); }
                }
            }
            Harness.Sprawdz("jest miejsce na plac", b.PostawNa("namiot", miejsce.Value.Item1, miejsce.Value.Item2));
            for (double t = 0; t < 5.0; t += 0.05)
            {
                b.Glod = b.Energia = b.Hp = 100;
                b.Godzina = 8.0;
                b.Aktualizuj(0.05, new Wejscie { Dzialaj = true });
            }
            Harness.Sprawdz("praca na placu liczy się do kondycji", Licznik(b, "kondycja") >= 3);

            // Zlecenie w warsztacie: inteligencja.
            var w = new SwiatWolny(42) { WalkaWlaczona = true, BudowaZEtapami = true, Godzina = 8.0 };
            w.Plecak["drewno"] = 400;
            w.Budowle[(2, 0)] = "tartak";
            w.Budowle[(2, 2)] = "warsztat";
            w.Aktualizuj(0.02, new Wejscie { Klik = "r:deska" });
            for (double t = 0; t < 6.5; t += 0.05)
            {
                w.Glod = w.Energia = w.Hp = 100;
                w.Godzina = 8.0;
                w.Aktualizuj(0.05, new Wejscie { Dzialaj = true });
            }
            Harness.Rowne("zlecenie skończone", 2, w.Wyroby.Wez("deska"));
            Harness.Rowne("zlecenie liczy się do inteligencji", 1, Licznik(w, "inteligencja"));

            // Przyjęcie gościa: charyzma.
            var o = new SwiatWolny(42) { WalkaWlaczona = true, Godzina = 8.0, ObozZalozony = true };
            o.Budowle[(3, 3)] = "ognisko";
            o.Budowle[(3, 4)] = "namiot";
            o.Plecak["jagody"] = 20;
            o.Obozowisko.Chaty = 8;
            o.Obozowisko.Surowce["zywnosc"] = 200;
            o.Gosc = new Przybysz { O = Osada.NowyKandydat(new Losowanie(9), new List<string>()), X = 4.5, Y = 2.5, Surowiec = "jagody", Ile = 3, Wskazowka = "x" };
            o.Aktualizuj(0.01, new Wejscie { Klik = "g:tak" });
            Harness.Rowne("gość przyjęty", 1, o.Obozowisko.Osadnicy.Count);
            Harness.Rowne("przyjęcie gościa liczy się do charyzmy", 1, Licznik(o, "charyzma"));

            // Wysłanie karawany: charyzma.
            SwiatWolny k = ZKarawanseraju();
            k.Obozowisko.Surowce["drewno"] = 25;
            k.Aktualizuj(0.02, new Wejscie { Klik = "t:otworz" });
            k.Aktualizuj(0.02, new Wejscie { Klik = "t:p:brzezie" });
            k.Aktualizuj(0.02, new Wejscie { Klik = "t:+:drewno" });
            k.Aktualizuj(0.02, new Wejscie { Klik = "t:wyslij" });
            Harness.Rowne("karawana wyjechała", 1, k.Karawany.Count);
            Harness.Rowne("wysłanie karawany liczy się do charyzmy", 1, Licznik(k, "charyzma"));
        }
    }
}
