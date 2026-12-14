using System.Collections.Generic;
using System.Linq;

namespace GraSimply.Logika.Wolny
{
    /// <summary>Tekst i liczby interfejsu trybu „Zomboid fantasy” — wszystko, co warstwa rysująca bierze ze stanu świata.</summary>
    public static class WidokWolny
    {
        public const string Klawisze =
            "WASD ruch · E zbieraj";

        public const string KlawiszeWalki = "LPM cios · R ciężki · PPM blok · Shift unik";

        /// <summary>Pasek stanu: życie, energia (jako „mana”), głód, pora doby i to, co niesie bohater.</summary>
        public static StanHud Hud(SwiatWolny s)
        {
            var hud = new StanHud
            {
                Imie = "Wędrowiec",
                Klasa = s.KlasaBohatera ?? "Wędrowiec",
                Poziom = s.PoziomBohatera,
                Zloto = s.Obozowisko.Zloto,
                Hp = (int)System.Math.Round(s.Hp),
                MaxHp = (int)System.Math.Round(s.MaxHp),
                Mana = (int)System.Math.Round(s.Energia),
                MaxMana = 100,
                Data = s.Czas,
                Region = s.ObozZalozony ? $"{(s.BudowaZEtapami ? s.NazwaSzczebla : "osada")}: {s.Obozowisko.Osadnicy.Count + s.Mieszkancy} os." : "bez obozu",
                Biom = s.Swiat.Biom((int)System.Math.Floor(s.X), (int)System.Math.Floor(s.Y)),
                Zywnosc = $"🍖 głód {(int)s.Glod}%",
                Zagrozenie = s.Spi ? "śpisz" : s.Jasnosc < 0.3 ? "noc" : "dzień",
                Osada = $"Energia {(int)s.Energia}%  ·  jagody {s.Ile("jagody")}",
                Surowce = Liczby.Format(s.X, 0) + ", " + Liczby.Format(s.Y, 0),
            };
            foreach (string klucz in new[] { "zywnosc", "drewno", "kamien", "ziola" })
            {
                int ile = klucz == "zywnosc" ? s.Razem("jagody") : s.Razem(klucz);
                hud.ListaSurowcow.Add(new KeyValuePair<string, int>(klucz, ile));
            }
            return hud;
        }

        /// <summary>Plecak w lewym górnym rogu: tylko to, co bohater ma, z włóknem, którego nie ma w pasku surowców.</summary>
        public static List<string> Plecak(SwiatWolny s)
        {
            var linie = new List<string> { "PLECAK" };
            foreach (KeyValuePair<string, int> p in s.Plecak.Where(p => p.Value > 0))
            {
                linie.Add($"{SwiatWolny.Nazwa(p.Key)}: {p.Value}");
            }
            if (linie.Count == 1)
            {
                linie.Add("pusty");
            }
            foreach (KeyValuePair<string, int> w in s.Wyroby.Where(w => w.Value > 0))
            {
                linie.Add($"{SwiatWolny.Nazwa(w.Key)}: {w.Value}");
            }
            if (s.ObozZalozony)
            {
                linie.Add($"MAGAZYN (ludzie {s.Obozowisko.Osadnicy.Count}/{s.Obozowisko.Chaty})");
                foreach (KeyValuePair<string, OpisSurowca> r in Oboz.Surowce)
                {
                    int ile = s.Obozowisko.Surowce.Wez(r.Key);
                    if (ile > 0)
                    {
                        linie.Add($"{r.Value.Nazwa}: {ile}");
                    }
                }
            }
            return linie;
        }

        /// <summary>Panel osady (Tab): każdy osadnik z zajęciem, umiejętnością w tym zawodzie, morale i chorobą.</summary>
        public static List<string> Panel(SwiatWolny s)
        {
            if (!s.PanelOtwarty)
            {
                return null;
            }
            if (s.PostacOtwarta)
            {
                return PanelPostaci(s);
            }
            if (s.HandelOtwarty)
            {
                return PanelHandlu(s);
            }
            if (s.BadaniaOtwarte)
            {
                return PanelBadan(s);
            }
            if (s.GoscOtwarty && s.Gosc != null)
            {
                Przybysz g = s.Gosc;
                return new List<string>
                {
                    $"PRZYBYSZ: {g.O.Imie} ({g.O.Cecha})",
                    $"Umie: {Kompetencje.OpisKrotki(g.O, 3).Replace("🔥", "*")}",
                    $"Prosi o: {g.Ile} {SwiatWolny.Nazwa(g.Surowiec)}",
                    $"Wrażenie: {g.Wskazowka}",
                    $"Wolne miejsca: {Osada.WolneChaty(s.Obozowisko)}. Czeka do 20:00.",
                };
            }
            List<Osadnik> ludzie = s.Obozowisko.Osadnicy;
            var linie = new List<string> { s.TrybMiasta ? $"RADA MIASTA — osób {ludzie.Count}" : $"OSADA — ludzie {ludzie.Count}/{s.Obozowisko.Chaty}" };
            if (ludzie.Count == 0)
            {
                linie.Add(s.WalkaWlaczona && s.ObozZalozony ? "Jeszcze nikt nie przyszedł. O świcie ktoś może zjawić się przy ognisku."
                        : s.ObozZalozony ? "Jeszcze nikt nie przyszedł. Pierwszy przybysz zjawi się o północy."
                                         : "Najpierw postaw namiot i ognisko.");
            }
            int pierwszy = PierwszyWidoczny(s);
            for (int i = pierwszy; i < ludzie.Count && i < pierwszy + WierszyOsadnikow; i++)
            {
                Osadnik o = ludzie[i];
                string u = Kompetencje.ZUmiejetnosciZajecia(o.Zajecie);
                string poziom = u == null ? "" : $" {Kompetencje.Poziom(o, u)}{new string('*', Kompetencje.Pasja(o, u))}";
                string znak = i == s.Wybrany ? ">" : " ";
                linie.Add($"{znak} {Liczby.Dopelnij(o.Imie, 8)} {Liczby.Dopelnij(Osada.Zajecie(o.Zajecie).Nazwa + poziom, 18)}"
                          + $" morale {Liczby.Format(o.Morale, 0)}{DopiskiOsadnika(s, o)}{(o.Chory > 0 ? "  chory" : "")}");
            }
            if (ludzie.Count > 0)
            {
                linie.Add($"Najlepszy w: {Kompetencje.OpisKrotki(ludzie[s.Wybrany], 3).Replace("🔥", "*")}   (* = pasja)");
            }
            if (s.BudowaZEtapami && s.ObozZalozony)
            {
                bool ostatni = s.Szczebel + 1 >= SwiatWolny.Szczeble.Length;
                int bezDrogi = s.Domy.Keys.Count(d => !s.DomPodlaczony(d));
                linie.Add(ostatni ? $"Mieszkańcy: {s.Mieszkancy}. Domy: {s.Domy.Count}, bez drogi do składu: {bezDrogi}."
                                  : $"Szczebel: {s.NazwaSzczebla}. Na {SwiatWolny.Szczeble[s.Szczebel + 1].Nazwa.ToLowerInvariant()}: {string.Join(", ", s.BrakiSzczebla())}.");
            }
            return linie;
        }

        /// <summary>Zawija tekst między słowami na linie do <paramref name="znakow"/> znaków (słowo dłuższe zostaje w całości).</summary>
        public static List<string> Zawin(string tekst, int znakow)
        {
            var linie = new List<string>();
            string biezaca = "";
            foreach (string slowo in (tekst ?? "").Split(' '))
            {
                if (biezaca.Length > 0 && biezaca.Length + 1 + slowo.Length > znakow)
                {
                    linie.Add(biezaca);
                    biezaca = slowo;
                }
                else
                {
                    biezaca = biezaca.Length == 0 ? slowo : biezaca + " " + slowo;
                }
            }
            linie.Add(biezaca);
            return linie;
        }

        /// <summary>Panel postaci (P): tekst nad zakładkami; wiersze wybranej zakładki leżą w <see cref="KafelkiWolne.Decyzje"/>.</summary>
        private static List<string> PanelPostaci(SwiatWolny s)
        {
            Gracz g = s.Obozowisko;
            var linie = new List<string> { "POSTAĆ" };
            switch (s.AktywnaZakladkaPostaci())
            {
                case "postac":
                    linie.Add(g.Poziom < Gracz.ExpProgi.Length ? $"Poziom {g.Poziom} · XP {g.Exp}/{Gracz.ExpProgi[g.Poziom]}" : $"Poziom {g.Poziom} (maks.) · XP {g.Exp}");
                    linie.Add($"Punkty talentów: {g.PunktyTalentow}");
                    linie.Add("Klasa: " + (s.KlasaBohatera ?? "Wędrowiec") + (s.MoznaWybracKlase ? " (czeka wybór)" : ""));
                    linie.Add($"Maks. HP: {(int)System.Math.Round(s.MaxHp)}");
                    linie.Add("Pochodzenie: " + (g.Pochodzenie != null ? SwiatWolny.NazwaPochodzenia(g.Pochodzenie) : s.WspomnieniaDoWyboru.Count > 0 ? "czeka wybór" : "nieznane"));
                    string[] atr = Atrybuty.Kolejnosc.Select(a => $"{Atrybuty.Opisy[a].Skrot} {s.Atr(a)}").ToArray();
                    linie.Add(string.Join("  ", atr.Take(3)));
                    linie.Add(string.Join("  ", atr.Skip(3)));
                    linie.Add("Cechy: " + (g.Cechy.Count == 0 ? "brak" : string.Join(", ", g.Cechy.Select(k => SwiatWolny.CechyZdarzen.FirstOrDefault(c => c.Klucz == k)?.Nazwa ?? k))));
                    break;
                case "cechy":
                    linie.Add("Cechy z wydarzeń:");
                    break;
                case "klasa":
                    linie.Add($"Klasę wybierasz raz. Polecana: {s.PolecanaKlasa()}.");
                    break;
                case "wspomnienie":
                    linie.Add("Skąd pochodzisz? Wybierz jedno.");
                    break;
                default:
                    linie.Add($"Punkty talentów: {g.PunktyTalentow}");
                    if (Talenty.GalezZablokowana(s.AktywnaZakladkaPostaci()))
                    {
                        linie.Add("Gałąź zablokowana: " + Talenty.PowodUmyslu + ".");
                    }
                    break;
            }
            return linie;
        }

        private static List<string> PanelHandlu(SwiatWolny s)
        {
            var linie = new List<string>
            {
                "HANDEL",
                $"Wozy w drodze: {s.Karawany.Count}/{s.WozyKarawanseraju}. Złoto: {s.Obozowisko.Zloto}.",
            };
            foreach (Karawana k in s.Karawany)
            {
                linie.Add($"Karawana do: {SwiatWolny.Partner(k.Cel).Nazwa}, wraca za {k.Zostalo} dni ({k.Wartosc} zł).");
            }
            if (s.PartnerHandlu == null)
            {
                linie.Add("Wybierz osadę, do której pojedzie karawana.");
                return linie;
            }
            PartnerHandlowy p = SwiatWolny.Partner(s.PartnerHandlu);
            linie.Add($"Do: {p.Nazwa}, {p.Odleglosc * 2 + 1} dni w obie strony, ryzyko {(int)System.Math.Round(100 * s.RyzykoKarawany(p.Odleglosc))}%.");
            linie.Add($"Ładunek {s.Ladunek.Values.Sum()}/{s.Ladownosc}, wartość {s.WartoscLadunku} zł. Klik w towar dokłada {SwiatWolny.PorcjaLadunku}.");
            return linie;
        }

        private static List<string> PanelBadan(SwiatWolny s)
        {
            Gracz g = s.Obozowisko;
            StanBadan b = Badania.Stan(g);
            var linie = new List<string>
            {
                "BADANIA",
                $"Epoka {Badania.Era(g)}: {Badania.Ery[Badania.Era(g)]}.",
                $"Badacze: {Badania.Badacze(g).Count}, punktów dziennie: {Liczby.Format(Badania.PunktyDzienne(g), 1)}.",
            };
            if (!string.IsNullOrEmpty(b.Aktualny))
            {
                int? dni = Badania.DniDoKonca(g);
                linie.Add($"Teraz: {Badania.Opis(b.Aktualny).Nazwa}, {(int)(Badania.Postep(g, b.Aktualny) * 100)}%" + (dni.HasValue ? $", jeszcze {dni} dni." : ", stoi: brak badaczy."));
            }
            else
            {
                linie.Add("Wybierz projekt. Badacz to zawód w panelu osady (Tab).");
            }
            return linie;
        }

        /// <summary>Tyle osadników mieści panel nad kafelkami; dłuższa lista przesuwa się za wyborem.</summary>
        public const int WierszyOsadnikow = 5;

        public static int PierwszyWidoczny(SwiatWolny s)
        {
            int n = s.Obozowisko.Osadnicy.Count;
            return System.Math.Max(0, System.Math.Min(s.Wybrany - WierszyOsadnikow / 2, n - WierszyOsadnikow));
        }

        private static string DopiskiOsadnika(SwiatWolny s, Osadnik o)
        {
            PostacOsadnika p = s.WalkaWlaczona ? s.Postacie.Find(q => q.O == o) : null;
            return p == null ? "" : $"  zm. {Liczby.Format(p.Zmeczenie, 0)}{(p.Podejrzany ? "  ?" : "")}";
        }

        public static List<string> Dziennik(SwiatWolny s, int ile = 4)
        {
            return s.Dziennik.Skip(System.Math.Max(0, s.Dziennik.Count - ile)).ToList();
        }

        /// <summary>Co da E przy placu albo zakładzie, a jeśli stoi, to czego brakuje.</summary>
        private static string OpisPracy(SwiatWolny s)
        {
            if (s.Brak != null)
            {
                return $"Brakuje: {s.Brak}";
            }
            foreach (PlacBudowy p in s.Place.Values)
            {
                if (System.Math.Abs(p.X + 0.5 - s.X) <= SwiatWolny.ZasiegPracy && System.Math.Abs(p.Y + 0.5 - s.Y) <= SwiatWolny.ZasiegPracy)
                {
                    EtapBudowy e = SwiatWolny.Etapy[p.Klucz][p.Etap];
                    return $"E: buduj {SwiatWolny.NazwaBudowli(p.Klucz)} · {e.Nazwa} {(int)(100 * p.Praca / e.Praca)}%";
                }
            }
            return null;
        }

        /// <summary>Podpowiedź na dole: co zrobi E albo co stoi na przeszkodzie; w nocy ostrzeżenie.</summary>
        public static string Podpowiedz(SwiatWolny s)
        {
            if (s.Martwy)
            {
                return "Koniec drogi — Esc wraca do menu";
            }
            if (s.Spi)
            {
                return "Śpisz… dowolny ruch cię obudzi";
            }
            if (s.PanelOtwarty && s.PostacOtwarta)
            {
                switch (s.AktywnaZakladkaPostaci())
                {
                    case "klasa": return "Klik wybiera klasę na stałe · P zamknij";
                    case "wspomnienie": return "Klik wybiera pochodzenie · P zamknij";
                    case "postac": case "cechy": return "Zakładki: cechy i gałęzie talentów · P zamknij";
                    default: return "Klik wykupuje talent za punkt · P zamknij";
                }
            }
            if (s.PanelOtwarty && s.HandelOtwarty)
            {
                return s.PartnerHandlu == null ? "Wybierz osadę · M zamknij" : "Klik w towar dokłada ładunek · M zamknij";
            }
            if (s.PanelOtwarty && s.BadaniaOtwarte)
            {
                return "Klik wybiera projekt · N zamknij";
            }
            if (s.PanelOtwarty)
            {
                return s.GoscOtwarty ? "Zdecyduj, czy zostaje · G zamknij" : "Kliknij osadnika, potem zajęcie · Tab zamknij";
            }
            if (s.TrybBudowy)
            {
                if (s.WybranaBudowla == null)
                {
                    return "Wybierz budowlę z kafelków · B wyjdź";
                }
                (int x, int y) = s.KafelBudowy();
                return s.PowodBudowy(s.WybranaBudowla, x, y) ?? "Lewy klik stawia · prawy klik wycofuje";
            }
            if (s.KameraMiejska)
            {
                return s.ZaZalozeniem > 0 ? "Założono miasto! B buduj · H wezwij bohatera" : "WASD kamera · kółko przybliżenie · B buduj · H bohater";
            }
            if (s.WalkaWlaczona && s.Riposta > 0)
            {
                return "Riposta! Uderz teraz";
            }
            if (s.BudowaZEtapami)
            {
                string praca = OpisPracy(s);
                if (praca != null)
                {
                    return praca;
                }
            }
            if (s.Gosc != null && !s.WrogBlisko(8.0))
            {
                return $"G: {s.Gosc.O.Imie} czeka na decyzję przy ognisku";
            }
            if (s.WalkaWlaczona && s.Porzucone.Any(p => System.Math.Abs(p.X - s.X) + System.Math.Abs(p.Y - s.Y) <= SwiatWolny.Zasieg))
            {
                return "E: podnieś swój plecak";
            }
            (int X, int Y)? cel = s.ZnajdzCel();
            if (cel.HasValue && SwiatWolny.Zbiory.TryGetValue(s.ObiektNa(cel.Value.X, cel.Value.Y), out OpisZbioru o))
            {
                return $"E: {o.Czynnosc}";
            }
            if (s.PrzyObozie() && (s.Ile("drewno") + s.Ile("kamien") + s.Ile("ziola") + s.Ile("jagody")) > 0)
            {
                return "T: odłóż plecak do magazynu";
            }
            return s.WalkaWlaczona ? KlawiszeWalki : Klawisze;
        }
    }
}
