namespace GraSimply.Logika.Wolny
{
    /// <summary>Talenty bohatera (zadanie 2 wypełnia ten plik). Na razie zaślepki o neutralnych wartościach.</summary>
    public sealed partial class SwiatWolny
    {
        /// <summary>Talent ratujący przed śmiercią: true, gdy bohater ma zostać z 1 HP (zużywa ratunek).</summary>
        private bool RatunekTalentow()
        {
            return false;
        }

        /// <summary>Mnożnik obrażeń zadawanych wrogowi wynikający z talentów.</summary>
        private double MnoznikObrazenTalentow(Wrog cel)
        {
            return 1.0;
        }

        /// <summary>Mnożnik ran odnoszonych przez bohatera wynikający z talentów.</summary>
        private double MnoznikRanTalentow()
        {
            return 1.0;
        }
    }
}
