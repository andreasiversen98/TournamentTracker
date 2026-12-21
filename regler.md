# Plan for reglene

Fyll ut tabellen før du koder. Den trenger ikke å være riktig. Du skal sammenligne med den til slutt.

| Regel | Hvilken klasse passer på den? | Hva må klassen vite for å kunne sjekke? |
| --- | --- | --- |
| 1. Lagnavn har 2–30 tegn | `TeamName` (value object) | Bare selve navnet |
| 2. To lag kan ikke ha samme navn | `Tournament` | Navnene på alle lagene som allerede er med |
| 3. Et lag kan ikke møte seg selv | `Match` | Hjemmelaget og bortelaget i denne kampen |
| 4. Begge lagene må være med i turneringen | `Tournament` | Alle lagene i turneringen |
| 5. To lag møtes bare én gang | `Tournament` | Alle kampene som er satt opp (i begge retninger) |
| 6. Ingen nye lag etter at første kamp er satt opp | `Tournament` | Om det finnes minst én kamp |
| 7. Antall mål er 0–99 | `Goals` (value object) | Bare selve tallet |
| 8. Et resultat registreres én gang | `Match` | Om kampen allerede har et resultat |

## Klassene jeg tror jeg trenger

![Klasseplan](klasseplan.svg)

## Det jeg er usikker på

- Når holder det å se på verdien, og når må objektet sjekke regelen?
- Idé til senere: påmelding der en admin må godkjenne lagene.
- Idé til senere: kampene spilles live i 1 minutt med tilfeldige mål. Hvor skal tilfeldigheten og klokka ligge, når domenet skal kunne testes? Og hva skjer med regel 8 når resultatet endres underveis?
