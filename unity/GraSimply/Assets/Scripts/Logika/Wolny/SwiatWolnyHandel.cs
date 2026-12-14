using System;
using System.Collections.Generic;
using System.Linq;

namespace GraSimply.Logika.Wolny
{
    /// <summary>Osada handlowa: ile dni drogi i co kupuje drożej (mnożnik powyżej 1) albo taniej.</summary>
    public sealed class PartnerHandlowy
    {
        public string Id, Nazwa, Opis;
        public int Odleglosc;
        public Dictionary<string, double> Normy;
    }

    /// <summary>Karawana w drodze: wartość towaru liczona po cenach celu, zamówienie na drogę powrotną.</summary>
    public sealed class Karawana
    {
        public string Cel;
        public int Dni, Zostalo;
        public int Wartosc;
        public double Ryzyko, Strata;
        public bool PoZasadzce;
        public string Zakup;
    }

    /// <summary>
    /// Handel i karawany z gry fabularnej (<c>game/handel.py</c>), przeniesione do trybu przetrwania. Każda
    /// osada handlowa ma specjalności i ceny, które co dzień lekko dryfują i wracają do normy, a żywność drożeje
    /// zimą. Karawanseraj wysyła karawany: towar jedzie kilka dni, może wpaść w zasadzkę i wraca ze złotem
    /// albo z zamówionym towarem. Czas liczy się w dobach gry.
    /// </summary>
    public sealed partial class SwiatWolny
    {
        public const int PojemnoscWozu = 30;
        public const int PorcjaLadunku = 10;
        public const int TowarowWPanelu = 6;

        public static readonly Dictionary<string, int> CenySurowcow = new Dictionary<string, int>
        {
            { "zywnosc", 3 }, { "drewno", 2 }, { "kamien", 2 }, { "ziola", 4 }, { "skora", 5 }, { "ruda", 8 }, { "deski", 6 }, { "zelazo", 16 },
        };

        public static readonly PartnerHandlowy[] Partnerzy =
        {
            new PartnerHandlowy
            {
                Id = "brzezie", Nazwa = "Wioska Brzezie", Odleglosc = 1,
                Opis = "Rolnicza wieś: żywności w bród, żelaza jak na lekarstwo.",
                Normy = new Dictionary<string, double> { { "zywnosc", 0.7 }, { "drewno", 0.8 }, { "zelazo", 1.6 }, { "deski", 1.3 }, { "ruda", 1.2 } },
            },
            new PartnerHandlowy
            {
                Id = "kamienny_brod", Nazwa = "Kamienny Bród", Odleglosc = 2,
                Opis = "Gródek górników: ruda i kamień tanie, jedzenie na wagę srebra.",
                Normy = new Dictionary<string, double> { { "ruda", 0.6 }, { "kamien", 0.6 }, { "zywnosc", 1.6 }, { "ziola", 1.4 }, { "skora", 1.2 } },
            },
            new PartnerHandlowy
            {
                Id = "port_veldmar", Nazwa = "Port Veldmar", Odleglosc = 3,
                Opis = "Portowe miasto kupców: najwięcej płaci za skóry, deski i żelazo.",
                Normy = new Dictionary<string, double> { { "skora", 1.6 }, { "deski", 1.5 }, { "zelazo", 1.4 }, { "ziola", 1.2 }, { "kamien", 0.8 } },
            },
        };

        public readonly List<Karawana> Karawany = new List<Karawana>();

        /// <summary>Bieżące mnożniki cen: osada → surowiec → mnożnik. Powstają przy pierwszym spojrzeniu na ceny.</summary>
        public readonly Dictionary<string, Dictionary<string, double>> MnoznikiCen = new Dictionary<string, Dictionary<string, double>>();

        public bool HandelOtwarty;
        public string PartnerHandlu;
        public string ZakupHandlu;
        public readonly Dictionary<string, int> Ladunek = new Dictionary<string, int>();

        public static PartnerHandlowy Partner(string id)
        {
            return Partnerzy.FirstOrDefault(p => p.Id == id);
        }

        public int WozyKarawanseraju => Budowle.Values.Count(b => b == "karawanseraj");

        public int Ladownosc => PojemnoscWozu * Math.Max(1, WozyKarawanseraju) * MnoznikLadownosci;

        private Dictionary<string, double> Mnozniki(string partner)
        {
            if (!MnoznikiCen.TryGetValue(partner, out Dictionary<string, double> mn))
            {
                PartnerHandlowy p = Partner(partner);
                mn = CenySurowcow.Keys.ToDictionary(k => k, k => p.Normy.Wez(k, 1.0) * (0.9 + 0.2 * _rng.Losowa()));
                MnoznikiCen[partner] = mn;
            }
            return mn;
        }

        /// <summary>Cena sztuki w danej osadzie: sprzedaż albo kupno (kupuje się o 25% drożej).</summary>
        public int Cena(string partner, string surowiec, bool kupno = false)
        {
            double w = CenySurowcow[surowiec] * Mnozniki(partner)[surowiec];
            if (surowiec == "zywnosc")
            {
                w *= Kalendarz.PoraGracza(Obozowisko).CenyZywnosci;
            }
            if (kupno)
            {
                w *= 1.25;
            }
            w *= MnoznikCenHandlu(kupno) * MnoznikCenKupca(kupno);
            int cena = Math.Max(1, (int)Math.Round(w));
            // Premie handlowe nie mogą zrobić z kupna taniej niż sprzedaż u tego samego partnera (pętla na pieniądze).
            return kupno ? Math.Max(cena, Cena(partner, surowiec)) : cena;
        }

        public static int Ryzyko(int odleglosc)
        {
            return (int)Math.Round(100 * Math.Max(0.02, Math.Min(0.6, 0.06 + 0.07 * odleglosc)));
        }

        public int WartoscLadunku => PartnerHandlu == null ? 0 : Ladunek.Sum(l => l.Value * Cena(PartnerHandlu, l.Key));

        /// <summary>Kafelki handlu: „t:otworz”, „t:p:osada”, „t:+:surowiec”, „t:zakup”, „t:wyczysc”, „t:wyslij”, „t:wroc”.</summary>
        private void KliknijHandel(string id)
        {
            if (id == "t:otworz")
            {
                if (WozyKarawanseraju == 0)
                {
                    Pisz("Najpierw postaw karawanseraj.");
                    return;
                }
                HandelOtwarty = !HandelOtwarty;
                PanelOtwarty = HandelOtwarty;
                GoscOtwarty = false;
                BadaniaOtwarte = false;
                PostacOtwarta = false;
                TrybBudowy = false;
                return;
            }
            if (!HandelOtwarty)
            {
                return;
            }
            if (id.StartsWith("t:p:"))
            {
                PartnerHandlu = Partner(id.Substring(4))?.Id;
                Ladunek.Clear();
                ZakupHandlu = null;
            }
            else if (id == "t:wroc")
            {
                PartnerHandlu = null;
                Ladunek.Clear();
            }
            else if (id == "t:wyczysc")
            {
                Ladunek.Clear();
            }
            else if (id.StartsWith("t:+:") && PartnerHandlu != null)
            {
                string s = id.Substring(4);
                int wolne = Ladownosc - Ladunek.Values.Sum();
                int ile = Math.Min(PorcjaLadunku, Math.Min(wolne, Obozowisko.Surowce.Wez(s) - Ladunek.Wez(s)));
                if (ile > 0)
                {
                    Ladunek[s] = Ladunek.Wez(s) + ile;
                }
            }
            else if (id == "t:zakup")
            {
                List<string> lista = CenySurowcow.Keys.ToList();
                int i = ZakupHandlu == null ? -1 : lista.IndexOf(ZakupHandlu);
                ZakupHandlu = i + 1 < lista.Count ? lista[i + 1] : null;
            }
            else if (id == "t:wyslij")
            {
                WyslijKarawane();
            }
        }

        private void WyslijKarawane()
        {
            if (PartnerHandlu == null || Ladunek.Values.Sum() == 0)
            {
                Pisz("Pusta karawana nigdzie nie jedzie.");
                return;
            }
            if (Karawany.Count >= WozyKarawanseraju)
            {
                Pisz("Wszystkie wozy są w drodze: postaw kolejny karawanseraj albo poczekaj.");
                return;
            }
            PartnerHandlowy p = Partner(PartnerHandlu);
            foreach (KeyValuePair<string, int> l in Ladunek)
            {
                Obozowisko.Surowce[l.Key] = Obozowisko.Surowce.Wez(l.Key) - l.Value;
            }
            int dni = p.Odleglosc * 2 + 1;
            Karawany.Add(new Karawana
            {
                Cel = p.Id, Dni = dni, Zostalo = dni, Wartosc = WartoscLadunku,
                Ryzyko = RyzykoKarawany(p.Odleglosc), Zakup = ZakupHandlu,
            });
            UzyjAtrybutu("charyzma");
            Pisz($"Karawana rusza do: {p.Nazwa}. Powrót za {dni} dni, ryzyko napadu {(int)Math.Round(100 * RyzykoKarawany(p.Odleglosc))}%.");
            Ladunek.Clear();
            PartnerHandlu = null;
            ZakupHandlu = null;
            PotrzebnyZapis = true;
        }

        /// <summary>Koniec doby: ceny wracają do normy, karawany jadą, napady i powroty.</summary>
        private void DobaHandlu()
        {
            foreach (KeyValuePair<string, Dictionary<string, double>> m in MnoznikiCen)
            {
                PartnerHandlowy p = Partner(m.Key);
                foreach (string k in m.Value.Keys.ToList())
                {
                    double norma = p.Normy.Wez(k, 1.0);
                    m.Value[k] = Math.Max(0.4, Math.Min(2.5, m.Value[k] + (norma - m.Value[k]) * 0.1 + (_rng.Losowa() - 0.5) * 0.08));
                }
            }
            foreach (Karawana k in Karawany.ToList())
            {
                k.Zostalo--;
                if (!k.PoZasadzce && k.Zostalo <= k.Dni / 2)
                {
                    k.PoZasadzce = true;
                    if (_rng.Losowa() < k.Ryzyko)
                    {
                        k.Strata = 0.3 + 0.7 * _rng.Losowa();
                        Pisz($"Karawanę do {Partner(k.Cel).Nazwa} napadnięto na trakcie! Stracono ok. {(int)(k.Strata * 100)}% towaru.");
                    }
                }
                if (k.Zostalo <= 0)
                {
                    Karawany.Remove(k);
                    PowrotKarawany(k);
                }
            }
        }

        private void PowrotKarawany(Karawana k)
        {
            // Sieć kupców podbija tylko złoto, które zostaje po zakupie na drogę powrotną.
            int zysk = (int)(k.Wartosc * (1.0 - k.Strata));
            int ileKupiono = 0;
            if (k.Zakup != null && zysk > 0)
            {
                int cena = Cena(k.Cel, k.Zakup, kupno: true);
                int ile = zysk / cena;
                if (ile > 0)
                {
                    zysk -= ile * cena;
                    ileKupiono = ile;
                    Obozowisko.Surowce[k.Zakup] = Obozowisko.Surowce.Wez(k.Zakup) + ile;
                }
            }
            zysk = (int)(zysk * MnoznikZlotaKarawany);
            string wiesc = ileKupiono > 0
                ? $"Karawana wraca z: {Partner(k.Cel).Nazwa}. Przywozi {ileKupiono} × {NazwaSurowca(k.Zakup)} i {zysk} zł."
                : $"Karawana wraca z: {Partner(k.Cel).Nazwa}, +{zysk} zł.";
            Obozowisko.Zloto += zysk;
            Pisz(wiesc);
            ZdarzenieCechy("karawany");
        }

        public static string NazwaSurowca(string klucz)
        {
            foreach (KeyValuePair<string, OpisSurowca> s in Oboz.Surowce)
            {
                if (s.Key == klucz)
                {
                    return s.Value.Nazwa;
                }
            }
            return klucz;
        }
    }
}
