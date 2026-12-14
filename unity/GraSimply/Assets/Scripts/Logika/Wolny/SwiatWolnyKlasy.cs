namespace GraSimply.Logika.Wolny
{
    /// <summary>Klasa bohatera wybierana na 3. poziomie (zadanie 3 wypełnia ten plik). Na razie zaślepki.</summary>
    public sealed partial class SwiatWolny
    {
        /// <summary>Ciosy specjalne dostępne teraz: Wędrowiec ma wir, szarżę i okrzyk, klasa dostanie własne.</summary>
        public (string Id, string Nazwa, string Klawisz, double Czas)[] SpecjalneTeraz => Specjalne;

        /// <summary>Premia do maks. HP wynikająca z klasy.</summary>
        private double PremiaHpKlasy()
        {
            return 0;
        }

        /// <summary>Mnożnik obrażeń zadawanych wrogowi wynikający z klasy.</summary>
        private double MnoznikObrazenKlasy(Wrog cel)
        {
            return 1.0;
        }

        /// <summary>Mnożnik ran odnoszonych przez bohatera wynikający z klasy.</summary>
        private double MnoznikRanKlasy()
        {
            return 1.0;
        }
    }
}
