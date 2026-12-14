using System.Collections.Generic;
using System.Linq;

namespace GraSimply.Logika.Wolny
{
    /// <summary>
    /// Tryb budowania i kafelki interfejsu: pasek akcji zamiast cyfr. Budować wchodzi się kafelkiem
    /// (albo klawiszem B), wybiera budowlę z rzędu kafelków, a duch na mapie pokazuje, gdzie stanie
    /// i czy wolno. Lewy klik albo Enter stawia, prawy klik albo Esc wycofuje wybór.
    ///
    /// Kafelek przekazuje grze identyfikator (<see cref="Kliknij"/>): „a:…” akcja, „b:…” budowla,
    /// „z:…” zajęcie wybranego osadnika, „o:numer” wybór osadnika. Skróty klawiszowe wysyłają te
    /// same identyfikatory, więc klawiatura i mysz robią dokładnie to samo.
    /// </summary>
    public sealed partial class SwiatWolny
    {
        public const double ZasiegBudowy = 6.0;

        /// <summary>Kolejność budowli w rzędzie kafelków.</summary>
        public static readonly string[] Budowlane = { "spiwor", "ognisko", "namiot", "chata", "palisada", "brama", "wieza", "warsztat", "tartak", "kuznia", "farma", "spichlerz", "tawerna", "lecznica", "targ", "skryptorium", "huta", "karawanseraj", "laboratorium" };

        public bool TrybBudowy;

        /// <summary>Budowla wybrana do postawienia (null = jeszcze nic).</summary>
        public string WybranaBudowla;

        private (int X, int Y)? _kursor;

        /// <summary>Czy starczy składników na budowlę (plecak razem z magazynem).</summary>
        public bool Stac(string klucz)
        {
            return Koszty.TryGetValue(klucz, out KeyValuePair<string, int>[] koszt) && Stac(koszt);
        }

        /// <summary>Kafel, którego dotyczy budowanie: pod kursorem, a bez myszy — przed bohaterem.</summary>
        public (int X, int Y) KafelBudowy()
        {
            return _kursor ?? KaflPrzed();
        }

        /// <summary>Czemu nie można tu postawić budowli (komunikat dla gracza) albo null, gdy można.</summary>
        public string PowodBudowy(string klucz, int x, int y)
        {
            if (WymaganySzczebel(klucz) > Szczebel)
            {
                return $"Najpierw rozwiń osadę: {Szczeble[WymaganySzczebel(klucz)].Nazwa.ToLowerInvariant()}.";
            }
            if (BrakujaceBadanie(klucz) != null)
            {
                return $"Najpierw zbadaj: {BrakujaceBadanie(klucz)}.";
            }
            double dx = x + 0.5 - X, dy = y + 0.5 - Y;
            if (!KameraMiejska && dx * dx + dy * dy > ZasiegBudowy * ZasiegBudowy)
            {
                return "To za daleko — podejdź bliżej.";
            }
            string zajete = PowodStopy(klucz, x, y);
            if (zajete != null)
            {
                return zajete;
            }
            if (!WymagaBudowy(klucz) && !Stac(klucz))
            {
                string braki = string.Join(", ", Koszty[klucz].Select(p => $"{p.Value} {Nazwa(p.Key)}"));
                return $"Brakuje składników. Potrzeba: {braki}.";
            }
            return null;
        }

        /// <summary>Duch budowli na mapie: gdzie i czy wolno. Null, gdy nic nie jest wybrane.</summary>
        public (int X, int Y, string Klucz, bool Mozna)? PodgladBudowy()
        {
            if (!TrybBudowy || WybranaBudowla == null)
            {
                return null;
            }
            (int x, int y) = KafelBudowy();
            return (x, y, WybranaBudowla, PowodBudowy(WybranaBudowla, x, y) == null);
        }

        /// <summary>Lewy klik albo Enter w trybie budowania.</summary>
        private void PostawWybrana()
        {
            if (!TrybBudowy || WybranaBudowla == null)
            {
                return;
            }
            (int x, int y) = KafelBudowy();
            if (PostawNa(WybranaBudowla, x, y) && !WymagaBudowy(WybranaBudowla) && !Stac(WybranaBudowla))
            {
                WybranaBudowla = null;       // skończyły się składniki: nie zostawiamy czerwonego ducha
            }
        }

        /// <summary>Prawy klik albo Esc: najpierw wycofuje wybór, potem wychodzi z trybu i z panelu.</summary>
        public bool Wycofaj()
        {
            if (WybranaBudowla != null)
            {
                WybranaBudowla = null;
                return true;
            }
            if (TrybBudowy || PanelOtwarty)
            {
                TrybBudowy = false;
                PanelOtwarty = false;
                GoscOtwarty = false;
                HandelOtwarty = false;
                BadaniaOtwarte = false;
                PostacOtwarta = false;
                return true;
            }
            return false;
        }

        /// <summary>Kafelek albo skrót klawiszowy o danym identyfikatorze.</summary>
        public void Kliknij(string id)
        {
            if (string.IsNullOrEmpty(id) || Martwy)
            {
                return;
            }
            if (Spi)
            {
                Spi = false;
                Pisz("Wstajesz.");
                if (id == "a:spij")
                {
                    return;
                }
            }
            if (KameraMiejska && (id == "a:jedz" || id == "a:spij" || id == "a:magazyn"))
            {
                return;     // to polecenia dla bohatera, a on teraz czeka
            }
            if (id == "a:bohater")
            {
                PrzelaczBohatera();
                return;
            }
            string wartosc = id.Length > 2 ? id.Substring(2) : "";
            if (id.StartsWith("g:") || id.StartsWith("h:") || id.StartsWith("x:"))
            {
                KliknijLudzie(id);
                return;
            }
            if (id.StartsWith("t:"))
            {
                KliknijHandel(id);
                return;
            }
            if (id.StartsWith("n:"))
            {
                KliknijBadania(id);
                return;
            }
            if (id.StartsWith("p:"))
            {
                KliknijPostac(id);
                return;
            }
            if (id.StartsWith("k:"))
            {
                Kategoria = wartosc;
                WybranaBudowla = null;
            }
            else if (id.StartsWith("r:"))
            {
                DodajZlecenie(wartosc);
            }
            else if (id.StartsWith("b:"))
            {
                WybranaBudowla = WybranaBudowla == wartosc ? null : wartosc;
            }
            else if (id.StartsWith("s:"))
            {
                UzyjSpecjala(wartosc);
            }
            else if (id.StartsWith("z:"))
            {
                UstawZajecieWybranego(wartosc);
            }
            else if (id.StartsWith("o:"))
            {
                if (int.TryParse(wartosc, out int nr) && nr >= 0 && nr < Obozowisko.Osadnicy.Count)
                {
                    Wybrany = nr;
                }
            }
            else if (id == "a:buduj")
            {
                TrybBudowy = !TrybBudowy;
                WybranaBudowla = null;
                PanelOtwarty = false;
                PostacOtwarta = false;
                PoprawKategorie();
            }
            else if (id == "a:osada")
            {
                bool inny = HandelOtwarty || BadaniaOtwarte || PostacOtwarta;
                HandelOtwarty = false;
                BadaniaOtwarte = false;
                PostacOtwarta = false;
                if (inny)
                {
                    PanelOtwarty = false;
                }
                GoscOtwarty = false;
                PanelOtwarty = !PanelOtwarty;
                TrybBudowy = false;
                WybranaBudowla = null;
            }
            else if (id == "a:magazyn")
            {
                Zloz();
            }
            else if (id == "a:jedz")
            {
                Jedz();
            }
            else if (id == "a:spij")
            {
                ZacznijSen();
            }
        }

        private void UstawZajecieWybranego(string zajecie)
        {
            List<Osadnik> ludzie = Obozowisko.Osadnicy;
            if (Wybrany < 0 || Wybrany >= ludzie.Count)
            {
                return;
            }
            Osadnik o = ludzie[Wybrany];
            bool bylStraznik = o.Zajecie == "straznik";
            if (zajecie == "rzemieslnik")
            {
                if (!Stacje.Any(StoiStacja))
                {
                    Pisz("Rzemieślnik potrzebuje zakładu: warsztatu, tartaku albo kuźni.");
                    return;
                }
                o.Zajecie = zajecie;
                Pisz($"{o.Imie} zostaje: rzemieślnik.");
            }
            else
            {
                Pisz(Osada.UstawZajecie(Obozowisko, o, zajecie));
            }
            PostacOsadnika p = Postacie.FirstOrDefault(q => q.O == o);
            if (p != null && bylStraznik != (o.Zajecie == "straznik"))
            {
                p.Plan = DomyslnyPlan(o.Zajecie);
            }
            if (p != null && SrodekObozu().HasValue)
            {
                NowyCel(p, SrodekObozu().Value, false);
            }
        }
    }
}
