# Etap 1: postać — plan wdrożenia

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Bohater Przetrwania rośnie w trakcie gry: doświadczenie i poziomy, atrybuty od używania, klasa wybierana na 3. poziomie z własnymi ciosami specjalnymi, talenty, pochodzenie we wspomnieniu przy pierwszym ognisku i cechy z wydarzeń.

**Architecture:** Stan postaci żyje w ukrytym `Gracz` (`SwiatWolny.Obozowisko`), który już ma pola `Exp`, `Poziom`, `Atrybuty`, `Talenty`, `PunktyTalentow`, `Cechy`, `Pochodzenie`, `BiegleSkille`; dzięki temu talenty, z których korzysta `Osada.DzienOsady` (`MaTalent`), działają same. Zadanie 1 dodaje fundament i punkty zaczepienia (`SwiatWolnyPostac.cs` plus trzy pliki-zaślepki), zadania 2–4 wypełniają po jednym pliku-zaślepce równolegle, a zadanie 5 dodaje panel postaci i scala całość.

**Tech Stack:** C# (Unity 6000.6.0f1, warstwa `Logika` bez silnika), testy w `unity/Testy` (`dotnet run`, własny `Harness`).

**Spec:** `docs/superpowers/specs/2026-12-14-polaczenie-trybow-design.md` (sekcja „Etap 1: postać”).

## Global Constraints

- Teksty, komentarze i nazwy po polsku, jak w całym `Logika/Wolny`.
- Wzór: kod C# tam, gdzie już jest (`Atrybuty.cs`, `Gracz.cs`, klasy `Wojownik`, `Mag`, `Lotrzyk`, `Druid`, `Nekromanta`); w pozostałych przypadkach Python (`game/talenty.py`, `game/pochodzenie.py`).
- Opis każdego talentu, cechy, klasy i pochodzenia mówi tylko to, co naprawdę działa w tej grze. Co zadziała dopiero w późniejszym etapie, jest zablokowane z dopiskiem, a nie obiecane.
- Wędrowiec (bohater bez klasy) ma własne statystyki: wszystkie atrybuty 10, maks. HP 100, trzy obecne ciosy specjalne (wir, szarża, okrzyk).
- Stary zapis Przetrwania wczytuje się z bohaterem na 1. poziomie, bez klasy, z atrybutami 10. Wersja zapisu rośnie z 5 na 6.
- Na pasku stanu poziom to poziom bohatera, a nie numer dnia.
- Testy: `cd unity/Testy && dotnet run` kończy się „Wszystko zielone” przed każdym commitem.
- Brak nowych zależności i brak zmian w `game/` (Python).

## Review Focus

1. **Stary zapis (wersja 5)** wczytuje się bez wyjątku i daje Wędrowca na 1. poziomie: test w zadaniu 1.
2. **Wypełnianie maks. HP:** wszystkie miejsca, które dziś obcinają HP do 100 (regeneracja, pobudka po śmierci, pasek stanu), używają `MaxHp`; test w zadaniu 1 z premią HP 30 sprawdza leczenie powyżej 100.
3. **Wybór klasy dwa razy albo przed 3. poziomem** jest odrzucany: test w zadaniu 3.
4. **Talent bez punktów, bez poprzedniego węzła albo z gałęzi Umysł** jest odrzucany, a punkt nie znika: test w zadaniu 2.
5. **Wspomnienie przy ognisku** pojawia się raz na grę, także gdy ognisko zostanie zniszczone i postawione ponownie: test w zadaniu 4.

---

### Task 1: Fundament postaci (sekwencyjnie, przed zadaniami 2–4)

**Files:**
- Create: `unity/GraSimply/Assets/Scripts/Logika/Wolny/SwiatWolnyPostac.cs`
- Create (zaślepki z neutralnymi wartościami): `Logika/Wolny/SwiatWolnyTalenty.cs`, `Logika/Wolny/SwiatWolnyKlasy.cs`, `Logika/Wolny/SwiatWolnyPochodzenie.cs`
- Modify: `SwiatWolnyWalka.cs` (zabicie, obrażenia, rany, ratunek, specjalne), `SwiatWolnyAkcje.cs` (zbiór, regeneracja do `MaxHp`), `SwiatWolnyRzemioslo.cs` (ukończony etap i budowla), `SwiatWolnyMiasto.cs` (awans szczebla), `SwiatWolnyZapis.cs` (wersja 6), `WidokWolny.cs` (pasek stanu)
- Test: `unity/Testy/TestyPostaci.cs` (nowy), rejestracja w `Program.cs`

**Interfaces (Produces, w `SwiatWolnyPostac.cs`):**
- `public string KlasaBohatera;` (null = Wędrowiec) i `public int PoziomBohatera => Obozowisko.Poziom;`
- `public void DodajDoswiadczenie(int ile, string zaCo)`: dodaje do `Obozowisko.Exp`, awansuje według `Gracz.ExpProgi` (maks. 11), przy każdym awansie `Obozowisko.PunktyTalentow += 1` i wpis w dzienniku. Nie woła `Gracz.Awansuj` (ta zmienia statystyki gry fabularnej).
- `public void UzyjAtrybutu(string atrybut)`: licznik użyć; co `ProgUzyc[atrybut]` użyć +1 do `Obozowisko.Atrybuty[atrybut]`, maks. `Atrybuty.MaxAtrybut` (20). Progi: `sila` 40 trafień, `zrecznosc` 25 uników lub parowań, `kondycja` 120 s pracy przy budowie, `madrosc` 60 zbiorów, `inteligencja` 5 ukończonych zleceń, `charyzma` 3 przyjęcia przybysza lub wysłania karawany.
- `public double MaxHp => 100 + 5 * (PoziomBohatera - 1) + 3 * (Atr("kondycja") - 10) + PremiaHpKlasy() + PremiaHpPochodzeniaICech();`
- `public double MnoznikObrazen(Wrog cel) => (1 + 0.04 * (Atr("sila") - 10)) * MnoznikObrazenTalentow(cel) * MnoznikObrazenKlasy(cel) * MnoznikObrazenCech();`
- `public double MnoznikRan() => MnoznikRanTalentow() * MnoznikRanKlasy() * MnoznikRanCech();`
- `public bool UratujPrzedSmiercia()` → `RatunekTalentow()`; woła go `SprawdzSmierc` przed `Smierc()` (zwraca true = zostaje 1 HP).
- `public int Atr(string klucz)`.
- Zaślepki zwracają 1.0, 0 albo false, a `SwiatWolnyKlasy.cs` zwraca obecne trzy ciosy z `SpecjalneTeraz`.
- Doświadczenie: zabicie `Slugus` 5, `Lotr` 10, `Mag` 12, `Wojownik` 25; zbiór 1; ukończony etap budowy 10; ukończona budowla 20; awans szczebla 100.
- Zapis: linia `postac` (KlasaBohatera albo `-`, Exp, Poziom, PunktyTalentow, Pochodzenie albo `-`), linie `atrybut klucz wartość licznik`, `talent klucz`, `cecha klucz`.

- [ ] **Step 1: Write the failing tests** w `TestyPostaci.cs`: `Doswiadczenie` (5 zabitych sługusów daje 25 XP; 250 XP daje poziom 3 i 2 punkty talentu; poziom nie przekracza 11), `Atrybuty` (40 wywołań `UzyjAtrybutu("sila")` daje siłę 11; licznik nie przekracza 20), `MaxHp` (Wędrowiec 1. poziomu ma 100; po 2 awansach 110; leczenie po śmierci i regeneracja dochodzą do `MaxHp`, a nie do 100), `Obrazenia` (siła 15 daje `MnoznikObrazen` 1.2 przy zaślepkach), `PasekStanu` (`WidokWolny.Hud(s).Poziom == s.PoziomBohatera`, `Klasa == "Wędrowiec"`), `Zapis` (pełny zapis i wczytanie zachowuje XP, poziom, atrybuty z licznikami, talenty, cechy, pochodzenie; tekst zapisu w wersji 5 bez linii `postac` daje poziom 1 i atrybuty 10).
- [ ] **Step 2: Run** `cd unity/Testy && dotnet run`: nowe testy padają (brak typów i metod).
- [ ] **Step 3: Implement** fundament według Interfaces, z punktami zaczepienia w miejscach: zabicie wroga (`ZadajWrogowi` przy `Zabici++`), trafienie (`Trafienie` → `UzyjAtrybutu("sila")` i `MnoznikObrazen`), unik i parowanie (`zrecznosc`), rana (`ZadajBohaterowi` mnoży przez `MnoznikRan`), zbiór (`Zbierz` → XP 1 i `madrosc`), praca przy placu (`PracujNaPlacu` → `kondycja` za czas bohatera), ukończone zlecenie (`inteligencja`), przyjęcie przybysza i wysłanie karawany (`charyzma`), wszystkie `Math.Min(100.0, Hp …)` oraz `Hp = 70.0` przy pobudce liczone od `MaxHp`.
- [ ] **Step 4: Run** testy: wszystko zielone.
- [ ] **Step 5: Commit** `feat(unity): fundament postaci, doswiadczenie i atrybuty od uzywania`.

### Task 2: Talenty (agent 1, równolegle z 3 i 4)

**Files:**
- Modify (właściciel): `Logika/Wolny/SwiatWolnyTalenty.cs`; Create: `Logika/Talenty.cs` (dane gałęzi i węzłów); dopuszczalne punktowe zmiany w miejscach efektów wymienionych w tabeli niżej
- Test: `unity/Testy/TestyTalentow.cs` (nowy), rejestracja w `Program.cs`

**Interfaces:**
- Consumes: `Obozowisko.Talenty`, `Obozowisko.PunktyTalentow`, `PoziomBohatera`.
- Produces: `public static class Talenty { public static readonly (string Id, string Nazwa, (string Klucz, string Nazwa, string Opis)[] Wezly)[] Galezie; public static readonly Dictionary<int,int> ProgPoziomu = {1:1,2:1,3:4,4:7,5:10}; }`, `public string PowodTalentu(string klucz)` (null = można), `public bool WykupTalent(string klucz)`, implementacje `MnoznikObrazenTalentow`, `MnoznikRanTalentow`, `RatunekTalentow`.
- Węzły i kolejność jak w `game/talenty.py`. Gałąź Umysł jest zablokowana z powodem „działa od etapu rozmów” (etap 3).

| Talent | Efekt w tej grze |
|---|---|
| twarda_skora | rany −10% |
| kontra | riposta ×3,2 zamiast ×2,6 |
| zabojca_potworow | +20% obrażeń przeciw `Wojownik` i `Mag` |
| zahartowany_w_boju | zachwianie po ciosie o połowę krótsze |
| nieustepliwy | raz na dobę zamiast paść zostajesz z 1 HP |
| oszczedny | głód spada o 25% wolniej |
| tropiciel | co drugi zbiór daje +1 sztukę |
| hartowany | utrata HP z głodu i zmęczenia o połowę mniejsza |
| polowy_medyk | regeneracja HP dwa razy szybsza |
| szosty_zmysl | stojący wróg rusza z 6 kafli zamiast 9 |
| gospodarz, charyzmatyczny_wodz, lichwiarz | działają już przez `Osada` (sprawdzić testem) |
| strateg | strzały wież i ciosy strażników +25% |
| architekt | materiały etapów budowy −20% (zaokrąglenie w górę) |
| legenda_osady | szansa na przybysza +15 punktów procentowych |
| zielarz | jedzenie przywraca 30% więcej |
| eksperymentator | zlecenia w zakładach o 30% szybciej |
| mistrz_kuzni | miecz +50% zamiast +35%, zbroja −35% zamiast −25% |
| alchemik | 30% szans na dodatkową sztukę wyrobu |
| kamien_filozoficzny | ciosy specjalne odnawiają się o 30% szybciej |
| targowanie | ceny handlu o 10% korzystniejsze |
| konwoj | ryzyko napadu −40% |
| siec_kupcow | karawany +25% złota |
| ksiaze_kupiecki | ładowność karawan ×2 |

- [ ] **Step 1: Write the failing tests**: wykup bez punktu odrzucony; wykup 2. węzła bez 1. odrzucony; węzeł 3 przed 4. poziomem odrzucony z powodem „od poziomu 4”; gałąź Umysł odrzucona z powodem zawierającym „rozmów”, a punkt zostaje; po jednym teście efektu dla `twarda_skora`, `nieustepliwy`, `oszczedny`, `architekt`, `targowanie`, `ksiaze_kupiecki`; `gospodarz` zmienia produkcję w `DzienOsady`.
- [ ] **Step 2: Run** testy: padają.
- [ ] **Step 3: Implement** dane i efekty według tabeli; opisy węzłów w `Talenty.cs` to dokładnie teksty z kolumny „Efekt w tej grze”.
- [ ] **Step 4: Run** testy: wszystko zielone.
- [ ] **Step 5: Commit** `feat(unity): talenty w czasie rzeczywistym`.

### Task 3: Klasy i ciosy specjalne (agent 2, równolegle z 2 i 4)

**Files:**
- Modify (właściciel): `Logika/Wolny/SwiatWolnyKlasy.cs`; punktowo `SwiatWolnyWalka.cs` (`UzyjSpecjala`, `TrwaAkcja` dla nowych akcji, `AkcjaBohatera`), `Grafika/Wolny/IkonyWolne.cs` (ikony ciosów)
- Test: `unity/Testy/TestyKlas.cs` (nowy), rejestracja w `Program.cs`

**Interfaces:**
- Consumes: `PoziomBohatera`, `Atr`, `KlasaBohatera`.
- Produces: `public IReadOnlyList<(string Id, string Nazwa, string Klawisz, double Czas)> SpecjalneTeraz`, `public string PolecanaKlasa()`, `public string PowodKlasy(string klasa)` (null = można), `public bool WybierzKlase(string klasa)`, `PremiaHpKlasy()`, `MnoznikObrazenKlasy(Wrog)`, `MnoznikRanKlasy()`.
- Wybór od 3. poziomu, raz na grę. Polecana klasa według najwyższego atrybutu: `sila` albo `kondycja` → Wojownik, `zrecznosc` → Lotrzyk, `madrosc` → Druid, `inteligencja` → Mag, `charyzma` → Nekromanta; remis wygrywa wcześniejszy w `Atrybuty.Kolejnosc`.
- Ciosy specjalne zostają nocne (jak dziś) i używają klawiszy Q, C, V.

| Klasa | Premia HP | Q | C | V |
|---|---|---|---|---|
| Wędrowiec | 0 | wir | szarża | okrzyk |
| Wojownik | +20 | wir | szarża | furia: 10 s obrażenia +50%, wytrzymałość wraca 2× szybciej (16 s) |
| Mag | −15 | kula ognia: pocisk 40, zasięg 8 (8 s) | fala mrozu: ogłusza na 2,5 s w promieniu 4, 10 obrażeń (12 s) | mignięcie: 5 kafli w stronę kursora, 0,3 s nietykalności (10 s) |
| Lotrzyk | 0 | cios w plecy: ciężki ×2,5 przeciw ogłuszonemu albo odwróconemu (8 s) | zasłona dymna: wrogowie w promieniu 5 tracą cel na 3 s, 0,5 s nietykalności (14 s) | grad noży: 3 pociski w wachlarzu po 18 (10 s) |
| Druid | 0 | pnącza: unieruchamia wrogów w promieniu 4 na 3 s (12 s) | leczenie: +30 HP (16 s) | wilcza szarża: szarża o połowę dłuższa (10 s) |
| Nekromanta | −10 | wyssanie: cios 30, leczy połowę zadanych (8 s) | klątwa: wrogowie w promieniu 5 dostają +50% obrażeń przez 6 s (14 s) | kościany pancerz: rany −50% przez 8 s (16 s) |

- [ ] **Step 1: Write the failing tests**: wybór przed 3. poziomem odrzucony; drugi wybór odrzucony; nieznana klasa odrzucona; polecana klasa przy najwyższej zręczności to `Lotrzyk`; po wyborze `SpecjalneTeraz` to ciosy klasy; po jednym teście efektu na klasę (np. kula ognia tworzy pocisk, leczenie dodaje 30 HP nie ponad `MaxHp`, kościany pancerz połowi ranę, klątwa podnosi obrażenia, furia podnosi obrażenia o 50%, mignięcie przenosi o 5 kafli).
- [ ] **Step 2: Run** testy: padają.
- [ ] **Step 3: Implement** według tabeli.
- [ ] **Step 4: Run** testy: wszystko zielone.
- [ ] **Step 5: Commit** `feat(unity): klasy bohatera z wlasnymi ciosami specjalnymi`.

### Task 4: Pochodzenie i cechy (agent 3, równolegle z 2 i 3)

**Files:**
- Modify (właściciel): `Logika/Wolny/SwiatWolnyPochodzenie.cs`; punktowo miejsca, w których rodzą się zdarzenia z tabeli cech
- Test: `unity/Testy/TestyPochodzenia.cs` (nowy), rejestracja w `Program.cs`

**Interfaces:**
- Consumes: `Obozowisko.Pochodzenie`, `Obozowisko.Cechy`, `Obozowisko.Atrybuty`, `Obozowisko.BiegleSkille`, `Obozowisko.Zloto`, `Obozowisko.Surowce`.
- Produces: `public List<string> WspomnieniaDoWyboru` (3 klucze albo pusta), `public bool WybierzPochodzenie(string klucz)`, `PremiaHpPochodzeniaICech()`, `MnoznikObrazenCech()`, `MnoznikRanCech()`, `public static string OpisPochodzenia(string klucz)`.
- Pochodzenia: 12 z `game/pochodzenie.py` (`KOLEJNOSC_POCHODZEN`), nazwy i opisy z Pythona. Ze skutków przenosimy tylko `atrybut`, `biegosc`, `hp`, `zloto`, `surowiec`, `karma`; pozostałe pomijamy i nie pokazujemy w opisie.
- Wspomnienie: gdy pierwszy raz stanie ognisko, gra losuje 3 różne pochodzenia (z `_rng`) i wpisuje je do `WspomnieniaDoWyboru`; wybór ustawia `Obozowisko.Pochodzenie` i czyści listę. Drugi raz nie pojawia się nigdy, także po ponownym postawieniu ogniska (flaga w zapisie).

| Cecha | Kiedy przychodzi | Efekt |
|---|---|---|
| zabojca | 50 zabitych | obrażenia +10% |
| twardziel | 5 przeżytych nocy bez śmierci | maks. HP +18 |
| niezlomny | 10 śmierci | rany −10% |
| zbieracz | 200 zbiorów | co piąty zbiór daje +1 sztukę |
| budowniczy | 10 ukończonych budowli | praca bohatera przy budowie +15% |
| kupiec | 5 karawan, które wróciły | ceny handlu o 5% korzystniejsze |
| opiekun | 8 osadników naraz | morale osadników +5 docelowo |
| nocny_marek | 10 przeżytych nocy | wytrzymałość nocą wraca o 25% szybciej |

- [ ] **Step 1: Write the failing tests**: pierwsze ognisko daje 3 różne pochodzenia; wybór spoza listy odrzucony; wybór `zolnierz` daje siłę i kondycję +1 i maks. HP +12; drugie ognisko po zniszczeniu pierwszego nie daje wspomnienia; zapis pamięta pochodzenie i flagę; po teście na każdą cechę (osiągnięcie progu dodaje ją raz, z wpisem w dzienniku, efekt działa).
- [ ] **Step 2: Run** testy: padają.
- [ ] **Step 3: Implement** według tabel; liczniki zdarzeń trzyma `SwiatWolnyPochodzenie.cs` i zapisuje je w linii `licznik klucz wartość`.
- [ ] **Step 4: Run** testy: wszystko zielone.
- [ ] **Step 5: Commit** `feat(unity): pochodzenie we wspomnieniu i cechy z wydarzen`.

### Task 5: Panel postaci i scalenie (sekwencyjnie, po zadaniach 2–4)

**Files:**
- Modify: `KafelkiWolne.cs`, `WidokWolny.cs`, `SwiatWolnyBudowanie.cs` (identyfikatory `p:`), `Gra/SilnikGry.cs` (klawisz P), `ZOMBOID-FANTASY.md`
- Test: `unity/Testy/TestyPostaci.cs` (rozszerzenie), układ panelu w `TestyKafelkowWolnych.cs`

**Interfaces:**
- Consumes: wszystkie metody z zadań 1–4.
- Produces: identyfikatory `p:otworz`, `p:galaz:<id>`, `p:t:<talent>`, `p:k:<klasa>`, `p:poch:<klucz>`; `public bool PostacOtwarta`.
- Panel (klawisz P, kafelek „Postać” na pasku): poziom i XP, klasa, pochodzenie, cechy, atrybuty; zakładki gałęzi talentów (po 5 węzłów); od 3. poziomu bez klasy wiersze 5 klas z polecaną zaznaczoną; przy czekającym wspomnieniu 3 wiersze pochodzeń. Panel zamyka P, Esc i prawy klik, jak inne panele.
- Cele: gdy czeka wspomnienie albo wybór klasy, plakietka celu mówi o tym jako sprawie pilnej (numer 0).

- [ ] **Step 1:** Scal gałęzie agentów do `main`, rozwiąż konflikty, uruchom testy: wszystko zielone.
- [ ] **Step 2:** Testy panelu: przyciski mieszczą się w 1280×720, nie nachodzą na siebie, tekst nie wychodzi poza panel; klik `p:t:`, `p:k:`, `p:poch:` wywołuje odpowiednie metody.
- [ ] **Step 3:** Implementacja panelu i celów; testy zielone.
- [ ] **Step 4:** Symulacja `dotnet run -- --symulacja 10 12` działa bez wyjątku.
- [ ] **Step 5:** Budowa exe, zrzuty panelu postaci i wspomnienia w grze, dopisanie fazy do `ZOMBOID-FANTASY.md`, commit `feat(unity): panel postaci`.
