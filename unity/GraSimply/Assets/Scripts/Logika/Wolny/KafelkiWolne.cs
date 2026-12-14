using System.Collections.Generic;
using System.Linq;

namespace GraSimply.Logika.Wolny
{
    /// <summary>Jeden kafelek interfejsu: co pokazać i jaki identyfikator trafia do <see cref="SwiatWolny.Kliknij"/>.</summary>
    public sealed class Kafelek
    {
        public string Id;
        public string Nazwa;
        public string Ikona;

        /// <summary>Linie pod nazwą; Ok = false rysuje się na czerwono (np. brakujący składnik).</summary>
        public List<(string Tekst, bool Ok)> Opis = new List<(string Tekst, bool Ok)>();

        /// <summary>Krótki stan na prawo od nazwy (np. „kolejka 2”); Ok = false rysuje się na czerwono.</summary>
        public (string Tekst, bool Ok)? Stan;

        public bool Dostepny = true;
        public bool Wybrany;

        /// <summary>
        /// Niski wiersz panelu: nazwa małą czcionką (pusta nazwa = bez tej linii), a każda część opisu to osobna linia
        /// na całą szerokość, bez ikony i bez przecinków. Dla długich tekstów, np. talentów i klas.
        /// </summary>
        public bool Zwarty;
    }

    /// <summary>Wszystkie kafelki na jedną klatkę. Rząd budowli i zajęcia są puste, gdy nie ma ich gdzie pokazać.</summary>
    public sealed class KafelkiWolne
    {
        public List<Kafelek> Akcje = new List<Kafelek>();
        public List<Kafelek> Budowle = new List<Kafelek>();
        public List<Kafelek> Zajecia = new List<Kafelek>();

        /// <summary>Ciosy specjalne: tylko nocą i gdy nic innego nie zajmuje miejsca nad paskiem.</summary>
        public List<Kafelek> Specjalne = new List<Kafelek>();

        /// <summary>Plan doby wybranego osadnika i decyzje o nim.</summary>
        public List<Kafelek> Plan = new List<Kafelek>();

        /// <summary>Zakładki trybu budowania.</summary>
        public List<Kafelek> Kategorie = new List<Kafelek>();
        public List<Kafelek> Decyzje = new List<Kafelek>();

        /// <summary>Widoczni osadnicy jako wiersze panelu: kto, co robi i jak się czuje.</summary>
        public List<Kafelek> Osadnicy = new List<Kafelek>();

        /// <summary>Numer osadnika w pierwszym wierszu panelu: długa lista przewija się z wyborem.</summary>
        public int PierwszyOsadnik;

        /// <summary>Tyle pierwszych wierszy panelu (po nagłówku) to klikalni osadnicy.</summary>
        public int Osadnikow;

        public static KafelkiWolne Z(SwiatWolny s)
        {
            var k = new KafelkiWolne();
            k.Akcje.Add(Akcja("a:buduj", "Buduj", "B", "buduj", true, s.TrybBudowy));
            if (!s.KameraMiejska)
            {
                k.Akcje.Add(Akcja("a:magazyn", "Magazyn", "T", "magazyn", s.PrzyObozie(), false));
            }
            k.Akcje.Add(Akcja("a:osada", s.TrybMiasta ? "Rada" : "Osada", "Tab", "osada", true, s.PanelOtwarty && !s.HandelOtwarty && !s.BadaniaOtwarte && !s.PostacOtwarta));
            if (!s.KameraMiejska)
            {
                k.Akcje.Add(Akcja("p:otworz", "Postać", "P", "bohater", true, s.PostacOtwarta));
            }
            if (!s.KameraMiejska)
            {
                k.Akcje.Add(Akcja("a:jedz", "Jedz", "F", "jedz", s.MoznaJesc, false));
                k.Akcje.Add(Akcja("a:spij", "Śpij", "Z", "spij", s.MiejsceSnu() != null, s.Spi));
            }
            if (s.WozyKarawanseraju > 0)
            {
                k.Akcje.Add(Akcja("t:otworz", "Handel", "M", "targ", true, s.HandelOtwarty));
            }
            if (s.Budowle.ContainsValue("skryptorium"))
            {
                k.Akcje.Add(Akcja("n:otworz", "Badania", "N", "skryptorium", true, s.BadaniaOtwarte));
            }
            if (s.TrybMiasta)
            {
                k.Akcje.Add(Akcja("a:bohater", s.SterujeBohaterem ? "Wróć do kamery" : "Wezwij bohatera", "H", "bohater", true, s.SterujeBohaterem));
            }
            if (s.Gosc != null)
            {
                k.Akcje.Add(Akcja("g:otworz", "Przybysz", "G", "osada", true, s.GoscOtwarty));
            }
            if (s.PostacOtwarta)
            {
                KafelkiPostaci(s, k);
                return k;
            }
            if (s.HandelOtwarty)
            {
                KafelkiHandlu(s, k);
                return k;
            }
            if (s.BadaniaOtwarte)
            {
                KafelkiBadan(s, k);
                return k;
            }
            if (s.GoscOtwarty && s.Gosc != null)
            {
                bool stac = s.Razem(s.Gosc.Surowiec) >= s.Gosc.Ile && Osada.WolneChaty(s.Obozowisko) > 0;
                var tak = new Kafelek { Id = "g:tak", Nazwa = "Przyjmij", Ikona = "osada", Dostepny = stac };
                tak.Opis.Add(($"{s.Gosc.Ile} {SwiatWolny.Nazwa(s.Gosc.Surowiec)}", s.Razem(s.Gosc.Surowiec) >= s.Gosc.Ile));
                var nie = new Kafelek { Id = "g:nie", Nazwa = "Odpraw", Ikona = "szarza" };
                nie.Opis.Add(("bez kosztu", true));
                k.Decyzje.Add(tak);
                k.Decyzje.Add(nie);
                return k;
            }
            if (s.WalkaWlaczona && s.CzyNoc && !s.TrybMiasta && !s.TrybBudowy && !s.PanelOtwarty)
            {
                foreach ((string id, string nazwa, string klawisz, double _) in s.SpecjalneTeraz)
                {
                    double zostalo = s.Odnowienie.TryGetValue(id, out double o) ? o : 0;
                    var c = new Kafelek { Id = "s:" + id, Nazwa = nazwa, Ikona = id, Dostepny = zostalo <= 0 };
                    c.Opis.Add((zostalo > 0 ? $"{System.Math.Ceiling(zostalo):0} s" : "[" + klawisz + "]", zostalo <= 0));
                    k.Specjalne.Add(c);
                }
            }
            if (s.TrybBudowy)
            {
                foreach ((string id, string nazwa, string[] budowle) in s.KategorieTeraz)
                {
                    k.Kategorie.Add(new Kafelek { Id = "k:" + id, Nazwa = nazwa, Ikona = id == "miasto" ? "dom" : id == "rzemioslo" ? "magazyn" : id == "obrona" ? "palisada" : id == "zaklady" ? "kuznia" : "namiot", Wybrany = s.Kategoria == id });
                    if (s.Kategoria != id)
                    {
                        continue;
                    }
                    foreach (string klucz in budowle)
                    {
                        k.Budowle.Add(Budowla(s, klucz));
                    }
                    if (id == "rzemioslo")
                    {
                        foreach (Przepis p in SwiatWolny.Przepisy)
                        {
                            k.Budowle.Add(KafelekPrzepisu(s, p));
                        }
                    }
                }
            }
            if (s.PanelOtwarty && s.Obozowisko.Osadnicy.Count > 0)
            {
                k.PierwszyOsadnik = WidokWolny.PierwszyWidoczny(s);
                k.Osadnikow = System.Math.Min(WidokWolny.WierszyOsadnikow, s.Obozowisko.Osadnicy.Count - k.PierwszyOsadnik);
                for (int i = 0; i < k.Osadnikow; i++)
                {
                    k.Osadnicy.Add(WierszOsadnika(s, k.PierwszyOsadnik + i));
                }
                if (s.WalkaWlaczona)
                {
                    Osadnik wybrany = s.Obozowisko.Osadnicy[s.Wybrany];
                    PostacOsadnika p = s.Postacie.Find(q => q.O == wybrany);
                    for (int i = 0; p != null && i < 4; i++)
                    {
                        var b = new Kafelek { Id = "h:" + i, Nazwa = SwiatWolny.NazwyBlokow[i], Ikona = IkonaBloku(p.Plan[i]) };
                        b.Opis.Add((NazwaBloku(p.Plan[i]), true));
                        k.Plan.Add(b);
                    }
                    k.Decyzje.Add(new Kafelek { Id = "h:wszyscy", Nazwa = "Plan dla wszystkich", Ikona = "osada" });
                    k.Decyzje.Add(new Kafelek { Id = "x:wygnaj", Nazwa = "Wypędź", Ikona = "szarza" });
                }
                string obecne = s.Obozowisko.Osadnicy[s.Wybrany].Zajecie;
                IEnumerable<string> zZawodow = SwiatWolny.ZajeciaZBudynkow.Where(z => s.Budowle.ContainsValue(z.Budynek)).Select(z => z.Zajecie);
                foreach (string z in SwiatWolny.ZajeciaPanelu.Concat(zZawodow))
                {
                    k.Zajecia.Add(new Kafelek { Id = "z:" + z, Nazwa = Osada.Zajecie(z).Nazwa, Ikona = z, Wybrany = z == obecne });
                }
            }
            return k;
        }

        private static Kafelek WierszOsadnika(SwiatWolny s, int nr)
        {
            Osadnik o = s.Obozowisko.Osadnicy[nr];
            string u = Kompetencje.ZUmiejetnosciZajecia(o.Zajecie);
            string poziom = u == null ? "" : $" {Kompetencje.Poziom(o, u)}{new string('*', Kompetencje.Pasja(o, u))}";
            PostacOsadnika p = s.WalkaWlaczona ? s.Postacie.Find(q => q.O == o) : null;
            string stan = $"morale {Liczby.Format(o.Morale, 0)}" + (p == null ? "" : $", zmęczenie {Liczby.Format(p.Zmeczenie, 0)}{(p.Podejrzany ? ", ?" : "")}")
                        + (o.Chory > 0 ? ", chory" : "");
            var k = new Kafelek { Id = "o:" + nr, Nazwa = $"{o.Imie}: {Osada.Zajecie(o.Zajecie).Nazwa}{poziom}", Ikona = o.Zajecie, Wybrany = nr == s.Wybrany };
            k.Opis.Add((stan, o.Chory <= 0));
            return k;
        }

        private static void KafelkiHandlu(SwiatWolny s, KafelkiWolne k)
        {
            if (s.PartnerHandlu == null)
            {
                foreach (PartnerHandlowy p in SwiatWolny.Partnerzy)
                {
                    var drogo = SwiatWolny.CenySurowcow.Keys.OrderByDescending(r => s.Cena(p.Id, r) / (double)SwiatWolny.CenySurowcow[r]).Take(3)
                                .Select(r => $"{SwiatWolny.NazwaSurowca(r)} {s.Cena(p.Id, r)} zł");
                    var w = new Kafelek { Id = "t:p:" + p.Id, Nazwa = p.Nazwa, Ikona = "targ", Stan = ($"{p.Odleglosc * 2 + 1} dni", true) };
                    // Osobne części opisu: panel zawija je między słowami zamiast ucinać za krawędzią.
                    bool pierwszy = true;
                    foreach (string d in drogo)
                    {
                        w.Opis.Add(((pierwszy ? "drogo kupują: " : "") + d, true));
                        pierwszy = false;
                    }
                    k.Decyzje.Add(w);
                }
                return;
            }
            // Tylko to, co jest w magazynie, i najwyżej sześć pozycji: od najcenniejszych w tej osadzie.
            IEnumerable<string> towary = SwiatWolny.CenySurowcow.Keys
                .Where(r => s.Obozowisko.Surowce.Wez(r) > 0)
                .OrderByDescending(r => s.Cena(s.PartnerHandlu, r) * s.Obozowisko.Surowce.Wez(r))
                .Take(SwiatWolny.TowarowWPanelu);
            foreach (string r in towary)
            {
                int masz = s.Obozowisko.Surowce.Wez(r) - s.Ladunek.Wez(r);
                var w = new Kafelek { Id = "t:+:" + r, Nazwa = SwiatWolny.NazwaSurowca(r), Ikona = r, Dostepny = masz > 0,
                                      Stan = ($"{s.Cena(s.PartnerHandlu, r)} zł/szt.", true) };
                w.Opis.Add(($"w magazynie {masz}, ładujesz {s.Ladunek.Wez(r)}", true));
                k.Decyzje.Add(w);
            }
            string zakup = s.ZakupHandlu == null ? "Kup: nic" : $"Kup: {SwiatWolny.NazwaSurowca(s.ZakupHandlu)} {s.Cena(s.PartnerHandlu, s.ZakupHandlu, kupno: true)} zł";
            k.Decyzje.Add(new Kafelek { Id = "t:wyslij", Nazwa = "Wyślij", Ikona = "targ" });
            k.Decyzje.Add(new Kafelek { Id = "t:zakup", Nazwa = zakup, Ikona = "targ" });
            k.Decyzje.Add(new Kafelek { Id = "t:wroc", Nazwa = "Wróć", Ikona = "targ" });
        }

        /// <summary>Szerokość linii opisu w wierszu zwartym (356 px szerokości panelu przy 11,5 px na znak).</summary>
        public const int ZnakowWZwartym = 29;

        /// <summary>Panel postaci: zakładki jako krótkie przyciski, a pod nimi wiersze wybranej zakładki.</summary>
        private static void KafelkiPostaci(SwiatWolny s, KafelkiWolne k)
        {
            string aktywna = s.AktywnaZakladkaPostaci();
            foreach (string id in s.ZakladkiPostaci())
            {
                k.Decyzje.Add(new Kafelek { Id = "p:galaz:" + id, Nazwa = NazwaZakladki(id), Wybrany = id == aktywna });
            }
            switch (aktywna)
            {
                case "postac":
                    break;
                case "cechy":
                    foreach (SwiatWolny.OpisCechy c in SwiatWolny.CechyZdarzen.Where(ce => s.Obozowisko.Cechy.Contains(ce.Klucz)))
                    {
                        var w = new Kafelek { Id = "p:c:" + c.Klucz, Nazwa = "", Zwarty = true };
                        foreach (string l in WidokWolny.Zawin($"{c.Nazwa}: {c.Opis}", ZnakowWZwartym))
                        {
                            w.Opis.Add((l, true));
                        }
                        k.Decyzje.Add(w);
                    }
                    break;
                case "klasa":
                    string polecana = s.PolecanaKlasa();
                    foreach (string klasa in SwiatWolny.Klasy)
                    {
                        string powod = s.PowodKlasy(klasa);
                        var w = new Kafelek { Id = "p:k:" + klasa, Nazwa = klasa, Zwarty = true, Dostepny = powod == null, Wybrany = klasa == polecana };
                        if (klasa == polecana)
                        {
                            w.Stan = ("polecana", true);
                        }
                        foreach (string l in WidokWolny.Zawin(SwiatWolny.OpisKlasy(klasa), ZnakowWZwartym))
                        {
                            w.Opis.Add((l, true));
                        }
                        k.Decyzje.Add(w);
                    }
                    break;
                case "wspomnienie":
                    foreach (string klucz in s.WspomnieniaDoWyboru)
                    {
                        var w = new Kafelek { Id = "p:poch:" + klucz, Nazwa = SwiatWolny.NazwaPochodzenia(klucz), Zwarty = true };
                        foreach (string l in WidokWolny.Zawin(SwiatWolny.OpisSkutkow(klucz), ZnakowWZwartym))
                        {
                            w.Opis.Add((l, true));
                        }
                        k.Decyzje.Add(w);
                    }
                    break;
                default:
                    var galaz = Talenty.Galezie.First(g => g.Id == aktywna);
                    foreach (var wezel in galaz.Wezly)
                    {
                        bool ma = s.Obozowisko.MaTalent(wezel.Klucz);
                        string powod = s.PowodTalentu(wezel.Klucz);
                        var w = new Kafelek { Id = "p:t:" + wezel.Klucz, Nazwa = wezel.Nazwa, Zwarty = true, Dostepny = powod == null, Wybrany = ma };
                        w.Stan = ma ? ("masz", true)
                               : powod == null ? ("kup", true)
                               : Talenty.GalezZablokowana(galaz.Id) ? ("zablokowany", false) : ("teraz nie", false);
                        foreach (string l in WidokWolny.Zawin(wezel.Opis, ZnakowWZwartym))
                        {
                            w.Opis.Add((l, true));
                        }
                        // Powód blokady całej gałęzi (Umysł) jest raz w tekście nad zakładkami, nie w każdym z pięciu wierszy.
                        if (!ma && powod != null && !Talenty.GalezZablokowana(galaz.Id))
                        {
                            foreach (string l in WidokWolny.Zawin("Teraz: " + powod + ".", ZnakowWZwartym))
                            {
                                w.Opis.Add((l, false));
                            }
                        }
                        k.Decyzje.Add(w);
                    }
                    break;
            }
        }

        /// <summary>Krótka nazwa zakładki: pierwsze słowo nazwy gałęzi, żeby sześć gałęzi mieściło się w dwóch rzędach.</summary>
        public static string NazwaZakladki(string id)
        {
            switch (id)
            {
                case "postac": return "Postać";
                case "cechy": return "Cechy";
                case "klasa": return "Klasa";
                case "wspomnienie": return "Wspomnienie";
                default: return Talenty.Galezie.First(g => g.Id == id).Nazwa.Split(' ')[0];
            }
        }

        private static void KafelkiBadan(SwiatWolny s, KafelkiWolne k)
        {
            List<string> projekty = s.ProjektyWPanelu();
            string aktualny = Badania.Stan(s.Obozowisko).Aktualny;
            int od = s.StronaBadan * SwiatWolny.ProjektowNaStrone;
            foreach (string id in projekty.Skip(od).Take(SwiatWolny.ProjektowNaStrone))
            {
                Projekt p = Badania.Opis(id);
                var w = new Kafelek { Id = "n:" + id, Nazwa = p.Nazwa, Ikona = "skryptorium", Wybrany = id == aktualny,
                                      Stan = ($"{p.Koszt} pkt", true) };
                foreach (string efekt in SwiatWolny.EfektyWPrzetrwaniu(id))
                {
                    w.Opis.Add((efekt, true));
                }
                k.Decyzje.Add(w);
            }
            if (projekty.Count > SwiatWolny.ProjektowNaStrone)
            {
                k.Decyzje.Add(new Kafelek { Id = "n:dalej", Nazwa = $"Dalej ({s.StronaBadan + 1}/{(projekty.Count + SwiatWolny.ProjektowNaStrone - 1) / SwiatWolny.ProjektowNaStrone})", Ikona = "skryptorium" });
            }
        }

        public static string NazwaBloku(BlokPlanu b)
        {
            return b == BlokPlanu.Praca ? "praca" : b == BlokPlanu.Odpoczynek ? "sen" : b == BlokPlanu.Wolne ? "wolne" : "straż";
        }

        private static string IkonaBloku(BlokPlanu b)
        {
            return b == BlokPlanu.Praca ? "buduj" : b == BlokPlanu.Odpoczynek ? "spij" : b == BlokPlanu.Wolne ? "jedz" : "straznik";
        }

        private static Kafelek Akcja(string id, string nazwa, string klawisz, string ikona, bool dostepny, bool wybrany)
        {
            var k = new Kafelek { Id = id, Nazwa = nazwa, Ikona = ikona, Dostepny = dostepny, Wybrany = wybrany };
            k.Opis.Add(("[" + klawisz + "]", true));
            return k;
        }

        private static Kafelek Budowla(SwiatWolny s, string klucz)
        {
            string nazwa = SwiatWolny.NazwaBudowli(klucz);
            nazwa = char.ToUpperInvariant(nazwa[0]) + nazwa.Substring(1);
            var k = new Kafelek
            {
                Id = "b:" + klucz, Nazwa = nazwa, Ikona = klucz, Dostepny = true, Wybrany = s.WybranaBudowla == klucz,
            };
            KeyValuePair<string, int>[] koszt = s.KosztBudowli(klucz);
            k.Dostepny = koszt.All(p => s.Razem(p.Key) >= p.Value);
            int szczebel = SwiatWolny.WymaganySzczebel(klucz);
            if (szczebel > s.Szczebel)
            {
                k.Dostepny = false;
                k.Stan = ("od: " + SwiatWolny.Szczeble[szczebel].Nazwa.ToLowerInvariant(), false);
            }
            else if (s.BrakujaceBadanie(klucz) != null)
            {
                k.Dostepny = false;
                k.Stan = ("zbadaj", false);
            }
            foreach (KeyValuePair<string, int> p in koszt)
            {
                k.Opis.Add((p.Key == "spiwor" ? "z plecaka" : $"{p.Value} {SwiatWolny.Nazwa(p.Key)}", s.Razem(p.Key) >= p.Value));
            }
            return k;
        }

        private static Kafelek KafelekPrzepisu(SwiatWolny s, Przepis p)
        {
            bool stoi = s.StoiStacja(p.Stacja);
            bool ma = p.Narzedzie && s.Narzedzia.Contains(p.Id);
            var k = new Kafelek { Id = "r:" + p.Id, Nazwa = p.Nazwa, Ikona = p.Stacja, Dostepny = stoi && !ma };
            foreach (KeyValuePair<string, int> m in p.Wejscie)
            {
                k.Opis.Add(($"{m.Value} {SwiatWolny.Nazwa(m.Key)}", s.Razem(m.Key) >= m.Value));
            }
            int kolejka = s.WKolejce(p.Id);
            k.Stan = (ma ? "masz" : !stoi ? "brak: " + SwiatWolny.NazwaBudowli(p.Stacja) : kolejka > 0 ? $"kolejka {kolejka}" : "kliknij", stoi || ma);
            return k;
        }
    }
}
