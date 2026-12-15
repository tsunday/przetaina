# Przetaina

## Specification

Projekt gry w 3d w Unity/C#. Swiat - las, klimat fable/witcher/fantasy, prosty interfejs menu głownego: start gry, wczytaj, zakoncz.

## Technical Specification
Framework: Unity
Language: C#
Testing strategy: unity tests, component tests, e2e tests
Repository: https://github.com/tsunday/przetaina
CI: GitHub Actions
Deployment: local

## Agentic workflow
1. Coordinator
Agent odpowiedzialny za koordynacje prac agentów nad projektem. Główny punkt kontaktu dla człowieka.

2. Implementator
Agent wprowadzający zmiany w projekcie, zgodnie ze specyfikacją i poleceniem Coordinator agenta.

3. QA Agent
Agent zapewniający weryfikację projektu w oparciu o podaną specyfikację. Utrzymujący testy i pokrycie testowe na poziomie conajmniej 80% kodu.

4. Reviewer
Agent przeglądający otwarte zmiany (Pull Requests), znajdujący błędy i niedociągnięcia w kodzie. Zgłaszający komentarze oraz ewentualnie zatwierdzający zmiany.

5. Threat modeling agent (optional)

## Product Specification
Przeczytaj GameSpec.md

## Uruchomienie lokalne

Dodaj katalog repozytorium do Unity Hub i otwórz go w Unity **6000.3.26f1**. W oknie Project otwórz `Assets/Scenes/Przetaina.unity` i naciśnij **Play**.

Wybierz **Start gry**, aby wejść na leśny trakt. Klawisze **W / ↑** prowadzą w głąb lasu, a **S / ↓** w stronę wsi. Przy dębie, szałasie i brodzie naciśnij **E**, gdy pojawi się podpis czynności. Po podniesieniu dzwonu wróć do dębu, zawieś go i zaczekaj na trzeciego pielgrzyma.

**Esc** i przycisk **Zapisz i wróć** zapisują pozycję i postęp w jednym lokalnym slocie. **Wczytaj** wznawia wyprawę, a po jej ukończeniu pokazuje finał. Starszy zapis odtwarza pozycję i rozpoczyna historię od oględzin haka. **Zakończ** zamyka aplikację lub kończy tryb Play w edytorze.

Aby zbudować aplikację lokalnie, otwórz **File → Build Profiles**, wybierz platformę desktopową z zainstalowanym modułem i kliknij **Build And Run**. Scena startowa znajduje się na liście scen projektu.

## Weryfikacja

W **Window → General → Test Runner** uruchom zestawy **EditMode** i **PlayMode**. EditMode sprawdza ruch, granice ścieżki i kolejność czynności. PlayMode ładuje scenę gry i sprawdza przejście czterech aktów, przerwanie finału oraz odtworzenie stanu po zapisie.

### GitHub Actions

| Zdarzenie | Co sprawdza CI |
| --- | --- |
| Push na dowolną gałąź | EditMode dla każdego przesłanego commita, również przy kilku commitach w jednym pushu. Wyniki w Actions są oznaczone SHA. |
| Otwarcie lub aktualizacja PR do `main` | EditMode i cały zestaw PlayMode na próbnym scaleniu z `main`. |
| Kolejka scalania | Te same testy na wspólnym commicie grupy przygotowanym przez GitHub. |

`Unity merge gate` wymaga pozytywnych wyników obu zestawów i co najmniej 80% pokrycia linii `Przetaina.Runtime` w PlayMode. Brak wyniku testów lub raportu pokrycia powoduje błąd. Raporty można pobrać z sekcji **Artifacts** danego przebiegu.

**Konfiguracja repozytorium**

1. Dla Unity Personal dodaj `UNITY_LICENSE`, `UNITY_EMAIL` i `UNITY_PASSWORD` w **Settings → Secrets and variables → Actions**. [Aktywacja licencji w GameCI](https://game.ci/docs/github/activation/)
2. Opublikuj oba pliki z `.github/workflows/` razem z projektem Unity. Dla PR z forka opiekun może po przeglądzie przenieść zaakceptowany kod na gałąź repozytorium i otworzyć z niej PR, aby uruchomić testy z licencją.
3. W **Settings → Rules → Rulesets → New ruleset → Import a ruleset** zaimportuj [main.json](.github/rulesets/main.json) i zapisz aktywną regułę. Wymaga ona PR, aktualnej bazy i wyniku `Unity merge gate` z GitHub Actions dla wszystkich kontrybutorów, w tym administratorów. W prywatnym repozytorium osobistym ta funkcja wymaga planu GitHub Pro lub wyższego. [Dostępność reguł GitHuba](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/about-rulesets)

Ludzie i agenci pracują na gałęziach i otwierają PR do `main`. Automatyzacja publikująca commity z innego workflow powinna używać tokenu instalacji GitHub App lub PAT, aby push wyzwolił CI. W komunikatach commitów pomijaj dyrektywy takie jak `[skip ci]`, które wyłączają zdarzenia testowe. [Wyzwalanie workflow](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/trigger-a-workflow) · [Pomijanie przebiegów](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/skip-workflow-runs)
