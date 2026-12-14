# Połączenie trybów: jedna gra zamiast Nowej gry i Przetrwania

Projekt z 14.12.2026. Decyzje użytkownika z rozmowy: kierunek A (wszystko w czasie rzeczywistym), postać 2 (szybki start, postać buduje się w trakcie), kolejność A (warstwami). Wersja w Pythonie (`game/`) zostaje bez zmian jako wzór.

## Po co

Dziś gra w Unity ma dwa tryby w menu: **Nowa gra** (fabuła, obóz w menu tekstowym, mapa regionów, walka turowa, rozmowy) i **Przetrwanie** (świat 3D w czasie rzeczywistym, osada, tryb miasta). Część systemów jest tylko w jednym trybie, część w drugim. Użytkownik chce jednej gry, w której jest wszystko, żeby nie było „część tu, część tam”. Gra powstaje dla przyjemności autora (luźny projekt tworzony z AI), więc liczy się, żeby była spójna i dawała się grać, a nie termin czy rynek.

## Cel

Jedno wejście „Nowa gra” w menu (plus „Kontynuuj”). Gra zaczyna się jak dzisiejsze Przetrwanie i w jednym świecie, w jednym zapisie, daje wszystkie systemy obu trybów.

## Cele szczegółowe

- Postać rośnie w trakcie gry: doświadczenie, poziomy, atrybuty od używania, klasa wybierana na 3. poziomie, talenty.
- Miejsca z mapy regionów (karczmy, jaskinie, ruiny, bossowie, miasta, miejsca mityczne) stoją w otwartym świecie.
- Rozmowy z głosami umiejętności, zadania, sprawy osady i rozmowa z hersztem przed najazdem działają jako panele na pauzie.
- Wracają: drużyna chodząca z bohaterem, rany, przedmioty bojowe, karma, gabinet myśli, dziedzic w trybie hardcore, doradca.
- Każdy etap da się zagrać, ma testy w `unity/Testy` i jest sprawdzony w zbudowanym exe.

## Poza zakresem

- Zmiany w wersji Pythonowej.
- Przenoszenie zapisów Nowej gry. Zapisy Przetrwania (format `SimplyPrzetrwanie`) mają nadal się wczytywać.
- Nowe modele 3D kupowane albo robione od zera. Korzystamy z darmowych paczek, które już są (KayKit, Kenney, Quaternius), a brakujące miejsca dzielą na razie wygląd.
- Etapy trybu miasta M2–M6 z `KONCEPT-TRYB-MIASTA.md`. To osobna praca po połączeniu.

## Czego nie chcemy (porażka mimo działania)

- **Dwa systemy walki w jednej grze.** Walka turowa znika całkowicie, a jej pomysły (zapowiedzi ciosów, rany) wchodzą do walki w czasie rzeczywistym.
- **Panele, które zatrzymują grę bez potrzeby.** Pauza tylko na rozmowę, wybór zadania, sprawę osady i herszta.
- **Treść, która znika po drodze.** Nowa gra zostaje w menu do ostatniego etapu, a każda przeniesiona rzecz musi działać, zanim usuniemy oryginał.
- **Obietnice bez pokrycia.** Opisy (talentów, przedmiotów, badań) mówią tylko to, co naprawdę działa w nowej grze, tak jak opisy badań w Przetrwaniu.

## Ograniczenia

- Unity 6000.6.0f1, C#, trzy warstwy: `Logika` (bez silnika, testowalna), `Grafika`, `Gra`. Nowe mechaniki idą do `Logika/Wolny` jako części `SwiatWolny`, a ich wygląd do `PulpitWolny` (interfejs 1280×720 z panelem bocznym) i `Wolny3D`.
- Testy: `cd unity/Testy && dotnet run`, wszystko zielone przed każdym commitem. Bot (`BotWolny`) i symulacja (`--symulacja`) mają działać dalej.
- Laptop użytkownika: mały ekran, duże czytelne kafelki i czcionki, ciemny motyw.
- Część systemów Nowej gry jest już w C#: `Atrybuty.cs`, `Karma.cs`, `Walka.cs` (turowa), `Wrogowie.cs`, `Swiat.cs` (biomy i nazwy miejsc), `Eksploracja.cs` (mapa regionów), `Gracz.cs` (klasy i ich statystyki). Reszta istnieje tylko w Pythonie i trzeba ją przenieść: `talenty.py`, `rozmowy.py` i `dialogues.py`, `mysli.py`, `quests.py`, `rekruci.py`, `wydarzenia.py`, `doradca.py`, `dziedzictwo.py`, `pochodzenie.py`, `items.py`, `mityczne.py`, `shop.py`, `obrona.py` (herszt). Razem około 5000 linii Pythona.
- Poziom budynków w Przetrwaniu to liczba budynków na mapie, a nie poziom z rozbudowy.

## Sposoby, które rozważyliśmy

**Kierunek gry:**
- **A. Wszystko w czasie rzeczywistym, rozmowy na pauzie (wybrane).** Jedna spójna gra, kosztem utraty walki turowej.
- B. Świat w czasie rzeczywistym, bossowie i najazdy w walce turowej. Odrzucone, bo znowu dwa systemy.
- C. Tylko to, co pasuje do Przetrwania. Odrzucone, bo traci się sporo gotowej treści.

**Postać:**
- 1. Pełne tworzenie postaci na starcie. Odrzucone na rzecz szybkiego startu.
- **2. Szybki start, postać buduje się w trakcie (wybrane).**
- 3. Tylko pochodzenie i cechy, bez klas. Odrzucone, bo znikają style gry.

**Kolejność:**
- **A. Warstwami: postać, świat, rozmowy, reszta, usunięcie Nowej gry (wybrane).** Każdy system dotykany raz, nic nie znika po drodze. Rozmowy potrzebują atrybutów, zadania potrzebują miejsc, więc ta kolejność unika przeróbek.
- B. Najpierw jedno menu, potem dobudowywanie. Odrzucone, bo przez kilka etapów z gry znika treść.
- C. Najpierw jeden pełny kawałek (karczma z rozmową i zadaniem). Odrzucone, bo każdy system trzeba by przerabiać kilka razy.

## Ustalone części projektu

### Etap 1: postać
- Start jako Wędrowiec bez klasy, tak jak dziś.
- Doświadczenie za walkę, budowę i odkrywanie miejsc. Poziom przestaje być numerem dnia na pasku stanu.
- Na 3. poziomie gra proponuje klasę z 5 klas Nowej gry i podpowiada tę, która pasuje do dotychczasowego stylu, ale wybór należy do gracza. Każda klasa dostaje własne ciosy specjalne w walce w czasie rzeczywistym (dziś są trzy wspólne: wir, szarża, okrzyk).
- Atrybuty (siła, zręczność, inteligencja i reszta z `Atrybuty.cs`) rosną od używania: walka podnosi siłę, rozmowy inteligencję i tak dalej.
- Cechy przychodzą z wydarzeń. Pochodzenie odkrywa się we wspomnieniach przy pierwszym ognisku.
- Punkt talentu za każdy poziom, 6 gałęzi jak w Nowej grze. Talenty zmieniamy tak, żeby działały w czasie rzeczywistym, a opis mówi to, co naprawdę robią.

### Etap 2: świat
- Miejsca z mapy regionów stają w otwartym świecie. Generator dzieli świat na pola po 8 kafli (`GeneratorSwiata.KafleNaPole`), więc miejsce stoi na konkretnym polu, zależnie od biomu.
- Mapa z mgłą wojny pod klawiszem.
- Wejście do miejsca klawiszem E: łup, walka, kupiec, błogosławieństwo, boss.
- Miasta odkryte na mapie stają się partnerami handlowymi dla karawan.

### Etap 3: panele na pauzie
- Rozmowy z głosami umiejętności (testy oparte na atrybutach, białe i czerwone testy jak w Nowej grze).
- Zadania z karczm, gabinet myśli.
- Sprawy osady (kłótnie, złodzieje, święto plonów) jako decyzje.
- Najazd: zapowiedź, rozmowa z hersztem, potem walka w czasie rzeczywistym.
- Czas gry stoi, dopóki panel jest otwarty.

### Etap 4: reszta
- Drużyna to osadnicy, których bohater zabiera ze sobą (decyzja użytkownika 1A). Idą za nim po świecie i walczą obok, ale przez ten czas nie pracują w osadzie. Nie ma osobnego rodzaju rekrutów.
- Rany po ciężkich ciosach, eliksiry, bandaże i bomby w walce.
- Karma, doradca w osadzie, sklep i stajnie.
- Hardcore (decyzja użytkownika 2A): przy „Nowa gra” jedno pytanie, zwykły czy hardcore. W zwykłym bohater budzi się w obozie jak dziś. W hardcore po śmierci postać przejmuje dziedzic z osady, a osada zostaje.

### Etap 5: jedna gra
- Menu: „Nowa gra” uruchamia połączoną grę, a „Kontynuuj” wczytuje jej zapis.
- Kod używany tylko przez starą Nową grę (menu tekstowe obozu, walka turowa, pętla wyprawy) zostaje usunięty, a jego testy przestają być potrzebne albo przechodzą na nowe zachowanie.

## Decyzje projektanta (do sprawdzenia przez użytkownika)

- **Osada z Nowej gry:** Przetrwanie już używa jej kodu (`Osada.DzienOsady`, `Kompetencje`, `Kalendarz`, `Badania`, `Oboz`), więc te systemy uznajemy za przeniesione. Rozbudowę budynków w dniach (`Budowa.cs`) zastępuje budowa etapami, a poziom budynku to liczba budynków na mapie. Więzi osadników sprawdzić w etapie 4 i przenieść, jeśli dziś nie działają.
- **Gdzie widać postęp:** wejście „Przetrwanie” w menu jest połączoną grą od etapu 1 i dostaje każdy etap, gdy jest gotowy. W etapie 5 zmienia nazwę na „Nowa gra”. Stary zapis Przetrwania wczytuje się z bohaterem na 1. poziomie, bez klasy i z wyjściowymi atrybutami. Format zapisu dostaje kolejne wersje, a starsze zapisy wczytują się dalej.
- **Wrogowie:** przenosimy tylko tych wrogów i bossów z `Wrogowie.cs`, którzy mają swoje miejsce w świecie. Zapowiedzi ciężkich ciosów bossów stają się widocznymi znakami na ziemi, tak jak dziś plama pod szkieletem przed ciosem.
- **Wzór:** dla systemów, które są już w C# (`Atrybuty.cs`, `Karma.cs`, klasy w `Gracz.cs`), wzorem jest wersja C#. Dla pozostałych wersja w Pythonie. Wędrowiec bez klasy dostaje własne statystyki zamiast ukrytego „Wojownika”.

## Co zostaje dla budującego

- Dokładne liczby: krzywa doświadczenia, ile doświadczenia za co, tempo wzrostu atrybutów, gęstość miejsc w świecie. Do strojenia botem i symulacją.
- Ciosy specjalne każdej klasy i ich efekty.
- Jak każdy talent zmienić, żeby działał w czasie rzeczywistym.
- Wygląd paneli rozmów i zadań w granicach obecnego interfejsu.
- Które modele z istniejących paczek reprezentują które miejsca.
- Podział etapów na commity.
