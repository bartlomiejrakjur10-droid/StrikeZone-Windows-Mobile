STRIKE ZONE 4.0.0 - budowanie w chmurze (GitHub Actions)

1. Załóż darmowe konto na github.com i kliknij "New repository". Nazwa: StrikeZone. Utwórz.
2. Na stronie nowego repozytorium kliknij "uploading an existing file".
3. Rozpakuj ten zip i przeciągnij do okna WSZYSTKO z folderu (łącznie z folderami Assets, Properties i .github).
   Jeśli Windows ukrywa folder .github, włącz w Eksploratorze: Widok > Pokaż > Ukryte elementy.
   Jeśli GitHub nie przyjmie folderu .github: kliknij "Add file > Create new file", w nazwie wpisz
   .github/workflows/build.yml i wklej zawartość pliku build.yml. Potem "Commit changes".
4. Wejdź w zakładkę "Actions". Jeśli pyta o zgodę, kliknij "I understand my workflows, go ahead and enable them".
5. Wybierz po lewej "Build Strike Zone", kliknij "Run workflow" i potwierdź. Czekaj ok. 10-15 minut (zielony znak = sukces).
6. Wejdź w ukończone uruchomienie i na dole, w sekcji "Artifacts", pobierz StrikeZone-ARM (telefony z procesorem ARM),
   StrikeZone-x86 (starsze telefony x86) albo StrikeZone-x64 (komputer).
   W środku jest plik .appx, folder Dependencies i certyfikat StrikeZone.cer.
7. Jeśli dostaniesz czerwony znak (błąd), kliknij ten krok i wyślij mi jego tekst.
