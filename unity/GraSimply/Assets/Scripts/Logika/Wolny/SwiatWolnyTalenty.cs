using System;
using System.Collections.Generic;
using System.Linq;

namespace GraSimply.Logika.Wolny
{
    /// <summary>
    /// Talenty bohatera Przetrwania: wykup za punkty (wzór: <c>game/talenty.py</c>) i efekty w czasie rzeczywistym.
    /// Stan żyje w <c>Obozowisko</c> (<see cref="Gracz.Talenty"/>, <see cref="Gracz.PunktyTalentow"/>), więc talenty osady
    /// (gospodarz, wódz, lichwiarz) liczy <see cref="Osada"/>. Tu są tylko mnożniki i premie dla walki, głodu, budowy, rzemiosła i handlu.
    /// </summary>
    public sealed partial class SwiatWolny
    {
        /// <summary>Z tylu kafli stojący wróg rusza na bohatera; Szósty zmysł zmniejsza to do 6.</summary>
        public double ZasiegBudzeniaWroga => Ma("szosty_zmysl") ? 6.0 : 9.0;

        private int _nieustepliwyDzien = -1;
        private int _licznikZbiorow;

        private bool Ma(string klucz)
        {
            return Obozowisko.MaTalent(klucz);
        }

        // ------------------------------------------------------------------ //
        //  Wykup                                                              //
        // ------------------------------------------------------------------ //

        /// <summary>Dlaczego talentu nie da się teraz wykupić; null = można.</summary>
        public string PowodTalentu(string klucz)
        {
            (string Galaz, int Stopien)? gdzie = Talenty.Znajdz(klucz);
            if (gdzie == null)
            {
                return "nieznany talent";
            }
            if (Ma(klucz))
            {
                return "już masz";
            }
            if (Talenty.GalezZablokowana(gdzie.Value.Galaz))
            {
                return Talenty.PowodUmyslu;
            }
            if (gdzie.Value.Stopien > 1)
            {
                var galaz = Talenty.Galezie.First(g => g.Id == gdzie.Value.Galaz);
                if (!Ma(galaz.Wezly[gdzie.Value.Stopien - 2].Klucz))
                {
                    return "wymaga poprzedniego";
                }
            }
            int prog = Talenty.ProgPoziomu[gdzie.Value.Stopien];
            if (PoziomBohatera < prog)
            {
                return $"od poziomu {prog}";
            }
            if (Obozowisko.PunktyTalentow <= 0)
            {
                return "brak punktów";
            }
            return null;
        }

        /// <summary>Wykupuje talent za punkt. Przy odmowie nic się nie zmienia, a powód trafia do dziennika.</summary>
        public bool WykupTalent(string klucz)
        {
            string powod = PowodTalentu(klucz);
            if (powod != null)
            {
                Pisz($"Nie można wykupić talentu: {powod}.");
                return false;
            }
            Obozowisko.Talenty.Add(klucz);
            Obozowisko.PunktyTalentow--;
            (string Nazwa, string Opis) o = Talenty.Opis(klucz).Value;
            Pisz($"Nowy talent: {o.Nazwa}. {o.Opis}");
            PotrzebnyZapis = true;
            return true;
        }

        // ------------------------------------------------------------------ //
        //  Walka                                                              //
        // ------------------------------------------------------------------ //

        /// <summary>Talent ratujący przed śmiercią: raz na dobę bohater zostaje z 1 HP.</summary>
        private bool RatunekTalentow()
        {
            if (!Ma("nieustepliwy") || _nieustepliwyDzien == Dzien)
            {
                return false;
            }
            _nieustepliwyDzien = Dzien;
            Pisz("Nieustępliwy: zostajesz na nogach z resztką sił.");
            return true;
        }

        /// <summary>Mnożnik obrażeń zadawanych wrogowi: Zabójca potworów dokłada 20% przeciw wojownikom i magom.</summary>
        private double MnoznikObrazenTalentow(Wrog cel)
        {
            bool potwor = cel != null && (cel.Typ == TypWroga.Wojownik || cel.Typ == TypWroga.Mag);
            return Ma("zabojca_potworow") && potwor ? 1.2 : 1.0;
        }

        /// <summary>Mnożnik ran odnoszonych przez bohatera: Twarda skóra to −10%.</summary>
        private double MnoznikRanTalentow()
        {
            return Ma("twarda_skora") ? 0.9 : 1.0;
        }

        /// <summary>Mnożnik ciosu po udanym parowaniu: ×2,6, a z Kontrą ×3,2.</summary>
        public double MnoznikRiposty => Ma("kontra") ? 3.2 : 2.6;

        /// <summary>Premia miecza do obrażeń: +35%, a u Mistrza kuźni +50%.</summary>
        public double MnoznikMiecza => Ma("mistrz_kuzni") ? 1.5 : 1.35;

        /// <summary>Mnożnik ran w zbroi: −25%, a u Mistrza kuźni −35%.</summary>
        public double MnoznikZbroi => Ma("mistrz_kuzni") ? 0.65 : 0.75;

        /// <summary>Czas zachwiania po ciosie; Zahartowany w boju skraca go o połowę.</summary>
        public double CzasZachwiania(double podstawowy)
        {
            return Ma("zahartowany_w_boju") ? podstawowy * 0.5 : podstawowy;
        }

        /// <summary>Czas odnowienia ciosu specjalnego; Kamień filozoficzny skraca go o 30%.</summary>
        public double OdnowienieSpecjalnego(double podstawowe)
        {
            return Ma("kamien_filozoficzny") ? podstawowe * 0.7 : podstawowe;
        }

        /// <summary>Strzały wież i ciosy strażników: Strateg dodaje 25%.</summary>
        public double MnoznikStratega => Ma("strateg") ? 1.25 : 1.0;

        // ------------------------------------------------------------------ //
        //  Przetrwanie                                                        //
        // ------------------------------------------------------------------ //

        /// <summary>Tempo spadku głodu: Oszczędny to 25% wolniej.</summary>
        private double MnoznikGlodu => Ma("oszczedny") ? 0.75 : 1.0;

        /// <summary>Utrata HP z głodu i zmęczenia: Hartowany zmniejsza ją o połowę.</summary>
        private double MnoznikStratyGlodu => Ma("hartowany") ? 0.5 : 1.0;

        /// <summary>Tempo regeneracji HP: Polowy medyk to dwa razy szybciej.</summary>
        private double MnoznikRegeneracji => Ma("polowy_medyk") ? 2.0 : 1.0;

        /// <summary>Ile głodu zaspokaja jedzenie: Zielarz dodaje 30%.</summary>
        private double MnoznikJedzenia => Ma("zielarz") ? 1.3 : 1.0;

        /// <summary>Dodatkowa sztuka ze zbioru: Tropiciel dokłada jedną co drugi zbiór.</summary>
        public int PremiaZbioru()
        {
            if (!Ma("tropiciel"))
            {
                return 0;
            }
            _licznikZbiorow++;
            return _licznikZbiorow % 2 == 0 ? 1 : 0;
        }

        // ------------------------------------------------------------------ //
        //  Osada, rzemiosło, handel                                           //
        // ------------------------------------------------------------------ //

        /// <summary>Materiały etapu budowy: Architekt obniża je o 20%, zaokrąglając w górę.</summary>
        public KeyValuePair<string, int>[] MaterialyEtapu(EtapBudowy etap)
        {
            if (!Ma("architekt"))
            {
                return etap.Materialy;
            }
            return etap.Materialy.Select(m => new KeyValuePair<string, int>(m.Key, (int)Math.Ceiling(m.Value * 0.8 - 1e-9))).ToArray();
        }

        /// <summary>Koszt budowli pokazany na kafelku: dokładnie to, co zapłacą kolejne etapy (z Architektem).</summary>
        public KeyValuePair<string, int>[] KosztBudowli(string klucz)
        {
            if (!BudowaZEtapami || !Etapy.TryGetValue(klucz, out EtapBudowy[] etapy))
            {
                return BudowaZEtapami ? KosztCalkowity(klucz) : Koszty[klucz];
            }
            return etapy.SelectMany(MaterialyEtapu).GroupBy(m => m.Key)
                        .Select(g => new KeyValuePair<string, int>(g.Key, g.Sum(m => m.Value))).ToArray();
        }

        /// <summary>Dodatek do szansy na przybysza (0–1): Legenda osady daje 15 punktów procentowych.</summary>
        public double PremiaPrzybysza => Ma("legenda_osady") ? 0.15 : 0.0;

        /// <summary>Tempo zleceń w zakładach: Eksperymentator to o 30% szybciej.</summary>
        public double TempoZlecen => Ma("eksperymentator") ? 1.3 : 1.0;

        /// <summary>Alchemik: 30% szans na dodatkową sztukę wyrobu.</summary>
        private int DodatkowaSztukaWyrobu()
        {
            return Ma("alchemik") && _rng.Losowa() < 0.3 ? 1 : 0;
        }

        /// <summary>Mnożnik ceny w handlu: Targowanie to 10% korzystniej (sprzedaż drożej, kupno taniej).</summary>
        private double MnoznikCenHandlu(bool kupno)
        {
            if (!Ma("targowanie"))
            {
                return 1.0;
            }
            return kupno ? 0.9 : 1.1;
        }

        /// <summary>Ryzyko napadu na karawanę (0–1): Konwój zmniejsza je o 40%.</summary>
        public double RyzykoKarawany(int odleglosc)
        {
            return Ryzyko(odleglosc) / 100.0 * (Ma("konwoj") ? 0.6 : 1.0);
        }

        /// <summary>Złoto z karawany: Sieć kupców to o 25% więcej.</summary>
        private double MnoznikZlotaKarawany => Ma("siec_kupcow") ? 1.25 : 1.0;

        /// <summary>Ładowność karawan: Książę kupiecki podwaja ją.</summary>
        private int MnoznikLadownosci => Ma("ksiaze_kupiecki") ? 2 : 1;
    }
}
