using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GraSimply.Grafika;
using GraSimply.Grafika.Wolny;
using GraSimply.Logika;
using GraSimply.Logika.Wolny;

namespace GraSimply.Testy
{
    /// <summary>Panel postaci (klawisz P): otwieranie, zakładki, kliknięcia, układ na ekranie, cele; poprawki pocisków i HP pochodzenia.</summary>
    public static class TestyPaneluPostaci
    {
        public static void Uruchom()
        {
            Harness.Grupa("Panel postaci");
            Otwieranie();
            Zakladki();
            Klikniecia();
            Cele();
            Uklad();
            PociskiNaOdcinku();
            HpPochodzenia();
        }

        private static SwiatWolny Swiat()
        {
            return new SwiatWolny(42) { WalkaWlaczona = true, BudowaZEtapami = true, Godzina = 9.0 };
        }

        private static void Klik(SwiatWolny s, string id)
        {
            s.Aktualizuj(0.01, new Wejscie { Klik = id });
        }

        private static object Prywatna(SwiatWolny s, string nazwa, params object[] argumenty)
        {
            MethodInfo m = typeof(SwiatWolny).GetMethod(nazwa, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            return m.Invoke(s, argumenty);
        }

        private static void Otwieranie()
        {
            SwiatWolny s = Swiat();
            Harness.Sprawdz("kafelek Postać jest na pasku", KafelkiWolne.Z(s).Akcje.Any(a => a.Id == "p:otworz"));
            Harness.Sprawdz("panel zamknięty na starcie", !s.PostacOtwarta && WidokWolny.Panel(s) == null);

            Klik(s, "p:otworz");
            Harness.Sprawdz("p:otworz otwiera panel", s.PostacOtwarta && s.PanelOtwarty);
            Harness.Sprawdz("kafelek Postać jest wyróżniony", KafelkiWolne.Z(s).Akcje.Single(a => a.Id == "p:otworz").Wybrany);
            Harness.Rowne("nagłówek panelu", "POSTAĆ", WidokWolny.Panel(s)[0]);
            Harness.Sprawdz("podpowiedź mówi o P", WidokWolny.Podpowiedz(s).Contains("P zamknij"));
            Klik(s, "p:otworz");
            Harness.Sprawdz("drugie p:otworz zamyka", !s.PostacOtwarta && !s.PanelOtwarty);

            Klik(s, "p:otworz");
            Harness.Sprawdz("Wycofaj (Esc, prawy klik) zamyka panel", s.Wycofaj() && !s.PostacOtwarta && !s.PanelOtwarty);

            Klik(s, "p:otworz");
            Klik(s, "a:osada");
            Harness.Sprawdz("Tab zamyka panel postaci i otwiera osadę", !s.PostacOtwarta && s.PanelOtwarty);
            Klik(s, "p:otworz");
            Harness.Sprawdz("P zamyka osadę i otwiera postać", s.PostacOtwarta && s.PanelOtwarty);
            Klik(s, "a:buduj");
            Harness.Sprawdz("budowanie zamyka panel postaci", !s.PostacOtwarta && !s.PanelOtwarty && s.TrybBudowy);
            Klik(s, "p:otworz");
            Harness.Sprawdz("panel postaci wyłącza tryb budowy", s.PostacOtwarta && !s.TrybBudowy);

            s.Obozowisko.Surowce["zywnosc"] = 10;
            s.Budowle[(-10, -10)] = "karawanseraj";
            s.PrzeliczMiejsca();
            Klik(s, "t:otworz");
            Harness.Sprawdz("handel zamyka panel postaci", !s.PostacOtwarta && s.HandelOtwarty);
            Klik(s, "p:otworz");
            Harness.Sprawdz("postać zamyka handel", s.PostacOtwarta && !s.HandelOtwarty && WidokWolny.Panel(s)[0] == "POSTAĆ");
            Klik(s, "p:otworz");

            var bez = Swiat();
            Klik(bez, "p:galaz:wojaczka");
            Harness.Sprawdz("klik zakładki przy zamkniętym panelu nic nie robi", !bez.PostacOtwarta && !bez.PanelOtwarty);
        }

        private static void Zakladki()
        {
            SwiatWolny s = Swiat();
            Klik(s, "p:otworz");
            KafelkiWolne k = KafelkiWolne.Z(s);
            List<string> zakladki = k.Decyzje.Where(d => d.Id.StartsWith("p:galaz:")).Select(d => d.Id).ToList();
            Harness.RowneCiagi("zakładki: postać i sześć gałęzi",
                new[] { "p:galaz:postac", "p:galaz:wojaczka", "p:galaz:przetrwanie", "p:galaz:przywodztwo", "p:galaz:rzemioslo", "p:galaz:handel", "p:galaz:umysl" },
                zakladki);
            Harness.Sprawdz("na starcie wybrana jest zakładka Postać", k.Decyzje.Single(d => d.Wybrany).Id == "p:galaz:postac");

            Klik(s, "p:galaz:wojaczka");
            k = KafelkiWolne.Z(s);
            Harness.Rowne("gałąź ma pięć węzłów", 5, k.Decyzje.Count(d => d.Id.StartsWith("p:t:")));
            Harness.Sprawdz("są tylko węzły wybranej gałęzi", k.Decyzje.Where(d => d.Id.StartsWith("p:t:"))
                .All(d => Talenty.Znajdz(d.Id.Substring(4))?.Galaz == "wojaczka"));
            Harness.Sprawdz("wybrana zakładka jest wyróżniona", k.Decyzje.Single(d => d.Wybrany).Id == "p:galaz:wojaczka");

            Klik(s, "p:galaz:umysl");
            k = KafelkiWolne.Z(s);
            Kafelek umysl = k.Decyzje.First(d => d.Id.StartsWith("p:t:"));
            Harness.Sprawdz("Umysł jest zablokowany", !umysl.Dostepny && umysl.Stan.HasValue && umysl.Stan.Value.Tekst == "zablokowany");
            Harness.Sprawdz("panel podaje powód blokady Umysłu", WidokWolny.Panel(s).Any(l => l.Contains("rozmów")));

            Klik(s, "p:galaz:nieistnieje");
            Harness.Sprawdz("nieznana zakładka jest ignorowana", KafelkiWolne.Z(s).Decyzje.Single(d => d.Wybrany).Id == "p:galaz:umysl");

            Harness.Sprawdz("bez klasy i wspomnienia nie ma tych zakładek", !zakladki.Contains("p:galaz:klasa") && !zakladki.Contains("p:galaz:wspomnienie"));
            s.DodajDoswiadczenie(250, "test");
            Klik(s, "p:otworz");
            Klik(s, "p:otworz");
            k = KafelkiWolne.Z(s);
            Harness.Sprawdz("od 3. poziomu jest zakładka Klasa i otwiera się sama", k.Decyzje.Any(d => d.Id == "p:galaz:klasa" && d.Wybrany));
            List<Kafelek> klasy = k.Decyzje.Where(d => d.Id.StartsWith("p:k:")).ToList();
            Harness.Rowne("pięć klas do wyboru", 5, klasy.Count);
            Harness.Sprawdz("polecana klasa jest zaznaczona", klasy.Single(d => d.Wybrany).Id == "p:k:" + s.PolecanaKlasa());
            Harness.Sprawdz("klasy są dostępne", klasy.All(d => d.Dostepny));

            s.WspomnieniaDoWyboru.AddRange(new[] { "zolnierz", "szlachcic", "sierota" });
            Klik(s, "p:otworz");
            Klik(s, "p:otworz");
            k = KafelkiWolne.Z(s);
            Harness.Sprawdz("czekające wspomnienie otwiera swoją zakładkę", k.Decyzje.Any(d => d.Id == "p:galaz:wspomnienie" && d.Wybrany));
            Harness.Rowne("trzy pochodzenia do wyboru", 3, k.Decyzje.Count(d => d.Id.StartsWith("p:poch:")));
        }

        private static void Klikniecia()
        {
            SwiatWolny s = Swiat();
            Klik(s, "p:otworz");
            Klik(s, "p:galaz:wojaczka");
            Klik(s, "p:t:twarda_skora");
            Harness.Sprawdz("bez punktów talent się nie wykupuje", !s.Obozowisko.Talenty.Contains("twarda_skora"));
            s.Obozowisko.PunktyTalentow = 2;
            Klik(s, "p:t:kontra");
            Harness.Sprawdz("bez poprzedniego węzła talent się nie wykupuje", !s.Obozowisko.Talenty.Contains("kontra") && s.Obozowisko.PunktyTalentow == 2);
            Klik(s, "p:t:twarda_skora");
            Harness.Sprawdz("klik p:t: wykupuje talent", s.Obozowisko.Talenty.Contains("twarda_skora") && s.Obozowisko.PunktyTalentow == 1);
            Kafelek w = KafelkiWolne.Z(s).Decyzje.Single(d => d.Id == "p:t:twarda_skora");
            Harness.Sprawdz("wykupiony węzeł pokazuje „masz”", w.Stan.HasValue && w.Stan.Value.Tekst == "masz");
            Klik(s, "p:galaz:umysl");
            Klik(s, "p:t:wewnetrzny_glos");
            Harness.Sprawdz("Umysł się nie wykupuje, a punkt zostaje", !s.Obozowisko.Talenty.Contains("wewnetrzny_glos") && s.Obozowisko.PunktyTalentow == 1);

            Klik(s, "p:k:Mag");
            Harness.Sprawdz("przed 3. poziomem klasy nie da się wybrać", s.KlasaBohatera == null);
            s.DodajDoswiadczenie(250, "test");
            Klik(s, "p:k:Mag");
            Harness.Rowne("klik p:k: wybiera klasę", "Mag", s.KlasaBohatera);
            Klik(s, "p:k:Wojownik");
            Harness.Rowne("drugi wybór klasy jest odrzucony", "Mag", s.KlasaBohatera);
            Harness.Sprawdz("po wyborze klasy znika jej zakładka", KafelkiWolne.Z(s).Decyzje.All(d => d.Id != "p:galaz:klasa"));

            Klik(s, "p:poch:zolnierz");
            Harness.Sprawdz("pochodzenia spoza listy nie da się wybrać", s.Obozowisko.Pochodzenie == null);
            s.WspomnieniaDoWyboru.AddRange(new[] { "zolnierz", "szlachcic", "sierota" });
            Klik(s, "p:poch:pustelnik");
            Harness.Sprawdz("pochodzenie spoza trójki jest odrzucone", s.Obozowisko.Pochodzenie == null && s.WspomnieniaDoWyboru.Count == 3);
            Klik(s, "p:poch:szlachcic");
            Harness.Rowne("klik p:poch: wybiera pochodzenie", "szlachcic", s.Obozowisko.Pochodzenie);
            Harness.Sprawdz("po wyborze panel wraca do zakładki Postać", KafelkiWolne.Z(s).Decyzje.Single(d => d.Wybrany).Id == "p:galaz:postac");

            List<string> linie = WidokWolny.Panel(s);
            Harness.Sprawdz("panel pokazuje klasę", linie.Any(l => l.Contains("Klasa: Mag")));
            Harness.Sprawdz("panel pokazuje pochodzenie", linie.Any(l => l.Contains("Pochodzenie: Szlachcic")));
            Harness.Sprawdz("panel pokazuje poziom i doświadczenie", linie.Any(l => l.Contains("Poziom 3")));
            Harness.Sprawdz("panel pokazuje atrybuty", linie.Any(l => l.Contains("SIL")) && linie.Any(l => l.Contains("CHA")));
            s.Obozowisko.Cechy.Add("zabojca");
            Harness.Sprawdz("panel pokazuje cechy", WidokWolny.Panel(s).Any(l => l.Contains("Zabójca")));
        }

        private static void Cele()
        {
            SwiatWolny s = Swiat();
            s.Glod = 100;
            s.Energia = 100;
            Harness.Sprawdz("bez spraw pilnych nie ma celu numer 0", CeleWolne.Aktualny(s)?.Numer != 0);

            s.WspomnieniaDoWyboru.AddRange(new[] { "zolnierz", "szlachcic", "sierota" });
            CelWolny c = CeleWolne.Aktualny(s);
            Harness.Sprawdz("czekające wspomnienie to cel pilny", c != null && c.Numer == 0 && c.Id == "wspomnienie" && c.Tekst.Contains("P"));
            s.WybierzPochodzenie("zolnierz");
            Harness.Sprawdz("po wyborze wspomnienie znika z celów", CeleWolne.Aktualny(s)?.Id != "wspomnienie");

            s.DodajDoswiadczenie(250, "test");
            c = CeleWolne.Aktualny(s);
            Harness.Sprawdz("wybór klasy od 3. poziomu to cel pilny", c != null && c.Numer == 0 && c.Id == "klasa");
            s.WybierzKlase("Druid");
            Harness.Sprawdz("po wyborze klasy cel znika", CeleWolne.Aktualny(s)?.Id != "klasa");

            SwiatWolny g = Swiat();
            g.Glod = 10;
            g.Energia = 100;
            g.WspomnieniaDoWyboru.AddRange(new[] { "zolnierz", "szlachcic", "sierota" });
            Harness.Sprawdz("głód ważniejszy od wspomnienia", CeleWolne.Aktualny(g).Id != "wspomnienie");
        }

        private static void Uklad()
        {
            var pulpit = new Pulpit();
            var scena = new ScenaWolna();
            var scenariusze = new List<(string Nazwa, SwiatWolny Swiat, string[] Kroki)>();

            // Najgorszy przypadek: 11. poziom, wszystkie cechy, długie wspomnienia i wybór klasy naraz.
            SwiatWolny Pelny()
            {
                SwiatWolny s = Swiat();
                s.DodajDoswiadczenie(1000000, "test");
                s.Obozowisko.Pochodzenie = "zolnierz";
                foreach (SwiatWolny.OpisCechy c in SwiatWolny.CechyZdarzen)
                {
                    s.Obozowisko.Cechy.Add(c.Klucz);
                }
                s.Obozowisko.PunktyTalentow = 3;
                s.WspomnieniaDoWyboru.AddRange(new[] { "przestepca", "rzemieslnik", "lowca" });
                return s;
            }
            foreach (string zakladka in new[] { "postac", "cechy", "wojaczka", "przetrwanie", "przywodztwo", "rzemioslo", "handel", "umysl", "klasa", "wspomnienie" })
            {
                scenariusze.Add(("pełny " + zakladka, Pelny(), new[] { "p:otworz", "p:galaz:" + zakladka }));
            }
            // Wykupione węzły to dłuższe opisy (powód blokady zastępuje się „masz”), więc sprawdź także gałęzie po wykupie.
            foreach (string zakladka in new[] { "wojaczka", "przetrwanie", "przywodztwo", "rzemioslo", "handel" })
            {
                SwiatWolny s = Pelny();
                foreach (var w in Talenty.Galezie.First(gal => gal.Id == zakladka).Wezly.Take(2))
                {
                    s.Obozowisko.Talenty.Add(w.Klucz);
                }
                scenariusze.Add(("po wykupie " + zakladka, s, new[] { "p:otworz", "p:galaz:" + zakladka }));
            }
            scenariusze.Add(("start", Swiat(), new[] { "p:otworz" }));

            foreach ((string nazwa, SwiatWolny s, string[] kroki) in scenariusze)
            {
                SwiatWolny k = SwiatWolny.ZZapisu(s.DoZapisu());
                k.WalkaWlaczona = true;
                k.BudowaZEtapami = true;
                foreach (string id in kroki)
                {
                    k.Aktualizuj(0.02, new Wejscie { Klik = id });
                }
                List<Napis> napisy = pulpit.ZlozWolny(scena, k, 1.0, WidokWolny.Hud(k), WidokWolny.Plecak(k), WidokWolny.Dziennik(k),
                                                     WidokWolny.Podpowiedz(k), WidokWolny.Panel(k), KafelkiWolne.Z(k), null);
                List<Przycisk> b = pulpit.PrzyciskiWolne.Where(p => p.Klawisz != PulpitWolny.TloPanelu).ToList();
                Harness.Sprawdz($"{nazwa}: panel jest otwarty", k.PostacOtwarta);
                Harness.Sprawdz($"{nazwa}: przyciski mieszczą się w 1280x720", b.All(p => p.Y >= 0 && p.Y + p.Wys <= 720 && p.X + p.Szer <= 1280));
                Harness.Sprawdz($"{nazwa}: przyciski nie nachodzą na siebie",
                                b.All(p => !b.Any(i => i != p && i.X < p.X + p.Szer && p.X < i.X + i.Szer && i.Y < p.Y + p.Wys && p.Y < i.Y + i.Wys)));
                Harness.Sprawdz($"{nazwa}: tekst nie wychodzi poza ekran", napisy.Where(n => n.Krój == "piksM").All(n => n.X + n.Tekst.Length * 11.5 <= 1282));
                Harness.Sprawdz($"{nazwa}: tekst mieści się w pionie", napisy.All(n => n.Y <= 700));
                Harness.Sprawdz($"{nazwa}: przyciski panelu mają swoje napisy", b.Count(p => p.X >= PulpitWolny.PanelX) >= 7);
            }
        }

        private static void PociskiNaOdcinku()
        {
            SwiatWolny s = Swiat();
            s.Wrogowie.Clear();
            var wrog = new Wrog { Typ = TypWroga.Wojownik, X = 3, Y = 0, Hp = 1000, MaxHp = 1000 };
            s.Wrogowie.Add(wrog);
            s.Pociski.Add(new Pocisk { X = 0, Y = 0, VX = 60, VY = 0, Zycie = 5, Obrazenia = 10, Bohatera = true });
            Prywatna(s, "KrokPociskow", 0.1);        // jeden długi krok: 6 kafli, wróg stoi w połowie drogi
            Harness.Sprawdz("pocisk nie przeskakuje wroga przy dużym kroku czasu", wrog.Hp < 1000);
            Harness.Rowne("trafiony pocisk znika", 0, s.Pociski.Count);

            SwiatWolny n = Swiat();
            n.Wrogowie.Clear();
            var bok = new Wrog { Typ = TypWroga.Wojownik, X = 3, Y = 2, Hp = 1000, MaxHp = 1000 };
            n.Wrogowie.Add(bok);
            n.Pociski.Add(new Pocisk { X = 0, Y = 0, VX = 60, VY = 0, Zycie = 5, Obrazenia = 10, Bohatera = true });
            Prywatna(n, "KrokPociskow", 0.1);
            Harness.Sprawdz("wróg z boku, poza odcinkiem, nie jest trafiony", bok.Hp == 1000);

            SwiatWolny t = Swiat();
            t.Wrogowie.Clear();
            var blizej = new Wrog { Typ = TypWroga.Wojownik, X = 1, Y = 0, Hp = 1000, MaxHp = 1000 };
            var dalej = new Wrog { Typ = TypWroga.Wojownik, X = 4, Y = 0, Hp = 1000, MaxHp = 1000 };
            t.Wrogowie.Add(dalej);
            t.Wrogowie.Add(blizej);
            t.Pociski.Add(new Pocisk { X = 0, Y = 0, VX = 60, VY = 0, Zycie = 5, Obrazenia = 10, Bohatera = true });
            Prywatna(t, "KrokPociskow", 0.1);
            Harness.Sprawdz("pocisk trafia pierwszego wroga na swojej drodze", blizej.Hp < 1000 && dalej.Hp == 1000);

            SwiatWolny w = Swiat();
            w.Wrogowie.Clear();
            var za = new Wrog { Typ = TypWroga.Wojownik, X = -3, Y = 0, Hp = 1000, MaxHp = 1000 };
            w.Wrogowie.Add(za);
            w.Pociski.Add(new Pocisk { X = 0, Y = 0, VX = 60, VY = 0, Zycie = 5, Obrazenia = 10, Bohatera = true });
            Prywatna(w, "KrokPociskow", 0.1);
            Harness.Sprawdz("wróg za plecami pocisku nie jest trafiony", za.Hp == 1000);
        }

        private static void HpPochodzenia()
        {
            SwiatWolny s = Swiat();
            s.Hp = s.MaxHp;
            double przed = s.MaxHp;
            s.WspomnieniaDoWyboru.AddRange(new[] { "zolnierz", "szlachcic", "sierota" });
            Harness.Sprawdz("wybór pochodzenia się udaje", s.WybierzPochodzenie("zolnierz"));
            Harness.Sprawdz("maks. HP rośnie", s.MaxHp > przed);
            Harness.BliskoSiebie("bohater dostaje premię HP także do obecnego HP", przed + 12, s.Hp);
            Harness.Sprawdz("obecne HP nie przekracza maksimum", s.Hp <= s.MaxHp);

            SwiatWolny r = Swiat();
            r.Hp = 40;
            r.WspomnieniaDoWyboru.AddRange(new[] { "banita", "szlachcic", "sierota" });
            r.WybierzPochodzenie("banita");
            Harness.BliskoSiebie("ranny bohater dostaje tylko premię, nie pełne HP", 48, r.Hp);

            SwiatWolny b = Swiat();
            b.WspomnieniaDoWyboru.AddRange(new[] { "szlachcic", "sierota", "uczony" });
            b.Hp = b.MaxHp;
            b.WybierzPochodzenie("szlachcic");
            Harness.BliskoSiebie("pochodzenie bez premii HP nie zmienia HP", 100, b.Hp);
        }
    }
}
