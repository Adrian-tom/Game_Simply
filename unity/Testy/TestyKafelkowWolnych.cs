using System;
using System.Collections.Generic;
using System.Linq;
using GraSimply.Grafika;
using GraSimply.Grafika.Wolny;
using GraSimply.Logika;
using GraSimply.Logika.Wolny;

namespace GraSimply.Testy
{
    /// <summary>Kafelki zamiast cyfr i tryb budowania: wybór, duch na mapie, stawianie myszą, panel osady.</summary>
    public static class TestyKafelkowWolnych
    {
        public static void Uruchom()
        {
            Harness.Grupa("Zomboid fantasy: kafelki i tryb budowania");
            Tryb();
            Stawianie();
            Odmowy();
            Wycofywanie();
            PanelMysza();
            Rysowanie();
            PanelBoczny();
        }

        private static void Klik(SwiatWolny s, string id)
        {
            s.Aktualizuj(0.01, new Wejscie { Klik = id });
        }

        /// <summary>Kafel, na którym można postawić budowlę, poza kaflem bohatera.</summary>
        private static (int X, int Y) WolnyKafel(SwiatWolny s, string klucz)
        {
            for (int r = 2; r <= 5; r++)
            {
                for (int x = -r; x <= r; x++)
                {
                    for (int y = -r; y <= r; y++)
                    {
                        if (s.PowodBudowy(klucz, x, y) == null)
                        {
                            return (x, y);
                        }
                    }
                }
            }
            throw new InvalidOperationException("brak wolnego kafla przy starcie");
        }

        private static SwiatWolny Bogaty()
        {
            var s = new SwiatWolny(42);
            s.Plecak["drewno"] = 40;
            s.Plecak["kamien"] = 20;
            s.Plecak["wlokno"] = 20;
            return s;
        }

        private static void Tryb()
        {
            var s = new SwiatWolny(42);
            KafelkiWolne k = KafelkiWolne.Z(s);
            Harness.RowneCiagi("pasek akcji ma sześć kafelków",
                               new List<string> { "a:buduj", "a:magazyn", "a:osada", "p:otworz", "a:jedz", "a:spij" },
                               k.Akcje.Select(a => a.Id).ToList());
            Harness.Rowne("poza trybem nie ma rzędu budowli", 0, k.Budowle.Count);
            Harness.Sprawdz("podpowiedź poza trybem to klawisze", WidokWolny.Podpowiedz(s).Contains("WASD"));

            Klik(s, "a:buduj");
            k = KafelkiWolne.Z(s);
            Harness.Sprawdz("kafelek Buduj włącza tryb", s.TrybBudowy && k.Akcje[0].Wybrany);
            Harness.Rowne("tryb pokazuje budowle zakładki", 4, k.Budowle.Count);
            Harness.Sprawdz("bez wyboru nie ma ducha", s.PodgladBudowy() == null);
            Harness.Sprawdz("podpowiedź prosi o wybór", WidokWolny.Podpowiedz(s).StartsWith("Wybierz"));

            Harness.Sprawdz("śpiwór jest z plecaka i dostępny", k.Budowle[0].Dostepny && k.Budowle[0].Opis[0].Tekst == "z plecaka");
            Harness.Sprawdz("na ognisko nie ma składników", !k.Budowle[1].Dostepny && k.Budowle[1].Opis.All(o => !o.Ok));
            s.Plecak["drewno"] = 5;
            k = KafelkiWolne.Z(s);
            Harness.Sprawdz("każdy składnik liczy się osobno", k.Budowle[1].Opis[0].Ok && !k.Budowle[1].Opis[1].Ok);

            Klik(s, "b:ognisko");
            Harness.Rowne("kafelek wybiera budowlę", "ognisko", s.WybranaBudowla);
            Harness.Sprawdz("wybrany kafelek jest wyróżniony", KafelkiWolne.Z(s).Budowle[1].Wybrany);
            Klik(s, "b:ognisko");
            Harness.Sprawdz("drugi klik odznacza", s.WybranaBudowla == null);
            Klik(s, "b:namiot");
            Klik(s, "a:buduj");
            Harness.Sprawdz("wyjście z trybu czyści wybór", !s.TrybBudowy && s.WybranaBudowla == null);
        }

        private static void Stawianie()
        {
            SwiatWolny s = Bogaty();
            (int x, int y) = WolnyKafel(s, "namiot");
            s.Aktualizuj(0.01, new Wejscie { Kursor = (x, y), Poloz = true });
            Harness.Rowne("poza trybem klik w świat nic nie stawia", 0, s.Budowle.Count);

            Klik(s, "a:buduj");
            Klik(s, "b:namiot");
            s.Aktualizuj(0.01, new Wejscie { Kursor = (x, y) });
            (int X, int Y, string Klucz, bool Mozna)? duch = s.PodgladBudowy();
            Harness.Sprawdz("duch stoi pod kursorem i wolno budować",
                            duch.HasValue && duch.Value.X == x && duch.Value.Y == y && duch.Value.Klucz == "namiot" && duch.Value.Mozna);
            Harness.Sprawdz("podpowiedź mówi o kliku", WidokWolny.Podpowiedz(s).StartsWith("Lewy klik"));

            s.Aktualizuj(0.01, new Wejscie { Kursor = (x, y), Poloz = true });
            Harness.Rowne("klik stawia budowlę pod kursorem", "namiot", s.Budowle.TryGetValue((x, y), out string b) ? b : "");
            Harness.Rowne("namiot zabrał drewno", 32, s.Ile("drewno"));
            Harness.Rowne("namiot zabrał włókno", 14, s.Ile("wlokno"));
            Harness.Sprawdz("po postawieniu tryb i wybór zostają", s.TrybBudowy && s.WybranaBudowla == "namiot");

            var bez = new SwiatWolny(42);
            (int bx, int by) = WolnyKafel(bez, "spiwor");
            Klik(bez, "a:buduj");
            Klik(bez, "b:spiwor");
            bez.Aktualizuj(0.01, new Wejscie { Kursor = (bx, by), Poloz = true });
            Harness.Sprawdz("gdy składniki się skończą, wybór znika", bez.Budowle.ContainsKey((bx, by)) && bez.WybranaBudowla == null);

            var przod = Bogaty();
            Klik(przod, "a:buduj");
            Klik(przod, "b:ognisko");
            (int px, int py) = przod.KaflPrzed();
            przod.Aktualizuj(0.01, new Wejscie { Poloz = true });
            Harness.Sprawdz("Enter bez myszy stawia przed bohaterem", przod.Budowle.ContainsKey((px, py)));
        }

        private static void Odmowy()
        {
            SwiatWolny s = Bogaty();
            Harness.Sprawdz("za daleko", s.PowodBudowy("namiot", 10, 0).StartsWith("To za daleko"));
            Harness.Sprawdz("nie na bohaterze", s.PowodBudowy("namiot", 0, 0).StartsWith("Stoisz"));
            Harness.Sprawdz("śpiwór można rozłożyć pod sobą", s.PowodBudowy("spiwor", 0, 0) == null);

            (int x, int y) = WolnyKafel(s, "ognisko");
            Klik(s, "a:buduj");
            Klik(s, "b:ognisko");
            s.Aktualizuj(0.01, new Wejscie { Kursor = (x, y), Poloz = true });
            int drewna = s.Ile("drewno");
            s.Aktualizuj(0.01, new Wejscie { Kursor = (x, y) });
            Harness.Sprawdz("duch na zajętym kaflu jest czerwony", s.PodgladBudowy().HasValue && !s.PodgladBudowy().Value.Mozna);
            s.Aktualizuj(0.01, new Wejscie { Kursor = (x, y), Poloz = true });
            Harness.Rowne("odmowa nic nie kosztuje", drewna, s.Ile("drewno"));
            Harness.Sprawdz("odmowa trafia do dziennika", s.Dziennik.Last().StartsWith("Tu nie da się"));

            var biedny = new SwiatWolny(42);
            (int bx, int by) = WolnyKafel(biedny, "spiwor");
            Harness.Sprawdz("brak składników ma swój komunikat", biedny.PowodBudowy("chata", bx, by).StartsWith("Brakuje"));
        }

        private static void Wycofywanie()
        {
            SwiatWolny s = Bogaty();
            Klik(s, "a:buduj");
            Klik(s, "b:chata");
            Harness.Sprawdz("najpierw wycofuje wybór", s.Wycofaj() && s.TrybBudowy && s.WybranaBudowla == null);
            Harness.Sprawdz("potem wychodzi z trybu", s.Wycofaj() && !s.TrybBudowy);
            Harness.Sprawdz("na końcu nie ma czego wycofać (Esc wraca do menu)", !s.Wycofaj());
            Klik(s, "a:osada");
            Harness.Sprawdz("Esc zamyka też panel", s.Wycofaj() && !s.PanelOtwarty);
        }

        private static void PanelMysza()
        {
            SwiatWolny s = Bogaty();
            s.Obozowisko.Chaty = 4;
            var los = new Losowanie(7);
            Osada.ZatrudnijOsadnika(s.Obozowisko, los, "bezczynny", true);
            Osada.ZatrudnijOsadnika(s.Obozowisko, los, "bezczynny", true);
            s.Obozowisko.Osadnicy.ForEach(o => o.Zajecie = "bezczynny");

            Klik(s, "a:buduj");
            Klik(s, "a:osada");
            Harness.Sprawdz("osada zamyka tryb budowania", s.PanelOtwarty && !s.TrybBudowy);
            KafelkiWolne k = KafelkiWolne.Z(s);
            Harness.Rowne("kafelki zajęć z panelu", SwiatWolny.ZajeciaPanelu.Length, k.Zajecia.Count);
            Harness.Rowne("dwa wiersze osadników", 2, k.Osadnikow);
            Harness.Sprawdz("bieżące zajęcie jest wyróżnione", k.Zajecia.Single(z => z.Wybrany).Id == "z:bezczynny");

            Klik(s, "o:1");
            Harness.Rowne("klik w wiersz wybiera osadnika", 1, s.Wybrany);
            Klik(s, "o:9");
            Harness.Rowne("numer spoza listy nic nie zmienia", 1, s.Wybrany);
            Klik(s, "z:drwal");
            Harness.Rowne("kafelek zmienia zajęcie wybranego", "drwal", s.Obozowisko.Osadnicy[1].Zajecie);
            Harness.Rowne("pozostali bez zmian", "bezczynny", s.Obozowisko.Osadnicy[0].Zajecie);
            Harness.Sprawdz("panel nie opisuje już budowy", !WidokWolny.Panel(s).Any(l => l.Contains("BUDOWA")));

            var sen = new SwiatWolny(42);
            sen.Spi = true;
            Klik(sen, "a:spij");
            Harness.Sprawdz("kafelek Śpij budzi i nie kładzie z powrotem", !sen.Spi && sen.Dziennik.Last() == "Wstajesz.");
        }

        private static List<Napis> Zloz(Pulpit p, ScenaWolna scena, SwiatWolny s, (int X, int Y)? mysz = null)
        {
            return p.ZlozWolny(scena, s, 1.0, WidokWolny.Hud(s), WidokWolny.Plecak(s), WidokWolny.Dziennik(s),
                               WidokWolny.Podpowiedz(s), WidokWolny.Panel(s), KafelkiWolne.Z(s), mysz);
        }

        /// <summary>Żaden kafelek nie wychodzi poza ekran, nie wchodzi na kule ani na inny kafelek.</summary>
        private static void SprawdzUklad(Pulpit pulpit)
        {
            List<Przycisk> kafelki = pulpit.PrzyciskiWolne.Where(b => b.Klawisz != PulpitWolny.TloPanelu).ToList();
            foreach (Przycisk b in kafelki)
            {
                Harness.Sprawdz($"{b.Klawisz} mieści się na pulpicie i nie wchodzi na kule",
                                b.X >= PulpitWolny.LewaPaska && b.X + b.Szer <= 1280 && b.Y >= 0 && b.Y + b.Wys <= 720);
                Harness.Sprawdz($"{b.Klawisz} nie nachodzi na inny kafelek",
                                !kafelki.Any(i => i != b && i.X < b.X + b.Szer && b.X < i.X + i.Szer
                                                  && i.Y < b.Y + b.Wys && b.Y < i.Y + i.Wys));
            }
        }

        private static void SprawdzPanel(Pulpit pulpit, List<Napis> napisy, string co)
        {
            Harness.Sprawdz($"{co}: wszystko poza paskiem leży w panelu, środek mapy jest wolny",
                            pulpit.PrzyciskiWolne.Where(b => !b.Klawisz.StartsWith("a:") && !b.Klawisz.EndsWith(":otworz")).All(b => b.X >= PulpitWolny.PanelX));
            Harness.Sprawdz($"{co}: tekst nie wychodzi poza ekran",
                            napisy.Where(n => n.Krój == "piksM").All(n => n.X + n.Tekst.Length * 11.5 <= 1282));
        }

        private static void PanelBoczny()
        {
            SwiatWolny s = Bogaty();
            s.BudowaZEtapami = true;
            var pulpit = new Pulpit();
            var scena = new ScenaWolna();
            Zloz(pulpit, scena, s);
            Harness.Sprawdz("bez wyboru panelu nie ma", !pulpit.PrzyciskiWolne.Any(b => b.Klawisz == PulpitWolny.TloPanelu));

            Klik(s, "a:buduj");
            Klik(s, "k:rzemioslo");
            List<Napis> napisy = Zloz(pulpit, scena, s);
            Harness.Rowne("wszystkie przepisy są na liście", SwiatWolny.Przepisy.Length, pulpit.PrzyciskiWolne.Count(b => b.Klawisz.StartsWith("r:")));
            SprawdzUklad(pulpit);
            SprawdzPanel(pulpit, napisy, "rzemiosło");

            Klik(s, "k:oboz");
            napisy = Zloz(pulpit, scena, s);
            foreach (KeyValuePair<string, int> m in SwiatWolny.KosztCalkowity("chata"))
            {
                Harness.Sprawdz($"chata pokazuje pełny koszt: {SwiatWolny.Nazwa(m.Key)}", napisy.Any(n => n.Tekst.StartsWith($"{m.Value} {SwiatWolny.Nazwa(m.Key)}")));
            }

            int godzina = (int)s.Godzina;
            Klik(s, "-");
            Harness.Sprawdz("klik w tło panelu nic nie robi", s.TrybBudowy && (int)s.Godzina == godzina);
            Klik(s, "a:buduj");

            s.WalkaWlaczona = true;
            foreach (string b in SwiatWolny.BudynkiMiejskie)
            {
                s.Budowle[(40 + System.Array.IndexOf(SwiatWolny.BudynkiMiejskie, b) * 2, 40)] = b;
            }
            for (int i = 0; i < 8; i++)
            {
                var o = new Osadnik { Imie = "Maksymilian" + i, Zajecie = "rzemieslnik", Morale = 60.0 };
                s.Obozowisko.Osadnicy.Add(o);
                s.Postacie.Add(new PostacOsadnika { O = o });
            }
            Klik(s, "a:osada");
            napisy = Zloz(pulpit, scena, s);
            Harness.Rowne("panel osady pokazuje pięciu naraz", WidokWolny.WierszyOsadnikow, pulpit.PrzyciskiWolne.Count(b => b.Klawisz.StartsWith("o:")));
            Harness.Rowne("zajęcia są klikalne", SwiatWolny.ZajeciaPanelu.Length + SwiatWolny.ZajeciaZBudynkow.Length, pulpit.PrzyciskiWolne.Count(b => b.Klawisz.StartsWith("z:")));
            Harness.Rowne("plan doby jest klikalny", 4, pulpit.PrzyciskiWolne.Count(b => b.Klawisz.StartsWith("h:") && b.Klawisz != "h:wszyscy"));
            SprawdzUklad(pulpit);
            SprawdzPanel(pulpit, napisy, "osada");
        }

        private static void Rysowanie()
        {
            SwiatWolny s = Bogaty();
            var pulpit = new Pulpit();
            var scena = new ScenaWolna();
            List<Napis> napisy = Zloz(pulpit, scena, s);
            Harness.Rowne("sześć przycisków paska", 6, pulpit.PrzyciskiWolne.Count);
            Harness.Sprawdz("klawisze kafelków są narysowane", napisy.Any(n => n.Tekst == "[T]"));
            Przycisk magazyn = pulpit.PrzyciskiWolne.Single(b => b.Klawisz == "a:magazyn");
            napisy = Zloz(pulpit, scena, s, (magazyn.X + 4, magazyn.Y + 4));
            Harness.Sprawdz("nazwę kafelka pokazuje podpowiedź pod kursorem", napisy.Any(n => n.Tekst.StartsWith("Magazyn")));

            Klik(s, "a:buduj");
            Zloz(pulpit, scena, s);
            Harness.Rowne("w trybie pasek, zakładki, budowle i tło panelu", 6 + 5 + 4 + 1, pulpit.PrzyciskiWolne.Count);
            Harness.Sprawdz("kafelek chaty ma swój identyfikator", pulpit.PrzyciskiWolne.Any(b => b.Klawisz == "b:chata"));
            SprawdzUklad(pulpit);

            byte[] bezMyszy = (byte[])pulpit.Klatka.Dane.Clone();
            Przycisk pierwszy = pulpit.PrzyciskiWolne[1];      // [0] to wybrany „Buduj”: on jaśnieje cały czas
            Zloz(pulpit, scena, s, (pierwszy.X + 4, pierwszy.Y + 4));
            Harness.Sprawdz("kafelek pod kursorem jaśnieje", !bezMyszy.SequenceEqual(pulpit.Klatka.Dane));

            Zloz(pulpit, scena, s);
            byte[] bezDucha = (byte[])pulpit.Klatka.Dane.Clone();
            Klik(s, "b:namiot");
            Zloz(pulpit, scena, s);
            Harness.Sprawdz("duch budowli jest widoczny", !bezDucha.SequenceEqual(pulpit.Klatka.Dane));

            for (int x = -3; x <= 3; x++)
            {
                (int ex, int ey) = ScenaWolna.NaEkran(x + 0.5, 2.5, s.X, s.Y);
                (double wx, double wy) = ScenaWolna.NaSwiat(ex, ey, s.X, s.Y);
                Harness.Sprawdz($"piksel środka kafla {x},2 wraca na ten kafel",
                                (int)Math.Floor(wx) == x && (int)Math.Floor(wy) == 2);
            }
        }
    }
}
