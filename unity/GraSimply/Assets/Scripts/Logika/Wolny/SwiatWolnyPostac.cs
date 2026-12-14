using System;
using System.Collections.Generic;

namespace GraSimply.Logika.Wolny
{
    /// <summary>
    /// Bohater Przetrwania rośnie: doświadczenie i poziomy, atrybuty od używania, maks. HP i mnożniki obrażeń.
    /// Stan żyje w ukrytym <see cref="Gracz"/> (<c>Obozowisko</c>), więc talenty z osady działają same.
    /// </summary>
    public sealed partial class SwiatWolny
    {
        /// <summary>Klasa bohatera; null = Wędrowiec (bez klasy).</summary>
        public string KlasaBohatera;

        /// <summary>Ile razy trzeba użyć atrybutu, żeby wzrósł o 1.</summary>
        public static readonly Dictionary<string, int> ProgUzyc = new Dictionary<string, int>
        {
            { "sila", 40 },          // trafienia
            { "zrecznosc", 25 },     // uniki i parowania
            { "kondycja", 120 },     // sekundy pracy przy budowie
            { "madrosc", 60 },       // zbiory
            { "inteligencja", 5 },   // ukończone zlecenia
            { "charyzma", 3 },       // przyjęcia przybyszów i karawany
        };

        /// <summary>Liczniki użyć atrybutów (zapisywane razem z atrybutem).</summary>
        public readonly Dictionary<string, int> LicznikiAtrybutow = new Dictionary<string, int>();

        private double _sekundyPracy;

        public int PoziomBohatera => Obozowisko.Poziom;

        /// <summary>Maks. HP: 100, +5 za poziom, +3 za punkt kondycji ponad 10, plus premie klasy, pochodzenia i cech.</summary>
        public double MaxHp => 100 + 5 * (PoziomBohatera - 1) + 3 * (Atr("kondycja") - 10) + PremiaHpKlasy() + PremiaHpPochodzeniaICech();

        /// <summary>Wartość atrybutu bohatera; bez wpisu 10, jak u Wędrowca.</summary>
        public int Atr(string klucz)
        {
            return Obozowisko.Atrybuty != null && Obozowisko.Atrybuty.TryGetValue(klucz, out int v) ? v : 10;
        }

        /// <summary>Mnożnik obrażeń zadawanych wrogowi: siła, talenty, klasa i cechy.</summary>
        public double MnoznikObrazen(Wrog cel)
        {
            return (1 + 0.04 * (Atr("sila") - 10)) * MnoznikObrazenTalentow(cel) * MnoznikObrazenKlasy(cel) * MnoznikObrazenCech();
        }

        /// <summary>Mnożnik ran odnoszonych przez bohatera: talenty, klasa i cechy.</summary>
        public double MnoznikRan()
        {
            return MnoznikRanTalentow() * MnoznikRanKlasy() * MnoznikRanCech();
        }

        /// <summary>Ratunek przed śmiercią (talent): true = bohater zostaje z 1 HP.</summary>
        public bool UratujPrzedSmiercia()
        {
            return RatunekTalentow();
        }

        /// <summary>Dodaje doświadczenie i awansuje według progów <see cref="Gracz.ExpProgi"/> (maks. 11. poziom).</summary>
        public void DodajDoswiadczenie(int ile, string zaCo)
        {
            if (ile <= 0)
            {
                return;
            }
            Gracz g = Obozowisko;
            g.Exp += ile;
            while (g.Poziom < Gracz.ExpProgi.Length && g.Exp >= Gracz.ExpProgi[g.Poziom])
            {
                g.Poziom++;
                g.PunktyTalentow += 1;
                Pisz($"Awans! Masz {g.Poziom}. poziom i punkt talentu ({zaCo}).");
            }
        }

        /// <summary>Jedno użycie atrybutu; po progu użyć atrybut rośnie o 1, do <see cref="Atrybuty.MaxAtrybut"/>.</summary>
        public void UzyjAtrybutu(string atrybut)
        {
            if (!ProgUzyc.TryGetValue(atrybut, out int prog))
            {
                return;
            }
            LicznikiAtrybutow.TryGetValue(atrybut, out int licznik);
            licznik++;
            if (licznik >= prog)
            {
                licznik = 0;
                int wartosc = Atr(atrybut);
                if (wartosc < Logika.Atrybuty.MaxAtrybut)
                {
                    Obozowisko.Atrybuty[atrybut] = wartosc + 1;
                    Pisz($"{Logika.Atrybuty.Opisy[atrybut].Nazwa} rośnie do {wartosc + 1}.");
                }
            }
            LicznikiAtrybutow[atrybut] = licznik;
        }

        /// <summary>Czas pracy bohatera przy budowie: co pełną sekundę liczy się do kondycji.</summary>
        private void PracaBohatera(double dt)
        {
            _sekundyPracy += dt;
            while (_sekundyPracy >= 1.0)
            {
                _sekundyPracy -= 1.0;
                UzyjAtrybutu("kondycja");
            }
        }
    }
}
