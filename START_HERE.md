# PrintMind AI — start tutaj

Pakiet dokumentacji do rozpoczęcia projektu portfolio w Codexie. Nie zawiera jeszcze kodu aplikacji, kluczy API ani gotowego repozytorium.

## Uruchomienie na Windowsie

1. Utwórz folder, np. `C:\Projects\PrintMindAI`.
2. Rozpakuj zawartość ZIP bezpośrednio do niego. Plik `AGENTS.md` powinien znajdować się w katalogu głównym, a nie w dodatkowym podfolderze.
3. Otwórz Codex i dodaj lokalny projekt, wskazując ten katalog. Na początku pozostaw tryb akceptacji działań.
4. Wklej treść pliku `FIRST_PROMPT.txt` jako pierwszą wiadomość.
5. Przejrzyj plan i odpowiedz na pytania agenta. Dopiero po zatwierdzeniu etapu przygotowawczego poproś o utworzenie solucji.
6. Zainicjuj Git i utwórz repozytorium GitHub, gdy będziesz gotowa. Nie dodawaj sekretów ani rzeczywistych danych osobowych do repozytorium.

Przed rozpoczęciem implementacji sprawdź dostępność Git, .NET SDK, Node.js/npm oraz Dockera (jeśli chcesz używać kontenerów). Agent powinien dobrać aktualnie wspierane wersje po sprawdzeniu środowiska i udokumentować wybór.

## Jak korzystać z dokumentacji

| Plik | Przeznaczenie |
|---|---|
| AGENTS.md | Stałe zasady dla agentów kodujących |
| FIRST_PROMPT.txt | Gotowe polecenie rozpoczynające pracę |
| README.md | Roboczy opis portfolio |
| docs/PROJECT_BRIEF.md | Wizja produktu i zakres wersji |
| docs/REQUIREMENTS.md | Wymagania i kryteria akceptacji |
| docs/ARCHITECTURE.md | Proponowana architektura, dane i API |
| docs/ROADMAP.md | Harmonogram i bramki jakości |
| docs/BACKLOG.md | Backlog gotowy do przeniesienia do GitHub Issues |
| docs/AI_EVALUATION.md | Plan oceny jakości AI |
| docs/AI_DEVELOPMENT_LOG.md | Dziennik rzeczywistej pracy człowieka i AI |
| docs/decisions/000-template.md | Szablon decyzji architektonicznej |

## Codzienna praca

Wybierz jedno zadanie z backlogu i użyj polecenia:

> Pracuj nad zadaniem PM-XXX z docs/BACKLOG.md. Przeczytaj AGENTS.md i wymagania. Najpierw przedstaw plan oraz kryteria akceptacji. Po mojej akceptacji zaimplementuj zadanie, uruchom właściwe testy i podsumuj zmiany oraz ograniczenia. Nie wykonuj niepowiązanych zmian.

Zapisuj istotne decyzje w docs/decisions oraz aktualizuj backlog. Możesz planować tutaj, a implementować w Codexie — dokumentacja i Git łączą oba procesy.

## Ważne ustalenia

- Angielski interfejs i dokumentacja techniczna do portfolio; rozmowy z agentem mogą być po polsku.
- Najważniejsze funkcje AI to Creator Studio i Print Doctor, wspierane przez zarządzanie projektami, filamentami i kosztami.
- MakerWorld w pierwszej wersji: link, ręczny import danych i legalnie pobranych plików. Automatyczna synchronizacja nie jest obiecana i wymaga sprawdzenia aktualnej dokumentacji, regulaminu oraz uprawnień.
- Proponowany harmonogram 8 tygodni przy 10–15 h tygodniowo jest orientacyjny. Priorytetem jest mniejsze, naprawdę działające MVP.
- Wybory techniczne poza uzgodnionym stackiem oraz szczegółowy model domenowy są propozycjami do zatwierdzenia, nie zamkniętymi decyzjami.

Stan pakietu: dokumentacja startowa. Żaden kod, test ani integracja nie został jeszcze zaimplementowany ani uruchomiony.
