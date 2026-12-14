using System.Collections.Generic;
using System.Linq;

namespace GraSimply.Logika.Wolny
{
    /// <summary>
    /// Badania z gry fabularnej w trybie przetrwania. Liczy je ten sam kod (<see cref="Badania"/>, wywoływany
    /// z <see cref="Osada.DzienOsady"/>): badacze w skryptorium zbierają punkty wiedzy, a projekty otwierają
    /// epoki i nowe budowle. Poziom skryptorium to liczba skryptoriów na mapie. Tu jest tylko wybór projektu
    /// z panelu i to, które budowle przetrwania czekają na badanie.
    /// </summary>
    public sealed partial class SwiatWolny
    {
        public const int ProjektowNaStrone = 6;

        /// <summary>Budowle, które w trybie przetrwania wymagają badania; reszta była dostępna od początku i tak zostaje.</summary>
        private static readonly string[] ZBadan = { "huta", "karawanseraj", "laboratorium" };

        public bool BadaniaOtwarte;
        public int StronaBadan;

        /// <summary>Nazwa badania, które otwiera budowlę, albo null, gdy nic nie blokuje.</summary>
        public string BrakujaceBadanie(string klucz)
        {
            if (!ZBadan.Contains(klucz) || Badania.MaksPoziom(Obozowisko, klucz) >= 1)
            {
                return null;
            }
            string id = Badania.ProjektDla(klucz, 1);
            return id == null ? null : Badania.Opis(id).Nazwa;
        }

        /// <summary>
        /// Co projekt naprawdę daje w trybie przetrwania. Poziom budynku to tu liczba budynków na mapie, a chaty
        /// liczą się z namiotów i chat, więc limity z gry fabularnej nic nie zmieniają: zostają premie do zawodów,
        /// epoki i budowle, które czekają na badanie.
        /// </summary>
        public static List<string> EfektyWPrzetrwaniu(string id)
        {
            Projekt p = Badania.Opis(id);
            var efekty = new List<string>();
            foreach (KeyValuePair<string, int> o in p.Odblokowuje)
            {
                if (ZBadan.Contains(o.Key) && o.Value == 1)
                {
                    efekty.Add("budowa: " + NazwaBudowli(o.Key));
                }
            }
            foreach (KeyValuePair<string, double> b in p.Bonus)
            {
                efekty.Add($"{Osada.Zajecie(b.Key).Nazwa} +{Liczby.ZaokragliDoInt((b.Value - 1) * 100)}%");
            }
            if (p.EraPo > 0)
            {
                efekty.Add($"epoka {p.EraPo}");
            }
            if (efekty.Count == 0)
            {
                efekty.Add("prowadzi do dalszych badań");
            }
            return efekty;
        }

        /// <summary>Projekty do wyboru: najpierw te, które można badać teraz.</summary>
        public List<string> ProjektyWPanelu()
        {
            return Badania.Dostepne(Obozowisko);
        }

        /// <summary>Kafelki badań: „n:otworz”, „n:dalej” (kolejna strona) i „n:projekt”.</summary>
        private void KliknijBadania(string id)
        {
            if (id == "n:otworz")
            {
                if (!Budowle.ContainsValue("skryptorium"))
                {
                    Pisz("Najpierw postaw skryptorium.");
                    return;
                }
                BadaniaOtwarte = !BadaniaOtwarte;
                PanelOtwarty = BadaniaOtwarte;
                GoscOtwarty = false;
                HandelOtwarty = false;
                PostacOtwarta = false;
                TrybBudowy = false;
                StronaBadan = 0;
                return;
            }
            if (!BadaniaOtwarte)
            {
                return;
            }
            if (id == "n:dalej")
            {
                int stron = (ProjektyWPanelu().Count + ProjektowNaStrone - 1) / ProjektowNaStrone;
                StronaBadan = stron <= 1 ? 0 : (StronaBadan + 1) % stron;
                return;
            }
            Pisz(Badania.WybierzProjekt(Obozowisko, id.Substring(2)).Trim().Replace("📜", "").Trim());
        }
    }
}
