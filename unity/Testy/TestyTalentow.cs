using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GraSimply.Logika;
using GraSimply.Logika.Wolny;

namespace GraSimply.Testy
{
    /// <summary>Talenty bohatera Przetrwania: wykup, blokady i efekty w czasie rzeczywistym.</summary>
    public static class TestyTalentow
    {
        public static void Uruchom()
        {
            Harness.Grupa("Talenty Przetrwania");
            Dane();
            Wykup();
            Efekty();
            Handel();
            Osada();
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

        private static void Dane()
        {
            Harness.Rowne("sześć gałęzi", 6, Talenty.Galezie.Length);
            Harness.Sprawdz("w każdej gałęzi pięć węzłów", Talenty.Galezie.All(g => g.Wezly.Length == 5));
            Harness.Rowne("próg poziomu węzła 3", 4, Talenty.ProgPoziomu[3]);
            Harness.Rowne("próg poziomu węzła 5", 10, Talenty.ProgPoziomu[5]);
            Harness.Rowne("pierwsza gałąź to wojaczka", "wojaczka", Talenty.Galezie[0].Id);
            Harness.Rowne("pierwszy węzeł to twarda skóra", "twarda_skora", Talenty.Galezie[0].Wezly[0].Klucz);
        }

        private static void Wykup()
        {
            SwiatWolny s = Swiat();
            Harness.Sprawdz("wykup bez punktu odrzucony", !s.WykupTalent("twarda_skora"));
            Harness.Rowne("powód: brak punktów", "brak punktów", s.PowodTalentu("twarda_skora"));
            Harness.Sprawdz("talent się nie pojawia", !s.Obozowisko.MaTalent("twarda_skora"));

            s.Obozowisko.PunktyTalentow = 5;
            Harness.Sprawdz("2. węzeł bez 1. odrzucony", !s.WykupTalent("kontra"));
            Harness.Rowne("powód: poprzedni", "wymaga poprzedniego", s.PowodTalentu("kontra"));
            Harness.Rowne("punkty nie znikają po odmowie", 5, s.Obozowisko.PunktyTalentow);

            Harness.Sprawdz("nieznany talent odrzucony", !s.WykupTalent("nie_ma_takiego"));
            Harness.Sprawdz("1. węzeł do wykupienia", s.PowodTalentu("twarda_skora") == null);
            Harness.Sprawdz("wykup 1. węzła działa", s.WykupTalent("twarda_skora"));
            Harness.Rowne("wykup zabiera punkt", 4, s.Obozowisko.PunktyTalentow);
            Harness.Sprawdz("talent jest na liście", s.Obozowisko.MaTalent("twarda_skora"));
            Harness.Sprawdz("wykup do dziennika", s.Dziennik.Any(d => d.Contains("Twarda skóra")));
            Harness.Sprawdz("drugi raz ten sam odrzucony", !s.WykupTalent("twarda_skora"));
            Harness.Rowne("powód: już masz", "już masz", s.PowodTalentu("twarda_skora"));
            Harness.Rowne("punkt nie znika po drugim wykupie", 4, s.Obozowisko.PunktyTalentow);

            Harness.Sprawdz("2. węzeł po 1. działa", s.WykupTalent("kontra"));
            Harness.Sprawdz("3. węzeł przed 4. poziomem odrzucony", !s.WykupTalent("zabojca_potworow"));
            Harness.Rowne("powód: od poziomu 4", "od poziomu 4", s.PowodTalentu("zabojca_potworow"));
            Harness.Rowne("punkty po dwóch wykupach", 3, s.Obozowisko.PunktyTalentow);
            s.Obozowisko.Poziom = 4;
            Harness.Sprawdz("3. węzeł od poziomu 4", s.WykupTalent("zabojca_potworow"));

            // Gałąź Umysł jest zablokowana, a punkt zostaje.
            SwiatWolny u = Swiat();
            u.Obozowisko.PunktyTalentow = 3;
            u.Obozowisko.Poziom = 11;
            Harness.Sprawdz("Umysł odrzucony", !u.WykupTalent("wewnetrzny_glos"));
            Harness.Sprawdz("powód Umysłu mówi o rozmowach", (u.PowodTalentu("wewnetrzny_glos") ?? "").Contains("rozmów"));
            Harness.Rowne("punkt po odmowie Umysłu", 3, u.Obozowisko.PunktyTalentow);
            Harness.Sprawdz("Umysł nie trafia na listę", !u.Obozowisko.MaTalent("wewnetrzny_glos"));
        }

        private static void Efekty()
        {
            // Twarda skóra: rany -10%.
            SwiatWolny s = Swiat();
            Harness.BliskoSiebie("bez talentu rany bez zmian", 1.0, s.MnoznikRan());
            s.Obozowisko.Talenty.Add("twarda_skora");
            Harness.BliskoSiebie("twarda skóra: rany -10%", 0.9, s.MnoznikRan(), 1e-9);

            // Zabójca potworów: +20% przeciw wojownikom i magom, nie przeciw reszcie.
            var wojownik = new Wrog { Typ = TypWroga.Wojownik, Hp = 10, MaxHp = 10 };
            var mag = new Wrog { Typ = TypWroga.Mag, Hp = 10, MaxHp = 10 };
            var slugus = new Wrog { Typ = TypWroga.Slugus, Hp = 10, MaxHp = 10 };
            s.Obozowisko.Talenty.Add("zabojca_potworow");
            Harness.BliskoSiebie("zabójca: wojownik +20%", 1.2, s.MnoznikObrazen(wojownik), 1e-9);
            Harness.BliskoSiebie("zabójca: mag +20%", 1.2, s.MnoznikObrazen(mag), 1e-9);
            Harness.BliskoSiebie("zabójca: sługus bez zmian", 1.0, s.MnoznikObrazen(slugus), 1e-9);

            // Nieustępliwy: raz na dobę.
            SwiatWolny n = Swiat();
            Harness.Sprawdz("bez talentu nie ratuje", !n.UratujPrzedSmiercia());
            n.Obozowisko.Talenty.Add("nieustepliwy");
            Harness.Sprawdz("nieustępliwy ratuje", n.UratujPrzedSmiercia());
            Harness.Sprawdz("drugi raz tej samej doby nie ratuje", !n.UratujPrzedSmiercia());
            n.Dzien++;
            Harness.Sprawdz("następnej doby znów ratuje", n.UratujPrzedSmiercia());
            n.Dzien++;
            n.Hp = 0.0;
            Prywatna(n, "SprawdzSmierc");
            Harness.Sprawdz("ratunek w walce zostawia 1 HP", n.Hp > 0.0 && n.Hp <= 1.0 && !n.Martwy);

            // Oszczędny: głód spada o 25% wolniej.
            SwiatWolny a = Swiat(), b = Swiat();
            b.Obozowisko.Talenty.Add("oszczedny");
            a.Glod = b.Glod = 100.0;
            Prywatna(a, "UplywCzasu", 1.0);
            Prywatna(b, "UplywCzasu", 1.0);
            Harness.BliskoSiebie("bez talentu głód -1,6/h", 98.4, a.Glod, 1e-9);
            Harness.BliskoSiebie("oszczędny: głód -1,2/h", 98.8, b.Glod, 1e-9);

            // Hartowany: utrata HP z głodu o połowę mniejsza.
            SwiatWolny h0 = Swiat(), h1 = Swiat();
            h1.Obozowisko.Talenty.Add("hartowany");
            h0.Glod = h1.Glod = 0.0;
            h0.Hp = h1.Hp = 50.0;
            Prywatna(h0, "UplywCzasu", 1.0);
            Prywatna(h1, "UplywCzasu", 1.0);
            Harness.BliskoSiebie("bez talentu głód zabiera 4 HP", 46.0, h0.Hp, 1e-9);
            Harness.BliskoSiebie("hartowany: głód zabiera 2 HP", 48.0, h1.Hp, 1e-9);

            // Polowy medyk: regeneracja dwa razy szybsza.
            SwiatWolny r0 = Swiat(), r1 = Swiat();
            r1.Obozowisko.Talenty.Add("polowy_medyk");
            r0.Glod = r1.Glod = 100.0;
            r0.Hp = r1.Hp = 50.0;
            Prywatna(r0, "UplywCzasu", 1.0);
            Prywatna(r1, "UplywCzasu", 1.0);
            Harness.BliskoSiebie("bez talentu +1,5 HP/h", 51.5, r0.Hp, 1e-9);
            Harness.BliskoSiebie("polowy medyk: +3 HP/h", 53.0, r1.Hp, 1e-9);

            // Zielarz: jedzenie przywraca 30% więcej.
            SwiatWolny z0 = Swiat(), z1 = Swiat();
            z1.Obozowisko.Talenty.Add("zielarz");
            foreach (SwiatWolny w in new[] { z0, z1 })
            {
                w.Glod = 40.0;
                w.Plecak["jagody"] = 1;
                Prywatna(w, "Jedz");
            }
            Harness.BliskoSiebie("jagody dają 18", 58.0, z0.Glod, 1e-9);
            Harness.BliskoSiebie("zielarz: jagody dają 23,4", 63.4, z1.Glod, 1e-9);

            // Szósty zmysł: stojący wróg rusza z 6 kafli.
            SwiatWolny k0 = Swiat(), k1 = Swiat();
            k1.Obozowisko.Talenty.Add("szosty_zmysl");
            var w0 = new Wrog { Typ = TypWroga.Slugus, X = k0.X + 7.5, Y = k0.Y, Hp = 10, MaxHp = 10, Stan = StanWroga.Stoi };
            var w1 = new Wrog { Typ = TypWroga.Slugus, X = k1.X + 7.5, Y = k1.Y, Hp = 10, MaxHp = 10, Stan = StanWroga.Stoi };
            Prywatna(k0, "KrokWroga", w0, 0.01);
            Prywatna(k1, "KrokWroga", w1, 0.01);
            Harness.Sprawdz("bez talentu wróg z 7,5 kafla rusza", w0.Stan == StanWroga.Idzie);
            Harness.Sprawdz("szósty zmysł: z 7,5 kafla jeszcze stoi", w1.Stan == StanWroga.Stoi);
            w1.X = k1.X + 5.5;
            Prywatna(k1, "KrokWroga", w1, 0.01);
            Harness.Sprawdz("szósty zmysł: z 5,5 kafla rusza", w1.Stan == StanWroga.Idzie);

            // Kamień filozoficzny: ciosy specjalne odnawiają się o 30% szybciej.
            Harness.BliskoSiebie("bez talentu odnowienie 8 s", 8.0, Swiat().OdnowienieSpecjalnego(8.0), 1e-9);
            SwiatWolny kam = Swiat();
            kam.Obozowisko.Talenty.Add("kamien_filozoficzny");
            Harness.BliskoSiebie("kamień: odnowienie 5,6 s", 5.6, kam.OdnowienieSpecjalnego(8.0), 1e-9);

            // Zahartowany w boju: zachwianie o połowę krótsze.
            Harness.BliskoSiebie("bez talentu zachwianie 0,9", 0.9, Swiat().CzasZachwiania(0.9), 1e-9);
            SwiatWolny zah = Swiat();
            zah.Obozowisko.Talenty.Add("zahartowany_w_boju");
            Harness.BliskoSiebie("zahartowany: zachwianie 0,45", 0.45, zah.CzasZachwiania(0.9), 1e-9);

            // Kontra i mistrz kuźni.
            Harness.BliskoSiebie("riposta ×2,6", 2.6, Swiat().MnoznikRiposty, 1e-9);
            Harness.BliskoSiebie("miecz +35%", 1.35, Swiat().MnoznikMiecza, 1e-9);
            Harness.BliskoSiebie("zbroja -25%", 0.75, Swiat().MnoznikZbroi, 1e-9);
            SwiatWolny m = Swiat();
            m.Obozowisko.Talenty.Add("kontra");
            m.Obozowisko.Talenty.Add("mistrz_kuzni");
            Harness.BliskoSiebie("kontra: riposta ×3,2", 3.2, m.MnoznikRiposty, 1e-9);
            Harness.BliskoSiebie("mistrz kuźni: miecz +50%", 1.5, m.MnoznikMiecza, 1e-9);
            Harness.BliskoSiebie("mistrz kuźni: zbroja -35%", 0.65, m.MnoznikZbroi, 1e-9);

            // Strateg: wieże i strażnicy +25%.
            Harness.BliskoSiebie("bez stratega ×1", 1.0, Swiat().MnoznikStratega, 1e-9);
            SwiatWolny st = Swiat();
            st.Obozowisko.Talenty.Add("strateg");
            Harness.BliskoSiebie("strateg ×1,25", 1.25, st.MnoznikStratega, 1e-9);
            var cel = new Wrog { Typ = TypWroga.Slugus, X = 5, Y = 5, Hp = 1000, MaxHp = 1000 };
            st.Wrogowie.Add(cel);
            st.Budowle[(5, 5)] = "wieza";
            st.Budowle[(5, 3)] = "wieza";
            double przed = cel.Hp;
            Prywatna(st, "KrokObrony", 0.01);
            Harness.Sprawdz("wieża stratega zadaje 14 × 1,25 na wieżę", przed - cel.Hp >= 14.0 * 1.25 - 1e-9);
        }

        private static void Handel()
        {
            SwiatWolny a = Swiat(), b = Swiat();
            b.Obozowisko.Talenty.Add("targowanie");
            Harness.Sprawdz("targowanie: sprzedaż korzystniejsza", b.Cena("brzezie", "zelazo") > a.Cena("brzezie", "zelazo"));
            Harness.Sprawdz("targowanie: kupno tańsze", b.Cena("brzezie", "zelazo", true) < a.Cena("brzezie", "zelazo", true));

            Harness.Rowne("bez książęcego ładowność 30", 30, a.Ladownosc);
            b.Obozowisko.Talenty.Add("ksiaze_kupiecki");
            Harness.Rowne("książę kupiecki: ładowność ×2", 60, b.Ladownosc);

            Harness.BliskoSiebie("bez konwoju ryzyko 20% w 2. osadzie", 0.20, a.RyzykoKarawany(2), 1e-9);
            b.Obozowisko.Talenty.Add("konwoj");
            Harness.BliskoSiebie("konwój: ryzyko -40%", 0.12, b.RyzykoKarawany(2), 1e-9);

            // Sieć kupców: karawana wraca z 25% większą ilością złota.
            SwiatWolny c0 = Swiat(), c1 = Swiat();
            c1.Obozowisko.Talenty.Add("siec_kupcow");
            foreach (SwiatWolny w in new[] { c0, c1 })
            {
                w.Obozowisko.Zloto = 0;
                Prywatna(w, "PowrotKarawany", new Karawana { Cel = "brzezie", Wartosc = 100 });
            }
            Harness.Rowne("karawana zwraca 100 zł", 100, c0.Obozowisko.Zloto);
            Harness.Rowne("sieć kupców: 125 zł", 125, c1.Obozowisko.Zloto);
        }

        private static void Osada()
        {
            // Gospodarz: +10% produkcji (liczy ją Osada.MnoznikPracy).
            Gracz g = Swiat().Obozowisko;
            g.Chaty = 2;
            var rng = new Losowanie(1);
            Logika.Osada.ZatrudnijOsadnika(g, rng, "drwal", true);
            Osadnik o = g.Osadnicy[g.Osadnicy.Count - 1];
            double bez = Logika.Osada.MnoznikPracy(g, o);
            g.Talenty.Add("gospodarz");
            Harness.BliskoSiebie("gospodarz: +10% produkcji", bez * 1.10, Logika.Osada.MnoznikPracy(g, o), 1e-9);

            // Architekt: materiały etapów -20%, w górę.
            SwiatWolny s = Swiat();
            string klucz = SwiatWolny.Etapy.Keys.First();
            EtapBudowy e = SwiatWolny.Etapy[klucz][0];
            Harness.Rowne("bez architekta materiały bez zmian", e.Materialy.Sum(x => x.Value), s.MaterialyEtapu(e).Sum(x => x.Value));
            s.Obozowisko.Talenty.Add("architekt");
            KeyValuePair<string, int>[] tanie = s.MaterialyEtapu(e);
            bool ok = e.Materialy.Length == tanie.Length;
            for (int i = 0; ok && i < tanie.Length; i++)
            {
                ok = tanie[i].Key == e.Materialy[i].Key && tanie[i].Value == (int)Math.Ceiling(e.Materialy[i].Value * 0.8 - 1e-9);
            }
            Harness.Sprawdz("architekt: każdy materiał -20% w górę", ok);

            // Koszt na kafelku zgadza się z tym, co płacą etapy.
            SwiatWolny kb = Swiat();
            kb.BudowaZEtapami = true;
            int bezA = kb.KosztBudowli(klucz).Sum(x => x.Value);
            Harness.Rowne("bez architekta koszt to koszt całkowity", SwiatWolny.KosztCalkowity(klucz).Sum(x => x.Value), bezA);
            kb.Obozowisko.Talenty.Add("architekt");
            int zaplata = SwiatWolny.Etapy[klucz].SelectMany(et => kb.MaterialyEtapu(et)).Sum(x => x.Value);
            Harness.Rowne("architekt: koszt na kafelku = suma płatności etapów", zaplata, kb.KosztBudowli(klucz).Sum(x => x.Value));
            Harness.Sprawdz("architekt obniża pokazany koszt", zaplata < bezA);

            // Zapis: ratunek i licznik zbiorów przeżywają zapis.
            SwiatWolny zs = Swiat();
            zs.Obozowisko.Talenty.Add("nieustepliwy");
            zs.Obozowisko.Talenty.Add("tropiciel");
            zs.UratujPrzedSmiercia();
            zs.PremiaZbioru();
            SwiatWolny zw = SwiatWolny.ZZapisu(zs.DoZapisu());
            Harness.Sprawdz("po wczytaniu ratunek tej samej doby zużyty", !zw.UratujPrzedSmiercia());
            Harness.Rowne("po wczytaniu licznik zbiorów trwa (2. zbiór +1)", 1, zw.PremiaZbioru());
            Harness.Rowne("zapis z talenty_stan jest stabilny", zs.DoZapisu(), SwiatWolny.ZZapisu(zs.DoZapisu()).DoZapisu());

            // Legenda osady: +15 punktów procentowych szansy na przybysza.
            Harness.BliskoSiebie("bez legendy bez zmian", 0.0, Swiat().PremiaPrzybysza, 1e-9);
            SwiatWolny l = Swiat();
            l.Obozowisko.Talenty.Add("legenda_osady");
            Harness.BliskoSiebie("legenda: +0,15", 0.15, l.PremiaPrzybysza, 1e-9);

            // Eksperymentator i alchemik.
            Harness.BliskoSiebie("bez eksperymentatora ×1", 1.0, Swiat().TempoZlecen, 1e-9);
            SwiatWolny x = Swiat();
            x.Obozowisko.Talenty.Add("eksperymentator");
            Harness.BliskoSiebie("eksperymentator ×1,3", 1.3, x.TempoZlecen, 1e-9);

            // Tropiciel: co drugi zbiór +1 sztuka.
            SwiatWolny t0 = Swiat(), t1 = Swiat();
            t1.Obozowisko.Talenty.Add("tropiciel");
            Harness.Rowne("bez tropiciela 0 sztuk premii", 0, t0.PremiaZbioru() + t0.PremiaZbioru());
            Harness.Rowne("tropiciel: 1. zbiór bez premii", 0, t1.PremiaZbioru());
            Harness.Rowne("tropiciel: 2. zbiór +1", 1, t1.PremiaZbioru());
            Harness.Rowne("tropiciel: 3. zbiór bez premii", 0, t1.PremiaZbioru());
            Harness.Rowne("tropiciel: 4. zbiór +1", 1, t1.PremiaZbioru());
        }
    }
}
