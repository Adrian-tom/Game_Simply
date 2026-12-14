using System.Linq;
using System.Reflection;
using GraSimply.Logika;
using GraSimply.Logika.Wolny;

namespace GraSimply.Testy
{
    /// <summary>Pochodzenie we wspomnieniu przy pierwszym ognisku i cechy z wydarzeń.</summary>
    public static class TestyPochodzenia
    {
        public static void Uruchom()
        {
            Harness.Grupa("Pochodzenie i cechy");
            Wspomnienie();
            WyborPochodzenia();
            DrugieOgnisko();
            Opisy();
            Zapis();
            Zabojca();
            Twardziel();
            Niezlomny();
            Zbieracz();
            Budowniczy();
            Kupiec();
            Opiekun();
            NocnyMarek();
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

        private static void PostawOgnisko(SwiatWolny s, int x, int y)
        {
            s.Plecak["drewno"] = 5;
            s.Plecak["kamien"] = 3;
            Harness.Sprawdz($"ognisko staje na ({x},{y})", s.PostawNa("ognisko", x, y));
        }

        private static SwiatWolny ZeWspomnieniem()
        {
            SwiatWolny s = Swiat();
            PostawOgnisko(s, 2, 2);
            return s;
        }

        private static void Wspomnienie()
        {
            SwiatWolny s = Swiat();
            Harness.Rowne("przed ogniskiem nie ma wspomnień", 0, s.WspomnieniaDoWyboru.Count);
            PostawOgnisko(s, 2, 2);
            Harness.Rowne("pierwsze ognisko daje 3 wspomnienia", 3, s.WspomnieniaDoWyboru.Count);
            Harness.Rowne("wspomnienia są różne", 3, s.WspomnieniaDoWyboru.Distinct().Count());
            Harness.Sprawdz("wspomnienia to znane pochodzenia", s.WspomnieniaDoWyboru.All(k => SwiatWolny.KolejnoscPochodzen.Contains(k)));
            Harness.Rowne("jest 12 pochodzeń", 12, SwiatWolny.KolejnoscPochodzen.Length);
            Harness.Sprawdz("wspomnienie trafia do dziennika", s.Dziennik.Any(d => d.Contains("wspomnie")));

            // Ta sama gra, ten sam seed: te same trzy.
            SwiatWolny t = ZeWspomnieniem();
            Harness.RowneCiagi("losowanie zależy od seedu", s.WspomnieniaDoWyboru, t.WspomnieniaDoWyboru);
        }

        private static void WyborPochodzenia()
        {
            SwiatWolny s = ZeWspomnieniem();
            string spoza = SwiatWolny.KolejnoscPochodzen.First(k => !s.WspomnieniaDoWyboru.Contains(k));
            Harness.Sprawdz("wybór spoza listy jest odrzucony", !s.WybierzPochodzenie(spoza));
            Harness.Sprawdz("odrzucony wybór nic nie ustawia", s.Obozowisko.Pochodzenie == null && s.WspomnieniaDoWyboru.Count == 3);
            Harness.Sprawdz("nieznany klucz odrzucony", !s.WybierzPochodzenie("kosmita"));

            // Żołnierz: siła i kondycja +1, maks. HP +12, biegłość zastraszanie.
            SwiatWolny z = Swiat();
            z.WspomnieniaDoWyboru.AddRange(new[] { "zolnierz", "szlachcic", "sierota" });
            double hpPrzed = z.MaxHp;
            Harness.Sprawdz("wybór żołnierza przyjęty", z.WybierzPochodzenie("zolnierz"));
            Harness.Rowne("siła +1", 11, z.Atr("sila"));
            Harness.Rowne("kondycja +1", 11, z.Atr("kondycja"));
            // kondycja +1 daje 3 HP, pochodzenie 12.
            Harness.BliskoSiebie("maks. HP +12 (i +3 za kondycję)", hpPrzed + 15.0, z.MaxHp);
            Harness.Rowne("pochodzenie ustawione", "zolnierz", z.Obozowisko.Pochodzenie);
            Harness.Rowne("lista wspomnień wyczyszczona", 0, z.WspomnieniaDoWyboru.Count);
            Harness.Sprawdz("biegłość zastraszanie", z.Obozowisko.BiegleSkille.Contains("zastraszanie"));
            Harness.Sprawdz("drugi wybór odrzucony", !z.WybierzPochodzenie("zolnierz"));

            // Złoto, surowce i karma.
            SwiatWolny sz = Swiat();
            sz.WspomnieniaDoWyboru.AddRange(new[] { "szlachcic", "pustelnik", "przestepca" });
            int zloto = sz.Obozowisko.Zloto;
            sz.WybierzPochodzenie("szlachcic");
            Harness.Rowne("szlachcic: złoto +40", zloto + 40, sz.Obozowisko.Zloto);
            Harness.Rowne("szlachcic: charyzma +2", 12, sz.Atr("charyzma"));

            SwiatWolny pu = Swiat();
            pu.WspomnieniaDoWyboru.AddRange(new[] { "pustelnik", "szlachcic", "sierota" });
            int ziola = pu.Obozowisko.Surowce.Wez("ziola");
            pu.WybierzPochodzenie("pustelnik");
            Harness.Rowne("pustelnik: zioła +3", ziola + 3, pu.Obozowisko.Surowce.Wez("ziola"));

            SwiatWolny pr = Swiat();
            pr.WspomnieniaDoWyboru.AddRange(new[] { "przestepca", "szlachcic", "sierota" });
            int karma = pr.Obozowisko.Karma;
            pr.WybierzPochodzenie("przestepca");
            Harness.Rowne("przestępca: karma -1", karma - 1, pr.Obozowisko.Karma);

            SwiatWolny ak = Swiat();
            ak.WspomnieniaDoWyboru.AddRange(new[] { "akolita", "szlachcic", "sierota" });
            karma = ak.Obozowisko.Karma;
            ak.WybierzPochodzenie("akolita");
            Harness.Rowne("akolita: karma +2", karma + 2, ak.Obozowisko.Karma);

            Harness.Sprawdz("bez wspomnień wybór odrzucony", !Swiat().WybierzPochodzenie("zolnierz"));
        }

        private static void DrugieOgnisko()
        {
            SwiatWolny s = ZeWspomnieniem();
            s.WybierzPochodzenie(s.WspomnieniaDoWyboru[0]);
            s.Budowle.Clear();
            PostawOgnisko(s, 4, 4);
            Harness.Rowne("drugie ognisko po zniszczeniu pierwszego nie daje wspomnień", 0, s.WspomnieniaDoWyboru.Count);

            // Także gdy pierwszy wybór jeszcze nie zapadł.
            SwiatWolny t = ZeWspomnieniem();
            t.Budowle.Clear();
            PostawOgnisko(t, 4, 4);
            Harness.Rowne("nie losuje się drugi raz, lista zostaje", 3, t.WspomnieniaDoWyboru.Count);

            // Flaga przeżywa zapis: po wczytaniu nowe ognisko znów nic nie daje.
            SwiatWolny w = SwiatWolny.ZZapisu(s.DoZapisu());
            w.Budowle.Clear();
            PostawOgnisko(w, 2, 2);
            Harness.Rowne("po wczytaniu wspomnienie nie wraca", 0, w.WspomnieniaDoWyboru.Count);
        }

        private static void Opisy()
        {
            foreach (string k in SwiatWolny.KolejnoscPochodzen)
            {
                string opis = SwiatWolny.OpisPochodzenia(k);
                Harness.Sprawdz($"opis pochodzenia {k} nie jest pusty", !string.IsNullOrEmpty(opis));
                Harness.Sprawdz($"opis {k} nie obiecuje many ani mikstur", !opis.Contains("mana") && !opis.Contains("mikstur") && !opis.Contains("Atak"));
            }
            Harness.Sprawdz("opis żołnierza ma nazwę i skutki", SwiatWolny.OpisPochodzenia("zolnierz").Contains("Żołnierz")
                            && SwiatWolny.OpisPochodzenia("zolnierz").Contains("+12"));
        }

        private static void Zapis()
        {
            SwiatWolny s = ZeWspomnieniem();
            s.ZdarzenieCechy("zabici", 7);
            SwiatWolny w = SwiatWolny.ZZapisu(s.DoZapisu());
            Harness.RowneCiagi("zapis pamięta wspomnienia do wyboru", s.WspomnieniaDoWyboru, w.WspomnieniaDoWyboru);
            Harness.Rowne("zapis pamięta licznik", 7, w.LicznikZdarzen("zabici"));
            Harness.Sprawdz("zapis ma linię licznika", s.DoZapisu().Contains("\nlicznik\tzabici\t7"));

            w.WybierzPochodzenie(w.WspomnieniaDoWyboru[0]);
            string wybrane = w.Obozowisko.Pochodzenie;
            SwiatWolny v = SwiatWolny.ZZapisu(w.DoZapisu());
            Harness.Rowne("zapis pamięta pochodzenie", wybrane, v.Obozowisko.Pochodzenie);
            Harness.Rowne("zapis pamięta pustą listę", 0, v.WspomnieniaDoWyboru.Count);
            Harness.Rowne("zapis wczytanego świata jest taki sam", w.DoZapisu(), v.DoZapisu());
        }

        private static void Cecha(SwiatWolny s, string klucz, string licznik, int prog, string opis)
        {
            s.ZdarzenieCechy(licznik, prog - 1);
            Harness.Sprawdz($"{klucz}: tuż przed progiem cechy nie ma", !s.Obozowisko.Cechy.Contains(klucz));
            s.ZdarzenieCechy(licznik, 1);
            Harness.Sprawdz($"{klucz}: próg daje cechę", s.Obozowisko.Cechy.Contains(klucz));
            Harness.Sprawdz($"{klucz}: wpis w dzienniku", s.Dziennik.Any(d => d.Contains("cech")));
            s.ZdarzenieCechy(licznik, 10);
            Harness.Rowne($"{klucz}: cecha tylko raz", 1, s.Obozowisko.Cechy.Count(c => c == klucz));
        }

        private static void Zabojca()
        {
            SwiatWolny s = Swiat();
            var cel = new Wrog { Typ = TypWroga.Slugus, X = 3, Y = 3, Hp = 10, MaxHp = 10 };
            double przed = s.MnoznikObrazen(cel);
            Cecha(s, "zabojca", "zabici", 50, "");
            Harness.BliskoSiebie("zabójca: obrażenia +10%", przed * 1.1, s.MnoznikObrazen(cel));

            // Prawdziwe zabicie liczy się do progu.
            SwiatWolny k = Swiat();
            for (int i = 0; i < 3; i++)
            {
                var w = new Wrog { Typ = TypWroga.Slugus, X = 3, Y = 3, Hp = 10, MaxHp = 10 };
                k.Wrogowie.Add(w);
                Prywatna(k, "ZadajWrogowi", w, 9999.0, false, true);
            }
            Harness.Rowne("zabici wrogowie zwiększają licznik", 3, k.LicznikZdarzen("zabici"));
        }

        private static void Twardziel()
        {
            SwiatWolny s = Swiat();
            double przed = s.MaxHp;
            for (int i = 0; i < 4; i++)
            {
                Prywatna(s, "Swit");
            }
            Harness.Sprawdz("twardziel: 4 noce to jeszcze nie to", !s.Obozowisko.Cechy.Contains("twardziel"));
            Prywatna(s, "Swit");
            Harness.Sprawdz("twardziel: 5 nocy bez śmierci", s.Obozowisko.Cechy.Contains("twardziel"));
            Harness.BliskoSiebie("twardziel: maks. HP +18", przed + 18.0, s.MaxHp);

            // Śmierć przerywa serię i noc ze śmiercią się nie liczy.
            SwiatWolny t = Swiat();
            for (int i = 0; i < 4; i++)
            {
                Prywatna(t, "Swit");
            }
            t.Godzina = 23.0;
            Prywatna(t, "Smierc");
            Prywatna(t, "Swit");
            Prywatna(t, "Swit");
            Harness.Rowne("noc ze śmiercią się nie liczy", 5, t.LicznikZdarzen("noce"));
            Harness.Sprawdz("twardziel: śmierć zeruje serię", !t.Obozowisko.Cechy.Contains("twardziel"));
            Harness.Rowne("licznik zgonów rośnie", 1, t.LicznikZdarzen("smierci"));
        }

        private static void Niezlomny()
        {
            SwiatWolny s = Swiat();
            double przed = s.MnoznikRan();
            for (int i = 0; i < 9; i++)
            {
                Prywatna(s, "Smierc");
            }
            Harness.Sprawdz("niezłomny: 9 śmierci to za mało", !s.Obozowisko.Cechy.Contains("niezlomny"));
            Prywatna(s, "Smierc");
            Harness.Sprawdz("niezłomny: 10 śmierci", s.Obozowisko.Cechy.Contains("niezlomny"));
            Harness.BliskoSiebie("niezłomny: rany -10%", przed * 0.9, s.MnoznikRan());
            Harness.Rowne("niezłomny: tylko raz", 1, s.Obozowisko.Cechy.Count(c => c == "niezlomny"));
        }

        private static void Zbieracz()
        {
            SwiatWolny s = Swiat();
            Cecha(s, "zbieracz", "zbiory", 200, "");

            // Bez cechy zbiór daje plon z tabeli; z cechą co piąty +1 sztuka.
            SwiatWolny a = Swiat();
            SwiatWolny b = Swiat();
            b.Obozowisko.Cechy.Add("zbieracz");
            Obiekt drzewo = SwiatWolny.Zbiory.First().Key;
            int plon = SwiatWolny.Zbiory[drzewo].Plon.First().Value;
            string surowiec = SwiatWolny.Zbiory[drzewo].Plon.First().Key;
            int a0 = a.Ile(surowiec), b0 = b.Ile(surowiec);
            for (int i = 0; i < 10; i++)
            {
                a.ZbiorCech(SwiatWolny.Zbiory[drzewo]);
                b.ZbiorCech(SwiatWolny.Zbiory[drzewo]);
            }
            Harness.Rowne("zbieracz: bez cechy brak dodatku", a0, a.Ile(surowiec));
            Harness.Rowne("zbieracz: 10 zbiorów to 2 dodatkowe sztuki", b0 + 2, b.Ile(surowiec));
        }

        private static void Budowniczy()
        {
            SwiatWolny s = Swiat();
            Cecha(s, "budowniczy", "budowle", 10, "");
            Harness.BliskoSiebie("budowniczy: praca bohatera +15%", 1.15, s.MnoznikPracyBohatera());
            Harness.BliskoSiebie("bez cechy praca bez zmian", 1.0, Swiat().MnoznikPracyBohatera());
        }

        private static void Kupiec()
        {
            SwiatWolny a = Swiat();
            SwiatWolny b = Swiat();
            string partner = SwiatWolny.Partnerzy[0].Id;
            string r = SwiatWolny.CenySurowcow.Keys.OrderByDescending(k => SwiatWolny.CenySurowcow[k]).First();
            int sprzedaz = a.Cena(partner, r), kupno = a.Cena(partner, r, kupno: true);
            Cecha(b, "kupiec", "karawany", 5, "");
            Harness.Sprawdz("kupiec: sprzedaż o 5% drożej", b.Cena(partner, r) >= sprzedaz);
            Harness.Sprawdz("kupiec: kupno o 5% taniej", b.Cena(partner, r, kupno: true) <= kupno);
            Harness.BliskoSiebie("kupiec: mnożnik sprzedaży", 1.05, b.MnoznikCenKupca(false));
            Harness.BliskoSiebie("kupiec: mnożnik kupna", 0.95, b.MnoznikCenKupca(true));
            Harness.BliskoSiebie("bez cechy ceny bez zmian", 1.0, a.MnoznikCenKupca(false));
        }

        private static void Opiekun()
        {
            SwiatWolny s = Swiat();
            string uzupelnij = "x";
            s.Obozowisko.Osadnicy.Clear();
            for (int i = 0; i < 7; i++)
            {
                s.Obozowisko.Osadnicy.Add(new Osadnik { Imie = uzupelnij + i, Zajecie = "bezczynny", Morale = 60.0 });
            }
            s.SprawdzCechy();
            Harness.Sprawdz("opiekun: 7 osadników to za mało", !s.Obozowisko.Cechy.Contains("opiekun"));
            s.Obozowisko.Osadnicy.Add(new Osadnik { Imie = "ostatni", Zajecie = "bezczynny", Morale = 60.0 });
            s.SprawdzCechy();
            Harness.Sprawdz("opiekun: 8 osadników naraz", s.Obozowisko.Cechy.Contains("opiekun"));
            s.SprawdzCechy();
            Harness.Rowne("opiekun: tylko raz", 1, s.Obozowisko.Cechy.Count(c => c == "opiekun"));
        }

        private static void NocnyMarek()
        {
            SwiatWolny s = Swiat();
            Harness.BliskoSiebie("bez cechy odpoczynek bez zmian", 1.0, s.MnoznikOdpoczynkuCech());
            for (int i = 0; i < 9; i++)
            {
                Prywatna(s, "Swit");
            }
            Harness.Sprawdz("nocny marek: 9 nocy to za mało", !s.Obozowisko.Cechy.Contains("nocny_marek"));
            Prywatna(s, "Swit");
            Harness.Sprawdz("nocny marek: 10 nocy", s.Obozowisko.Cechy.Contains("nocny_marek"));
            s.Godzina = 8.0;
            Harness.BliskoSiebie("nocny marek: w dzień bez zmian", 1.0, s.MnoznikOdpoczynkuCech());
            s.Godzina = 23.0;
            Harness.BliskoSiebie("nocny marek: nocą 25% szybciej", 1.25, s.MnoznikOdpoczynkuCech());
        }
    }
}
