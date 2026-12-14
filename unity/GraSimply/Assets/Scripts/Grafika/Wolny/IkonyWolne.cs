using GraSimply.Grafika.Mroczny;

namespace GraSimply.Grafika.Wolny
{
    /// <summary>Małe ikony kafelków, około 24×24 piksele natywne, rysowane wokół środka (cx, cy).</summary>
    public static class IkonyWolne
    {
        public static void Rysuj(Plotno c, string klucz, int cx, int cy)
        {
            switch (klucz)
            {
                case "buduj":
                case "gornik":
                    c.Odcinek(Materialy.Deski[6], cx - 8, cy + 9, cx + 4, cy - 4);
                    c.Odcinek(Materialy.Deski[6], cx - 7, cy + 9, cx + 5, cy - 4);
                    c.Wypelnij(Materialy.Kamien[4], cx - 2, cy - 9, 12, 6);
                    c.Wypelnij(Materialy.Kamien[2], cx - 2, cy - 5, 12, 2);
                    break;
                case "magazyn":
                    c.Wypelnij(Materialy.Deski[3], cx - 10, cy - 5, 20, 14);
                    c.Wypelnij(Materialy.Deski[6], cx - 10, cy - 8, 20, 5);
                    c.Wypelnij(Materialy.Kosc[7], cx - 2, cy - 4, 4, 5);
                    break;
                case "osada":
                case "namiot":
                    Namiot(c, cx, cy);
                    break;
                case "jedz":
                case "mysliwy":
                    foreach ((int dx, int dy) in new[] { (-5, 1), (4, 2), (-1, -5) })
                    {
                        c.Elipsa(Materialy.SukmanaCzerwona[5], cx + dx - 4, cy + dy - 4, 8, 8);
                    }
                    c.Wypelnij(Materialy.Listowie[6], cx - 1, cy - 10, 4, 3);
                    break;
                case "spij":
                case "bezczynny":
                    c.Elipsa(Materialy.Kosc[7], cx - 8, cy - 8, 16, 16);
                    c.Elipsa(Materialy.Pyl[0], cx - 3, cy - 10, 14, 14);
                    break;
                case "skryptorium":
                case "badacz":
                    c.Wypelnij(new Barwa(236, 220, 176), cx - 8, cy - 9, 16, 18);
                    c.Wypelnij(Materialy.Deski[6], cx - 8, cy - 9, 16, 2);
                    c.Wypelnij(Materialy.Deski[6], cx - 8, cy + 7, 16, 2);
                    c.Odcinek(Materialy.Kamien[2], cx - 5, cy - 3, cx + 5, cy - 3);
                    c.Odcinek(Materialy.Kamien[2], cx - 5, cy + 1, cx + 5, cy + 1);
                    break;
                case "huta":
                case "hutnik":
                case "zelazo":
                    c.Wypelnij(Materialy.Kamien[2], cx - 8, cy - 2, 16, 11);
                    c.Wypelnij(Materialy.Kamien[4], cx - 3, cy - 10, 6, 9);
                    c.Wypelnij(new Barwa(255, 140, 40), cx - 4, cy + 2, 8, 4);
                    break;
                case "karawanseraj":
                    c.Wypelnij(Materialy.Deski[3], cx - 10, cy - 4, 20, 9);
                    c.Elipsa(Materialy.Kamien[2], cx - 9, cy + 3, 6, 6);
                    c.Elipsa(Materialy.Kamien[2], cx + 3, cy + 3, 6, 6);
                    c.Wypelnij(new Barwa(236, 220, 176), cx - 8, cy - 9, 16, 5);
                    break;
                case "laboratorium":
                    c.Elipsa(new Barwa(120, 200, 140), cx - 7, cy - 2, 14, 12);
                    c.Wypelnij(Materialy.Kosc[7], cx - 2, cy - 10, 4, 9);
                    break;
                case "tracz":
                case "deski":
                    c.Wypelnij(Materialy.Deski[3], cx - 10, cy - 6, 20, 4);
                    c.Wypelnij(Materialy.Deski[6], cx - 10, cy - 1, 20, 4);
                    c.Wypelnij(Materialy.Deski[3], cx - 10, cy + 4, 20, 4);
                    break;
                case "droga":
                    c.Wypelnij(Materialy.Kamien[2], cx - 7, cy - 11, 14, 22);
                    c.Wypelnij(Materialy.Kamien[5], cx - 1, cy - 9, 2, 5);
                    c.Wypelnij(Materialy.Kamien[5], cx - 1, cy - 1, 2, 5);
                    c.Wypelnij(Materialy.Kamien[5], cx - 1, cy + 7, 2, 3);
                    break;
                case "dom":
                    c.Wypelnij(Materialy.Deski[3], cx - 8, cy - 2, 16, 11);
                    c.Odcinek(Materialy.Deski[6], cx - 10, cy - 2, cx, cy - 10);
                    c.Odcinek(Materialy.Deski[6], cx + 10, cy - 2, cx, cy - 10);
                    c.Wypelnij(Materialy.Kamien[2], cx - 2, cy + 3, 4, 6);
                    break;
                case "sklad":
                    c.Wypelnij(Materialy.Deski[3], cx - 11, cy - 6, 22, 15);
                    c.Wypelnij(Materialy.Deski[6], cx - 11, cy - 8, 22, 3);
                    c.Wypelnij(Materialy.Kamien[2], cx - 4, cy, 8, 9);
                    break;
                case "wyburz":
                    c.Odcinek(new Barwa(232, 96, 80), cx - 8, cy - 8, cx + 8, cy + 8);
                    c.Odcinek(new Barwa(232, 96, 80), cx - 8, cy + 8, cx + 8, cy - 8);
                    c.Odcinek(new Barwa(232, 96, 80), cx - 7, cy - 8, cx + 9, cy + 8);
                    c.Odcinek(new Barwa(232, 96, 80), cx - 7, cy + 8, cx + 9, cy - 8);
                    break;
                case "bohater":
                    c.Elipsa(Materialy.Kosc[7], cx - 4, cy - 10, 8, 8);
                    c.Wypelnij(Materialy.Kamien[4], cx - 5, cy - 2, 10, 11);
                    break;
                case "farma":
                case "rolnik":
                    c.Wypelnij(Materialy.Kora[1], cx - 11, cy + 3, 22, 6);
                    foreach (int ox in new[] { -8, -3, 2, 7 })
                    {
                        c.Wypelnij(new Barwa(216, 184, 72), cx + ox, cy - 8, 2, 12);
                        c.Wypelnij(new Barwa(240, 212, 104), cx + ox - 1, cy - 10, 4, 4);
                    }
                    break;
                case "spichlerz":
                    c.Wypelnij(Materialy.Deski[3], cx - 9, cy - 3, 18, 12);
                    c.Odcinek(Materialy.Deski[6], cx - 11, cy - 3, cx, cy - 10);
                    c.Odcinek(Materialy.Deski[6], cx + 11, cy - 3, cx, cy - 10);
                    c.Wypelnij(new Barwa(216, 184, 72), cx - 3, cy + 1, 6, 8);
                    break;
                case "tawerna":
                    c.Wypelnij(Materialy.Deski[3], cx - 7, cy - 6, 12, 15);
                    c.Wypelnij(Materialy.Kosc[7], cx - 7, cy - 9, 12, 4);
                    c.Obramowanie(Materialy.Deski[6], cx + 5, cy - 3, 5, 8, 1);
                    break;
                case "lecznica":
                case "uzdrowiciel":
                    c.Wypelnij(new Barwa(214, 48, 38), cx - 3, cy - 9, 6, 18);
                    c.Wypelnij(new Barwa(214, 48, 38), cx - 9, cy - 3, 18, 6);
                    break;
                case "targ":
                case "handlarz":
                    c.Wypelnij(new Barwa(214, 48, 38), cx - 11, cy - 9, 22, 6);
                    c.Wypelnij(Materialy.Deski[6], cx - 10, cy - 3, 2, 12);
                    c.Wypelnij(Materialy.Deski[6], cx + 8, cy - 3, 2, 12);
                    c.Wypelnij(Materialy.Deski[3], cx - 8, cy + 2, 16, 4);
                    break;
                case "warsztat":
                    c.Wypelnij(Materialy.Deski[3], cx - 11, cy - 2, 22, 4);
                    c.Wypelnij(Materialy.Deski[6], cx - 9, cy + 2, 3, 8);
                    c.Wypelnij(Materialy.Deski[6], cx + 6, cy + 2, 3, 8);
                    c.Wypelnij(Materialy.Kamien[4], cx - 5, cy - 8, 8, 5);
                    break;
                case "tartak":
                    c.Elipsa(Materialy.Kamien[4], cx - 9, cy - 9, 18, 18);
                    c.Elipsa(Materialy.Kamien[2], cx - 3, cy - 3, 6, 6);
                    c.Wypelnij(Materialy.Deski[3], cx - 12, cy + 6, 24, 4);
                    break;
                case "kuznia":
                    c.Wypelnij(Materialy.Kamien[2], cx - 10, cy + 4, 20, 6);
                    c.Wypelnij(Materialy.Kamien[4], cx - 12, cy - 3, 24, 6);
                    c.Wypelnij(Materialy.Kamien[2], cx + 2, cy - 7, 8, 5);
                    break;
                case "budowniczy":
                    c.Odcinek(Materialy.Deski[6], cx - 8, cy + 9, cx + 4, cy - 4);
                    c.Wypelnij(Materialy.Kamien[4], cx - 2, cy - 9, 12, 6);
                    break;
                case "rzemieslnik":
                    c.Wypelnij(Materialy.Deski[3], cx - 10, cy - 5, 20, 14);
                    c.Wypelnij(Materialy.Kamien[4], cx - 4, cy - 10, 8, 6);
                    break;
                case "palisada":
                    foreach (int ox in new[] { -9, -3, 3, 9 })
                    {
                        c.Wypelnij(Materialy.Deski[3], cx + ox - 2, cy - 7, 5, 17);
                        c.Wypelnij(Materialy.Deski[6], cx + ox - 1, cy - 10, 3, 3);
                    }
                    c.Wypelnij(Materialy.Kora[1], cx - 11, cy - 2, 23, 2);
                    break;
                case "brama":
                    c.Wypelnij(Materialy.Deski[3], cx - 11, cy - 9, 4, 19);
                    c.Wypelnij(Materialy.Deski[3], cx + 7, cy - 9, 4, 19);
                    c.Wypelnij(Materialy.Deski[6], cx - 11, cy - 11, 22, 4);
                    c.Wypelnij(Materialy.Kora[1], cx - 6, cy - 6, 12, 2);
                    break;
                case "wieza":
                    c.Wypelnij(Materialy.Kamien[2], cx - 5, cy - 4, 10, 14);
                    c.Wypelnij(Materialy.Kamien[4], cx - 7, cy - 7, 14, 4);
                    for (int r = 0; r < 5; r++)
                    {
                        c.Wypelnij(Materialy.SukmanaCzerwona[5], cx - 6 + r, cy - 8 - r, 12 - 2 * r, 1);
                    }
                    break;
                case "straznik":
                    c.Wypelnij(Materialy.Kamien[4], cx - 8, cy - 8, 16, 11);
                    for (int r = 0; r < 8; r++)
                    {
                        c.Wypelnij(Materialy.Kamien[4], cx - 8 + r, cy + 3 + r, 16 - 2 * r, 1);
                    }
                    c.Wypelnij(Materialy.SukmanaCzerwona[5], cx - 1, cy - 6, 2, 13);
                    c.Wypelnij(Materialy.SukmanaCzerwona[5], cx - 5, cy - 2, 10, 2);
                    break;
                case "wir":
                    c.Elipsa(Materialy.Kosc[7], cx - 10, cy - 10, 20, 20, 2);
                    c.Elipsa(Materialy.Kamien[4], cx - 5, cy - 5, 10, 10, 2);
                    c.Wypelnij(Materialy.Kosc[7], cx + 6, cy - 12, 6, 3);
                    break;
                case "szarza":
                    foreach (int ox in new[] { -10, -3, 4 })
                    {
                        c.Odcinek(Materialy.Kosc[7], cx + ox, cy - 7, cx + ox + 6, cy);
                        c.Odcinek(Materialy.Kosc[7], cx + ox + 6, cy, cx + ox, cy + 7);
                    }
                    break;
                case "okrzyk":
                    c.Elipsa(Materialy.SukmanaCzerwona[5], cx - 4, cy - 4, 8, 8);
                    c.Elipsa(Materialy.Kosc[7], cx - 9, cy - 9, 18, 18, 1);
                    c.Elipsa(Materialy.Kosc[6], cx - 13, cy - 13, 26, 26, 1);
                    break;
                case "furia":
                    c.Elipsa(Materialy.SukmanaCzerwona[5], cx - 9, cy - 9, 18, 18);
                    c.Odcinek(Materialy.Kosc[7], cx - 6, cy - 9, cx, cy + 8);
                    c.Odcinek(Materialy.Kosc[7], cx + 6, cy - 9, cx, cy + 8);
                    break;
                case "kula_ognia":
                    c.Elipsa(new Barwa(255, 120, 30), cx - 8, cy - 8, 16, 16);
                    c.Elipsa(new Barwa(255, 220, 90), cx - 4, cy - 4, 8, 8);
                    break;
                case "fala_mrozu":
                    c.Elipsa(new Barwa(150, 210, 255), cx - 11, cy - 11, 22, 22, 2);
                    c.Odcinek(new Barwa(150, 210, 255), cx - 9, cy, cx + 9, cy);
                    c.Odcinek(new Barwa(150, 210, 255), cx, cy - 9, cx, cy + 9);
                    break;
                case "mignienie":
                    c.Elipsa(new Barwa(190, 150, 255), cx - 10, cy - 4, 6, 8);
                    c.Elipsa(new Barwa(190, 150, 255), cx + 4, cy - 4, 6, 8, 1);
                    c.Odcinek(Materialy.Kosc[7], cx - 3, cy, cx + 3, cy);
                    break;
                case "cios_w_plecy":
                    c.Odcinek(Materialy.Kosc[7], cx - 8, cy + 8, cx + 8, cy - 8);
                    c.Wypelnij(Materialy.SukmanaCzerwona[5], cx - 9, cy + 6, 4, 4);
                    break;
                case "zaslona_dymna":
                    c.Elipsa(Materialy.Kamien[4], cx - 10, cy - 2, 12, 12);
                    c.Elipsa(Materialy.Kamien[2], cx - 3, cy - 9, 14, 14);
                    c.Elipsa(Materialy.Kamien[4], cx + 2, cy + 1, 9, 9);
                    break;
                case "grad_nozy":
                    foreach (int ox in new[] { -8, 0, 8 })
                    {
                        c.Odcinek(Materialy.Kosc[7], cx + ox / 2, cy + 8, cx + ox, cy - 8);
                    }
                    break;
                case "pnacza":
                    c.Odcinek(Materialy.Listowie[3], cx - 8, cy + 9, cx - 3, cy - 9);
                    c.Odcinek(Materialy.Listowie[3], cx, cy + 9, cx + 3, cy - 9);
                    c.Odcinek(Materialy.Listowie[3], cx + 8, cy + 9, cx + 6, cy - 9);
                    c.Odcinek(Materialy.Listowie[6], cx - 8, cy, cx + 8, cy - 2);
                    break;
                case "leczenie":
                    c.Wypelnij(Materialy.Listowie[4], cx - 2, cy - 9, 4, 18);
                    c.Wypelnij(Materialy.Listowie[4], cx - 9, cy - 2, 18, 4);
                    break;
                case "wilcza_szarza":
                    foreach (int ox in new[] { -10, -3, 4 })
                    {
                        c.Odcinek(Materialy.Listowie[6], cx + ox, cy - 7, cx + ox + 6, cy);
                        c.Odcinek(Materialy.Listowie[6], cx + ox + 6, cy, cx + ox, cy + 7);
                    }
                    break;
                case "wyssanie":
                    c.Elipsa(Materialy.SukmanaCzerwona[5], cx - 6, cy - 6, 12, 12);
                    c.Odcinek(Materialy.Kosc[7], cx - 11, cy - 11, cx - 4, cy - 4);
                    c.Odcinek(Materialy.Kosc[7], cx + 11, cy - 11, cx + 4, cy - 4);
                    break;
                case "klatwa":
                    c.Elipsa(new Barwa(150, 60, 190), cx - 10, cy - 10, 20, 20, 2);
                    c.Elipsa(new Barwa(150, 60, 190), cx - 3, cy - 3, 6, 6);
                    break;
                case "koscany_pancerz":
                    c.Wypelnij(Materialy.Kosc[7], cx - 8, cy - 8, 16, 14);
                    c.Wypelnij(Materialy.Kamien[4], cx - 6, cy - 5, 12, 2);
                    c.Wypelnij(Materialy.Kamien[4], cx - 6, cy - 1, 12, 2);
                    break;
                case "spiwor":
                    c.Wypelnij(Materialy.SukmanaCzerwona[3], cx - 11, cy - 4, 22, 9);
                    c.Wypelnij(Materialy.SukmanaCzerwona[5], cx - 10, cy - 4, 20, 3);
                    c.Wypelnij(Materialy.Kosc[6], cx - 11, cy - 4, 6, 8);
                    break;
                case "ognisko":
                    c.Wypelnij(Materialy.Kora[1], cx - 9, cy + 5, 18, 4);
                    c.Wypelnij(Materialy.Kamien[4], cx - 11, cy + 7, 4, 3);
                    c.Wypelnij(Materialy.Kamien[4], cx + 7, cy + 7, 4, 3);
                    c.Elipsa(Materialy.SukmanaCzerwona[6], cx - 6, cy - 7, 12, 13);
                    c.Elipsa(Materialy.Kosc[7], cx - 3, cy - 1, 6, 6);
                    break;
                case "chata":
                    c.Wypelnij(Materialy.Deski[3], cx - 9, cy - 1, 18, 11);
                    c.Wypelnij(Materialy.Pyl[0], cx - 2, cy + 3, 5, 7);
                    for (int r = 0; r < 9; r++)
                    {
                        c.Wypelnij(Materialy.Strzecha[5], cx - 12 + r, cy - 1 - r, 24 - 2 * r, 1);
                    }
                    break;
                case "drwal":
                    c.Wypelnij(Materialy.Kora[1], cx - 2, cy + 3, 4, 7);
                    c.Elipsa(Materialy.Listowie[3], cx - 8, cy - 10, 16, 14);
                    c.Elipsa(Materialy.Listowie[6], cx - 5, cy - 8, 8, 6);
                    break;
                case "kamieniarz":
                    c.Elipsa(Materialy.Kamien[2], cx - 10, cy - 5, 20, 14);
                    c.Elipsa(Materialy.Kamien[4], cx - 6, cy - 4, 10, 7);
                    break;
                case "zielarz":
                    c.Wypelnij(Materialy.Listowie[3], cx - 1, cy - 3, 2, 12);
                    c.Elipsa(Materialy.Listowie[6], cx - 8, cy - 6, 8, 6);
                    c.Elipsa(Materialy.Listowie[6], cx, cy - 9, 8, 6);
                    break;
            }
        }

        private static void Namiot(Plotno c, int cx, int cy)
        {
            for (int r = 0; r < 18; r++)
            {
                int pol = 12 - (int)(r * 0.64);
                c.Wypelnij(Materialy.Strzecha[5], cx - pol, cy + 9 - r, pol, 1);
                c.Wypelnij(Materialy.Strzecha[3], cx, cy + 9 - r, pol, 1);
            }
            c.Wypelnij(Materialy.Pyl[0], cx - 2, cy + 1, 5, 9);
        }
    }
}
