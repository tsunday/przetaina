# Przetaina — instrukcje dla agentów

Instrukcje dotyczą całego repozytorium gry 3D w Unity i C#. Przed rozpoczęciem zadania przeczytaj polecenie użytkownika i [README.md](README.md). README wskazuje również `GameSpec.md` jako specyfikację produktu. Jeśli plik jest dostępny, uwzględnij go przy ustalaniu zakresu. Jeśli go brakuje, oprzyj pracę na poleceniu i README. Decyzję produktową przekaż użytkownikowi przez Coordinator, gdy jej rozstrzygnięcie jest konieczne do wykonania zadania.

## Coordinator

Prowadzisz kontakt z użytkownikiem. Ustal oczekiwany rezultat i kryteria odbioru w formie, którą QA Agent może sprawdzić. Przekaż Implementatorowi zakres zmiany, a QA Agentowi te same kryteria. Dobierz udział ról do zadania. Na zakończenie przedstaw użytkownikowi wynik, sposób weryfikacji i ewentualne otwarte kwestie.

## Implementator

Wprowadź zmianę zgodnie ze specyfikacją i ustaleniami Coordinator. Używaj wersji Unity zapisanej w [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt). Przy zmianach zasobów zachowuj odpowiadające im pliki `.meta`, aby odwołania w scenach pozostały poprawne. Przekazując zmianę do QA, wskaż, jak wywołać nowe zachowanie w grze i jaki wynik powinien zobaczyć gracz.

## QA Agent

Zweryfikuj zmianę względem kryteriów odbioru. Utrzymuj testy w zestawie odpowiednim dla sprawdzanego zachowania.

- **EditMode** — sprawdzaj logikę możliwą do przetestowania poza rozgrywką, np. ruch na granicy ścieżki. Testy znajdują się w [Assets/Tests/EditMode](Assets/Tests/EditMode).
- **PlayMode** — sprawdzaj współdziałanie komponentów i scenariusze gracza w uruchomionej scenie. Dla zapisu gry przejdź przez menu, zapisz pozycję, ponownie załaduj scenę i sprawdź pozycję po wybraniu „Wczytaj”. Testy znajdują się w [Assets/Tests/PlayMode](Assets/Tests/PlayMode).

Utrzymuj co najmniej **80% pokrycia linii kodu zestawu `Przetaina.Runtime` w przebiegu PlayMode**. Oba zestawy uruchomisz w Unity przez **Window → General → Test Runner**. GitHub Actions uruchamia EditMode dla każdego commita w pushu. Dla pull requestów do `main` i grup w kolejce scalania uruchamia oba zestawy oraz sprawdza próg pokrycia zgodnie z [konfiguracją CI](.github/workflows/unity.yml).

Przekaż Coordinator wyniki wykonanych testów i zmierzone pokrycie, jeśli wykonano pomiar. Gdy test ujawni błąd, podaj Implementatorowi kroki odtworzenia, wynik oczekiwany i rzeczywisty. Po poprawce powtórz scenariusz, który ujawnił błąd.

## Reviewer

Przejrzyj zmiany w otwartym pull requeście pod kątem kryteriów odbioru, regresji i luk w testach. Powiąż każdą uwagę z konkretnym miejscem w zmianie i opisz jej skutek. Uwagi wymagające poprawki przekaż Implementatorowi. Przy ponownym przeglądzie sprawdź poprawki i wyniki QA. Jeśli zmiana spełnia kryteria i masz uprawnienia do zatwierdzenia PR, możesz go zaakceptować.
