# Przetaina

**Jednoosobowa przygoda 3D na komputer.** W Przetainie pielgrzymi przechodzą przez las po zmroku, idąc za głosem dzwonu zawieszonego na starym dębie. Dziś na gałęzi kołysze się pusty hak. Gracz wciela się w osobę doglądającą traktu. Ma odnaleźć dzwon i sprowadzić ostatnią grupę do wsi.

![Dąb z pustym hakiem przy leśnym trakcie. Między świerkami majaczą światła pielgrzymów.](Assets/Art/Concepts/DabDrogowy.png)

## Doświadczenie gracza

Gra jest przeznaczona dla osób, które lubią krótkie opowieści środowiskowe, obserwowanie szczegółów i własne tempo spaceru. Jedno przejście obejmuje wyprawę w głąb lasu i powrót tym samym traktem. Na początku światła za drzewami budzą niepokój. W finale gracz rozpoznaje w nich świece ludzi czekających na jego sygnał.

| Decyzja produktowa | Zakres pierwszej wersji |
| --- | --- |
| Forma | Lokalna gra single player na komputer, po polsku. Jedna scena leśna, perspektywa pierwszoosobowa, jedna zamknięta historia. |
| Skala | Sesja na kilka minut. Trzy miejsca do zapamiętania w kolejności od wsi w głąb lasu — dąb drogowy, szałas węglarza i bród. Dąb pełni także rolę miejsca finału. |
| Wyzwanie | Odczytać ślad, odnaleźć jego źródło i zdecydować, kiedy zawrócić. Gracz może minąć wskazówkę i do niej wrócić. Mgła buduje napięcie, a pielgrzymi czekają tak długo, jak potrzeba. |
| Stan projektu | Prototyp w Unity/C# ma leśną ścieżkę, ruch kamery, menu i lokalny zapis pozycji. Cztery akty, interakcje i zapis postępu fabularnego poniżej stanowią zakres do wdrożenia. Podstawą jest [README](README.md). |

## Przebieg rozgrywki

Gracz porusza się wzdłuż ścieżki za pomocą **W/S** lub **↑/↓**. Sylwetka obiektu prowadzi do miejsca zdarzenia. W jego pobliżu pojawia się podpis czynności, np. **E — Podnieś dzwon**. Jedno naciśnięcie wywołuje widoczną zmianę w świecie i aktualizuje jednozdaniowy cel. Odległość od obiektu pozwala wykonać czynność także podczas powrotu. Wtedy podpowiedź wskazuje kierunek ruchu ku wsi.

Przedmioty fabularne przechodzą między aktami automatycznie. Po zabraniu dzwonu gracz widzi go na skraju kadru. Gdy zawiesi go na haku za ocalałą metalową obręcz, zobaczy go na gałęzi. Każdy istotny sygnał dźwiękowy ma odpowiednik wizualny lub krótki polski napis.

## Scenariusz

### Akt I — Pusty hak

Gracz rusza od strony wsi. Przy pierwszym dębie widzi kuty hak, a w oddali trzy światła, które wciąż mijają tę samą przerwę między drzewami. **Obejrzyj hak.** Na żelazie został strzęp sznura ubrudzony węglem. Bohater rozciera sadzę w palcach i mówi „Węglarz był tu po burzy. Jego szałas stoi dalej przy trakcie”. Oględziny otwierają cel **Dotrzyj do szałasu**.

### Akt II — Wiadomość pod okapem

Przy wygaszonym mielerzu wisi gliniana tabliczka. Węglarz, który używa znaków zamiast liter, wyrył na niej pękniętą gałąź, dzwon i trzy płaskie kamienie. **Odczytaj znaki.** Na odwrocie tabliczki gracz dostrzega odcisk dzwonu między kamieniami. Z oddali widać taki sam układ głazów w poprzek strumienia. Gracz rozumie, gdzie węglarz schował dzwon po zerwaniu sznura. Cel zmienia się na **Odszukaj dzwon przy brodzie**.

### Akt III — Głos spod kamienia

Na końcu traktu woda porusza sercem dzwonu uwięzionego między głazami. Przy każdym cichym uderzeniu trzy światła zbliżają się do zdradliwego brzegu. **Podnieś dzwon.** Metal milknie, a światła stają. Teraz gracz musi sam wskazać pielgrzymom drogę. Po podniesieniu dzwonu kamera obraca się ku wsi, odsłaniając drogę powrotną. Napis **Wróć do dębu z dzwonem · S / ↓** wskazuje klawisz ruchu w tę stronę. Gracz mija znajomy szałas w drodze do wsi.

### Akt IV — Trzy świece

Przy dębie pojawia się czynność **Zawieś dzwon i zadzwoń**. Dzwon trafia na hak. Po pierwszym uderzeniu mgła się rozstępuje, po drugim widać płaszcze wędrowców, po trzecim ostatni pielgrzym osłania świecę dłonią i mija dąb po stronie wsi. Dopiero przejście trzeciej osoby kończy opowieść. Gracz widzi napis **Wszyscy wrócili** i przycisk **Wróć do menu**.

## Menu i ciągłość wyprawy

| Działanie | Wynik widoczny dla gracza |
| --- | --- |
| **Start gry** | Gracz rozpoczyna akt I u wejścia na trakt. Dotychczasowy zapis można jeszcze wczytać do czasu zapisania nowej wyprawy. |
| **Zapisz i wróć** lub **Esc** podczas spaceru | Gra zapisuje w jednym lokalnym slocie pozycję i postęp ostatniej zakończonej czynności, po czym otwiera menu. Zamknięcie aplikacji podczas spaceru również utrwala bieżący stan. |
| **Wczytaj** | Opcja staje się aktywna po utworzeniu zapisu. Wracają pozycja, bieżący cel, kierunek kamery właściwy dla danego etapu i stan dzwonu. Zapis ze starszego prototypu zachowuje pozycję i rozpoczyna fabułę od celu przy dębie. |
| **Wróć do menu** po finale | Ukończenie zapisuje się po przejściu trzeciego pielgrzyma. Wczytanie ukończonej wyprawy pokazuje dzwon na dębie i ekran końcowy. Przerwanie finału przed ukończeniem pozwala wznowić akt IV przy dębie i ponowić sygnał. |
| **Zakończ** | Gra zamyka lokalną aplikację. W edytorze Unity kończy tryb Play. |

## Oprawa

Średniowiecze widać w przedmiotach codziennego użytku — kutym haku, konopnym sznurze i kopcu do wypalania węgla. Magia ma jedną czytelną regułę. We mgle pielgrzymi krążą, dopóki dźwięk nie nada im kierunku. W środkowych aktach szum lasu ustępuje stukowi metalu o kamień. W finale dzwon wybrzmiewa nad odgłosem kroków na ubitej ziemi.

| Zasób w projekcie Unity | Zastosowanie |
| --- | --- |
| [Dąb drogowy](Assets/Art/Concepts/DabDrogowy.png) | Ilustracja koncepcyjna dla aktów I i IV. Wygięta gałąź i hak mają wyróżniać dąb z obu kierunków. Ciepłe punkty świec wyznaczają położenie pielgrzymów na tle chłodnego lasu. |
| [Kora dębu](Assets/Art/Textures/KoraDebu.png) | Tekstura koloru do materiału pnia dębu drogowego. Bruzdy biegną wzdłuż pnia. Chropowata kora i gładki hak powinny dać się rozróżnić w półmroku. |

## Kryteria odbioru wersji fabularnej

| Próba | Oczekiwany wynik |
| --- | --- |
| Rozpocznij grę przy pustym slocie. Przejdź do brodu, omijając oba wcześniejsze miejsca, i wróć. | **Wczytaj** jest początkowo nieaktywne. Dzwon można zabrać dopiero po odczytaniu tabliczki. Po powrocie do dębu da się rozpocząć właściwą sekwencję. |
| Obejrzyj hak, odczytaj tabliczkę, podnieś dzwon i zanieś go do dębu. Przytrzymaj lub ponów klawisz interakcji. | Każdy krok aktualizuje cel jeden raz. Dzwon znika z brodu i pojawia się na haku. Trzech pielgrzymów dociera do wsi, a ekran końcowy pojawia się raz. |
| W drodze powrotnej wybierz **Zapisz i wróć**, przeładuj scenę i wybierz **Wczytaj**. Powtórz z klawiszem **Esc**. | Gracz wraca w zapisane miejsce z dzwonem i celem powrotu. Może od razu zakończyć wyprawę. |
| Ukończ grę przy wyciszonym dźwięku, wczytaj ukończony zapis, a następnie wybierz **Start gry** z menu. | Podpisy czynności, sygnały wizualne i cele prowadzą przez wszystkie akty. Wczytanie przywraca finał, a nowa wyprawa zaczyna się przy pustym haku. |

Testy EditMode wersji fabularnej powinny objąć kolejność aktów i granice ruchu. Przejście od menu przez cztery akty, zapis i ponowne wczytanie sceny należą do testów PlayMode. Próg odbioru w CI wynosi **80% pokrycia linii `Przetaina.Runtime` w PlayMode**. Czytelność znaków przy wyciszonym dźwięku należy ocenić w lokalnym buildzie desktopowym.

<details>
<summary>Prompty źródłowe ilustracji i tekstury (wbudowany ImageGen)</summary>

**Dąb drogowy**

> stylized-concept. A wide hand-painted environment concept for Przetaina, a medieval woodland folktale game. From a muddy footpath at dusk, an old oak bears an empty forged iron hook for a small bronze wayside bell. Far behind it, pilgrims' candle lights emerge between misty spruce trunks. Painterly gouache, pine green and amber, clear silhouettes, tactile wood grain. No text or border.

**Kora dębu**

> stylized-concept. A square seamless tileable albedo texture of old oak bark for a medieval woodland game. Up close, broad vertical ridges, small grey-green lichen patches, restrained umber and moss tones, painterly gouache matching a woodland folktale. Flat even illumination, edge to edge bark surface, orthographic, no border, no scene, no lettering.

</details>
