## Continuous Integration

GitHub sam sprawdza kod, gdy ktoś go zmieni (workflow `Build .NET project`).

- **Kiedy działa:** po pushu do `main`, przy Pull Requeście do `main` i ręcznie w Actions.
- **Projekt:** `projekt1.csproj`, .NET `10.0.x`.
- **Co sprawdza:** czy jest projekt i README (skrypt `scripts/check-repository.sh`), potem restore, build, publish i run.
- **Artefakt:** `app-<sha>`, trzymany 7 dni.
- **Logi i artefakty:** zakładka **Actions** → wybrany przebieg.
