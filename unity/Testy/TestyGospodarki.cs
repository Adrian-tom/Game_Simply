using System.Collections.Generic;
using System.Linq;
using GraSimply.Grafika;
using GraSimply.Grafika.Wolny;
using GraSimply.Logika;
using GraSimply.Logika.Wolny;

namespace GraSimply.Testy
{
    /// <summary>Gospodarka miasta z gry fabularnej: żelazo i deski, badania, handel z karawanami, utrzymanie.</summary>
    public static class TestyGospodarki
    {
        public static void Uruchom()
        {
            Harness.Grupa("Gospodarka: produkcja, badania, handel, utrzymanie");
            Produkcja();
            Badan();
            Handel();
            Utrzymanie();
            Zapis();
            Panele();
        }

        private static SwiatWolny Swiat(int szczebel = 2)
        {
            var s = new SwiatWolny(42) { WalkaWlaczona = true, BudowaZEtapami = true, Godzina = 9.0, ObozZalozony = true };
            s.Szczebel = szczebel;
            s.Budowle[(-10, -10)] = "ognisko";
            s.Budowle[(-12, -10)] = "chata";
            s.Budowle[(-14, -10)] = "chata";
            s.Obozowisko.Surowce["zywnosc"] = 200;
            return s;
        }

        private static Osadnik Osadnik(SwiatWolny s, string zajecie)
        {
            var o = new Osadnik { Imie = "Os" + s.Obozowisko.Osadnicy.Count, Zajecie = "bezczynny", Morale = 70 };
            s.Obozowisko.Osadnicy.Add(o);
            s.Postacie.Add(new PostacOsadnika { O = o, Plan = new[] { BlokPlanu.Praca, BlokPlanu.Praca, BlokPlanu.Praca, BlokPlanu.Odpoczynek } });
            s.Wybrany = s.Obozowisko.Osadnicy.Count - 1;
            s.Aktualizuj(0.02, new Wejscie { Klik = "z:" + zajecie });
            return o;
        }

        private static void Stawiaj(SwiatWolny s, string klucz, int x)
        {
            s.Budowle[(x, 30)] = klucz;
            s.PrzeliczMiejsca();
        }

        private static void Doby(SwiatWolny s, int ile)
        {
            for (int i = 0; i < ile; i++)
            {
                s.Godzina = 23.999;
                s.Aktualizuj(0.1, new Wejscie());
            }
        }

        private static void Produkcja()
        {
            SwiatWolny s = Swiat();
            Stawiaj(s, "huta", 20);
            Stawiaj(s, "tartak", 22);
            Harness.Rowne("huta na mapie to poziom 1", 1, s.Obozowisko.PoziomBudynku("huta"));
            Osadnik hutnik = Osadnik(s, "hutnik");
            Osadnik tracz = Osadnik(s, "tracz");
            Harness.Rowne("osadnik zostaje hutnikiem", "hutnik", hutnik.Zajecie);
            Harness.Rowne("osadnik zostaje traczem", "tracz", tracz.Zajecie);
            s.Obozowisko.Surowce["ruda"] = 40;
            s.Obozowisko.Surowce["drewno"] = 40;
            Doby(s, 3);
            Harness.Sprawdz("hutnik wytapia żelazo do magazynu", s.Obozowisko.Surowce.Wez("zelazo") > 0);
            Harness.Sprawdz("tracz robi deski do magazynu", s.Obozowisko.Surowce.Wez("deski") > 0);
            int deski = s.Obozowisko.Surowce.Wez("deski");
            Harness.Rowne("deski z magazynu liczą się do budowy", deski, s.Razem("deska"));
            Harness.Rowne("żelazo z magazynu liczy się do budowy", s.Obozowisko.Surowce.Wez("zelazo"), s.Razem("zelazo"));
        }

        private static void Badan()
        {
            SwiatWolny s = Swiat();
            Harness.Sprawdz("huta czeka na badanie", s.PowodBudowy("huta", 2, 2).Contains("zbadaj"));
            Harness.Sprawdz("karawanseraj czeka na badanie", s.PowodBudowy("karawanseraj", 2, 2).Contains("zbadaj"));
            Harness.Sprawdz("tartak działa bez badań, jak dotąd", !(s.PowodBudowy("tartak", 2, 2) ?? "").Contains("zbadaj"));
            s.Aktualizuj(0.02, new Wejscie { Klik = "n:otworz" });
            Harness.Sprawdz("bez skryptorium badań nie ma", !s.BadaniaOtwarte);

            Stawiaj(s, "skryptorium", 20);
            Osadnik(s, "badacz");
            Harness.Sprawdz("kafelek badań pojawia się ze skryptorium", KafelkiWolne.Z(s).Akcje.Any(a => a.Id == "n:otworz"));
            s.Aktualizuj(0.02, new Wejscie { Klik = "n:otworz" });
            Harness.Sprawdz("panel badań jest otwarty", s.BadaniaOtwarte && s.PanelOtwarty && WidokWolny.Panel(s)[0] == "BADANIA");
            Harness.Sprawdz("panel pokazuje projekty", KafelkiWolne.Z(s).Decyzje.Any(d => d.Id == "n:obrobka_drewna"));
            s.Aktualizuj(0.02, new Wejscie { Klik = "n:obrobka_drewna" });
            Harness.Rowne("klik wybiera projekt", "obrobka_drewna", Badania.Stan(s.Obozowisko).Aktualny);
            Harness.Sprawdz("podpowiedź mówi o badaniach", WidokWolny.Podpowiedz(s).Contains("projekt"));
            Harness.Sprawdz("opis badań nie obiecuje limitu chat", SwiatWolny.EfektyWPrzetrwaniu("osadnictwo").All(e => !e.Contains("chat")));
            Harness.Sprawdz("opis badania huty mówi o hucie", SwiatWolny.EfektyWPrzetrwaniu("wytop").Contains("budowa: huta"));
            Doby(s, 6);
            Harness.Sprawdz("badacz kończy projekt", Badania.Zrobione(s.Obozowisko).Contains("obrobka_drewna"));

            SwiatWolny z = Swiat();
            Badania.Stan(z.Obozowisko).Zrobione.Add("wytop");
            Harness.Sprawdz("po badaniu huta jest dostępna", !(z.PowodBudowy("huta", 2, 2) ?? "").Contains("zbadaj"));
        }

        private static void Handel()
        {
            SwiatWolny s = Swiat();
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:otworz" });
            Harness.Sprawdz("bez karawanseraju handlu nie ma", !s.HandelOtwarty);
            Stawiaj(s, "karawanseraj", 20);
            Harness.Rowne("jeden karawanseraj to jeden wóz", 1, s.WozyKarawanseraju);
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:otworz" });
            Harness.Sprawdz("panel handlu jest otwarty", s.HandelOtwarty && WidokWolny.Panel(s)[0] == "HANDEL");
            Harness.Rowne("do wyboru trzy osady", SwiatWolny.Partnerzy.Length, KafelkiWolne.Z(s).Decyzje.Count);

            Harness.Sprawdz("Brzezie płaci za żelazo więcej niż za drewno", s.Cena("brzezie", "zelazo") > s.Cena("brzezie", "drewno"));
            Harness.Sprawdz("kupno jest droższe od sprzedaży", s.Cena("brzezie", "zelazo", kupno: true) > s.Cena("brzezie", "zelazo"));

            s.Obozowisko.Surowce["drewno"] = 25;
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:p:brzezie" });
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:+:drewno" });
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:+:drewno" });
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:+:drewno" });
            Harness.Rowne("ładunek nie przekracza zapasu", 25, s.Ladunek.Wez("drewno"));
            int wartosc = s.WartoscLadunku;
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:wyslij" });
            Harness.Rowne("karawana jest w drodze", 1, s.Karawany.Count);
            Harness.Rowne("towar zszedł z magazynu", 0, s.Obozowisko.Surowce.Wez("drewno"));
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:p:brzezie" });
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:+:zywnosc" });
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:wyslij" });
            Harness.Rowne("drugi wóz nie wyjedzie z jednego karawanseraju", 1, s.Karawany.Count);

            int zloto = s.Obozowisko.Zloto;
            Doby(s, 3);
            Harness.Rowne("karawana wraca po trzech dobach", 0, s.Karawany.Count);
            Harness.Sprawdz("karawana przywozi złoto", s.Obozowisko.Zloto > zloto && s.Obozowisko.Zloto <= zloto + wartosc);
            Harness.Sprawdz("dziennik mówi o powrocie", s.Dziennik.Any(l => l.Contains("Karawana wraca")));

            SwiatWolny z = Swiat();
            Stawiaj(z, "karawanseraj", 20);
            z.Obozowisko.Surowce["zelazo"] = 30;
            z.Aktualizuj(0.02, new Wejscie { Klik = "t:otworz" });
            z.Aktualizuj(0.02, new Wejscie { Klik = "t:p:brzezie" });
            z.Aktualizuj(0.02, new Wejscie { Klik = "t:+:zelazo" });
            z.Aktualizuj(0.02, new Wejscie { Klik = "t:zakup" });
            Harness.Rowne("zamówienie powrotne", "zywnosc", z.ZakupHandlu);
            z.Aktualizuj(0.02, new Wejscie { Klik = "t:wyslij" });
            z.Karawany[0].Ryzyko = 0;
            int jedzenie = z.Obozowisko.Surowce.Wez("zywnosc");
            Doby(z, 3);
            Harness.Sprawdz("karawana przywozi zamówiony towar", z.Obozowisko.Surowce.Wez("zywnosc") > jedzenie - 30);
        }

        private static void Utrzymanie()
        {
            SwiatWolny oboz = Swiat(0);
            Stawiaj(oboz, "tartak", 20);
            Doby(oboz, 2);
            Harness.Sprawdz("obóz nie płaci za budynki", !oboz.Dziennik.Any(l => l.Contains("utrzymanie")));

            SwiatWolny wies = Swiat(1);
            Stawiaj(wies, "tartak", 20);
            wies.Obozowisko.Zloto = 10;
            Doby(wies, 1);
            Harness.Rowne("wioska płaci utrzymanie w złocie", 10 - Oboz.UtrzymanieDzienne(wies.Obozowisko), wies.Obozowisko.Zloto);
            wies.Obozowisko.Zloto = 0;
            Doby(wies, 1);
            Harness.Sprawdz("brak złota na utrzymanie widać w dzienniku", wies.Dziennik.Any(l => l.Contains("utrzymanie")));
            Harness.Rowne("pasek stanu pokazuje złoto", wies.Obozowisko.Zloto, WidokWolny.Hud(wies).Zloto);
        }

        private static void Zapis()
        {
            SwiatWolny s = Swiat();
            Stawiaj(s, "karawanseraj", 20);
            Stawiaj(s, "skryptorium", 22);
            s.Obozowisko.Zloto = 77;
            s.Obozowisko.Surowce["drewno"] = 30;
            Badania.Stan(s.Obozowisko).Zrobione.Add("wytop");
            Badania.Stan(s.Obozowisko).Aktualny = "handel";
            Badania.Stan(s.Obozowisko).Postep["handel"] = 12.5;
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:otworz" });
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:p:port_veldmar" });
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:+:drewno" });
            s.Aktualizuj(0.02, new Wejscie { Klik = "t:wyslij" });
            SwiatWolny w = SwiatWolny.ZZapisu(s.DoZapisu());
            Harness.Rowne("zapis pamięta złoto", 77, w.Obozowisko.Zloto);
            Harness.Sprawdz("zapis pamięta zbadane", Badania.Zrobione(w.Obozowisko).Contains("wytop"));
            Harness.Rowne("zapis pamięta bieżący projekt", "handel", Badania.Stan(w.Obozowisko).Aktualny);
            Harness.BliskoSiebie("zapis pamięta postęp", 12.5, Badania.Stan(w.Obozowisko).Postep["handel"]);
            Harness.Rowne("zapis pamięta karawanę", 1, w.Karawany.Count);
            Harness.Rowne("zapis pamięta ceny", s.Cena("port_veldmar", "deski"), w.Cena("port_veldmar", "deski"));
        }

        private static void Panele()
        {
            SwiatWolny s = Swiat();
            Stawiaj(s, "karawanseraj", 20);
            Stawiaj(s, "skryptorium", 22);
            foreach (string r in SwiatWolny.CenySurowcow.Keys)
            {
                s.Obozowisko.Surowce[r] = 30;     // pełny magazyn: najgorszy przypadek dla panelu
            }
            var pulpit = new Pulpit();
            var scena = new ScenaWolna();
            foreach (string[] kroki in new[]
                     {
                         new[] { "t:otworz" }, new[] { "t:otworz", "t:p:brzezie" }, new[] { "n:otworz" },
                     })
            {
                SwiatWolny k = SwiatWolny.ZZapisu(s.DoZapisu());
                k.Szczebel = s.Szczebel;
                foreach (string id in kroki)
                {
                    k.Aktualizuj(0.02, new Wejscie { Klik = id });
                }
                List<Napis> napisy = pulpit.ZlozWolny(scena, k, 1.0, WidokWolny.Hud(k), WidokWolny.Plecak(k), WidokWolny.Dziennik(k),
                                                     WidokWolny.Podpowiedz(k), WidokWolny.Panel(k), KafelkiWolne.Z(k), null);
                string co = string.Join(" ", kroki);
                List<Przycisk> b = pulpit.PrzyciskiWolne.Where(p => p.Klawisz != PulpitWolny.TloPanelu).ToList();
                Harness.Sprawdz($"{co}: przyciski mieszczą się na ekranie", b.All(p => p.Y >= 0 && p.Y + p.Wys <= 720 && p.X + p.Szer <= 1280));
                Harness.Sprawdz($"{co}: przyciski nie nachodzą na siebie", b.All(p => !b.Any(i => i != p && i.X < p.X + p.Szer && p.X < i.X + i.Szer && i.Y < p.Y + p.Wys && p.Y < i.Y + i.Wys)));
                Harness.Sprawdz($"{co}: tekst panelu nie wychodzi poza ekran", napisy.Where(n => n.Krój == "piksM").All(n => n.X + n.Tekst.Length * 11.5 <= 1282));
            }
        }
    }
}
