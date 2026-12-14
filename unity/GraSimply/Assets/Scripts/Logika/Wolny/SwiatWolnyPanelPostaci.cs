using System.Linq;

namespace GraSimply.Logika.Wolny
{
    /// <summary>
    /// Panel postaci (klawisz P): stan i klikanie. Zakładki to „postac”, „cechy”, „klasa”, „wspomnienie”
    /// i sześć gałęzi talentów, po jednej naraz, bo panel boczny mieści tylko kilka wierszy.
    /// Identyfikatory kafelków: „p:otworz”, „p:galaz:&lt;id&gt;”, „p:t:&lt;talent&gt;”, „p:k:&lt;klasa&gt;”, „p:poch:&lt;klucz&gt;”.
    /// </summary>
    public sealed partial class SwiatWolny
    {
        public bool PostacOtwarta;

        /// <summary>Wybrana zakładka panelu; użyj <see cref="AktywnaZakladkaPostaci"/>, bo zakładka bywa już niedostępna.</summary>
        public string ZakladkaPostaci = "postac";

        /// <summary>Czy bohater może teraz wybrać klasę: raz na grę, od 3. poziomu.</summary>
        public bool MoznaWybracKlase => KlasaBohatera == null && PoziomBohatera >= PoziomWyboruKlasy;

        /// <summary>Zakładki, które da się teraz otworzyć, w kolejności z panelu.</summary>
        public System.Collections.Generic.List<string> ZakladkiPostaci()
        {
            var z = new System.Collections.Generic.List<string> { "postac" };
            if (WspomnieniaDoWyboru.Count > 0)
            {
                z.Add("wspomnienie");
            }
            if (MoznaWybracKlase)
            {
                z.Add("klasa");
            }
            if (Obozowisko.Cechy.Count > 0)
            {
                z.Add("cechy");
            }
            z.AddRange(Talenty.Galezie.Select(g => g.Id));
            return z;
        }

        /// <summary>Wybrana zakładka albo „postac”, gdy wybrana zniknęła (klasa już wybrana, wspomnienie rozstrzygnięte).</summary>
        public string AktywnaZakladkaPostaci()
        {
            return ZakladkiPostaci().Contains(ZakladkaPostaci) ? ZakladkaPostaci : "postac";
        }

        private void KliknijPostac(string id)
        {
            if (id == "p:otworz")
            {
                PostacOtwarta = !PostacOtwarta;
                PanelOtwarty = PostacOtwarta;
                GoscOtwarty = false;
                HandelOtwarty = false;
                BadaniaOtwarte = false;
                TrybBudowy = false;
                WybranaBudowla = null;
                if (PostacOtwarta)
                {
                    // Sprawa, która czeka na decyzję, otwiera się pierwsza.
                    ZakladkaPostaci = WspomnieniaDoWyboru.Count > 0 ? "wspomnienie" : MoznaWybracKlase ? "klasa" : AktywnaZakladkaPostaci();
                }
                return;
            }
            if (!PostacOtwarta)
            {
                return;
            }
            if (id.StartsWith("p:galaz:"))
            {
                string galaz = id.Substring("p:galaz:".Length);
                if (ZakladkiPostaci().Contains(galaz))
                {
                    ZakladkaPostaci = galaz;
                }
            }
            else if (id.StartsWith("p:t:"))
            {
                WykupTalent(id.Substring("p:t:".Length));
            }
            else if (id.StartsWith("p:k:"))
            {
                if (WybierzKlase(id.Substring("p:k:".Length)))
                {
                    ZakladkaPostaci = "postac";
                }
            }
            else if (id.StartsWith("p:poch:"))
            {
                if (WybierzPochodzenie(id.Substring("p:poch:".Length)))
                {
                    ZakladkaPostaci = "postac";
                }
            }
        }
    }
}
