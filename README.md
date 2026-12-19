# Turnering – et større prosjekt steg for steg

I Clicker-oppgaven passet én klasse på sine egne regler. Nå skal flere klasser samarbeide om reglene. Du lager et program som styrer en turnering med lag, kamper, resultater og tabell.

Prosjektet er frivillig. Hvert steg gir deg noe som virker, så du kan stoppe når du vil.

| Steg | Hva du lager | Det nye |
| --- | --- | --- |
| 0 | En plan for reglene | Bestemme hvem som eier en regel |
| 1 | Lagnavn og lag | Value object og tester fra start |
| 2 | En kamp med resultat | Et objekt som endrer tilstand én gang |
| 3 | Turneringen | En klasse som eier andre objekter |
| 4 | Tabellen | Beregne i stedet for å lagre |
| 5 | Konsollprogram | En klient uten regler |
| 6 | API | Samme regler, ny klient |
| 7 | Nettside | Skjema i view state |
| 8 | Lagring | Data utenfra må også følge reglene |

**Et godt mål:** Steg 0–4 er kjernen. Steg 5–8 er for deg som vil ha noe å vise fram.

## Reglene

1. Et lagnavn har fra og med 2 til og med 30 tegn. Mellomrom først og sist teller ikke med.
2. To lag kan ikke ha samme navn. `Falk` og `falk` regnes som samme navn.
3. Et lag kan ikke møte seg selv.
4. Begge lagene i en kamp må være med i turneringen.
5. To lag møtes bare én gang. `Falk – Elg` og `Elg – Falk` er samme oppgjør.
6. Når den første kampen er satt opp, kan ingen nye lag legges til.
7. Antall mål er et heltall fra og med 0 til og med 99.
8. Et resultat registreres én gang og kan ikke endres etterpå.

**Poeng:** Seier gir 3, uavgjort gir 1 og tap gir 0. Bare kamper med resultat teller.

**Rekkefølgen i tabellen:** flest poeng, så best målforskjell, så flest scorede mål, så lagnavn alfabetisk.

---

## Steg 0 – Planlegg før du koder

Åpne `regler.md` i startkoden, og fyll ut én rad for hver av de åtte reglene: Hvilken klasse passer på regelen, og hva må klassen vite for å kunne sjekke den?

Tegn så klassene du tror du trenger, som bokser med piler mellom dem. Hvem har en liste med hva?

> **Tenk over:** Regel 1 og regel 2 handler begge om lagnavnet. Kan samme klasse passe på begge?

Planen trenger ikke å være riktig. Ta vare på den, for du skal sammenligne med den til slutt. Send den gjerne til meg før du går videre.

---

## Steg 1 – Lagnavn og lag

**Oppsett**

Startkoden har dette klart:

- `Domain` (**Class Library**): Her ligger alle reglene. `Result.cs` fra økt 9 er lagt inn.
- `Checks` (**Console App**): Her tester du reglene. Prosjektet har en referanse til `Domain`.

1. Pakk ut mappa, og åpne `Turnering.slnx`.
2. Sett `Checks` som oppstartsprosjekt, og kjør. Du skal se to linjer som begynner med `OK`.
3. Lag klassene dine i `Domain`. De skal være `public`, ellers finner ikke `Checks` dem.
4. Lag gjerne et Git-repo med en gang, og commit etter hvert steg.

**Krav**

1. Lagnavnet er et value object: privat konstruktør, `static Create` som returnerer `Result<T>`, og en verdi som ikke kan endres.
2. Mellomrom først og sist fjernes.
3. Et ugyldig navn gir et avslag med feilkoden `invalid` og en melding som forklarer hva som er galt. Ingen unntak kastes.
4. Et lag kan ikke lages uten et gyldig lagnavn.
5. `Domain` bruker ikke `Console`, `Results` eller JSON. Det gjelder i alle stegene.

**Skriv disse testene**

| Navn | Forventet |
| --- | --- |
| `"F"` | Avslag |
| `"FK"` | Godtatt |
| 30 tegn | Godtatt |
| 31 tegn | Avslag |
| `"  Falk  "` | Godtatt, og verdien er `"Falk"` |
| `"   "` og `null` | Avslag |

**Slik lager du en test**

En test i denne oppgaven er en linje i `Checks` som sier hva som skal være sant. Programmet skriver `OK` eller `FEIL`. Her er et eksempel med `Clicker`:

```csharp
var clicker = new Clicker(ConsoleKey.T, 1);
clicker.HandleKey(ConsoleKey.T);

Check("Full Clicker sier nei", clicker.HandleKey(ConsoleKey.T) == false);
Check("Antallet er fortsatt 1", clicker.Number == 1);

static void Check(string description, bool isOk)
{
    string status = isOk ? "OK  " : "FEIL";
    Console.WriteLine($"{status} {description}");
}
```

`Check` ligger allerede nederst i `Program.cs` i `Checks`. La hver test lage sine egne objekter. Ikke slett gamle tester når du går videre. Kjør alle etter hver endring, så ser du med en gang om du har ødelagt noe.

> **Tenk over:** Hva vet du sikkert om et lagnavn når du får det som parameter i en annen metode? Hva visste du hvis det var en `string`?

---

## Steg 2 – En kamp med resultat

**Krav**

1. En kamp har et hjemmelag og et bortelag. De bestemmes når kampen lages, og kan ikke byttes ut.
2. Det er ikke mulig å lage en kamp der et lag møter seg selv.
3. En ny kamp har ikke noe resultat. Koden utenfor kan spørre kampen om den er spilt.
4. Et resultat kan registreres én gang. Forsøk nummer to gir et avslag med feilkoden `conflict`.
5. Ugyldige mål gir et avslag med feilkoden `invalid`.
6. Et avslag endrer ingenting.

**Skriv tester for**

- målene -1, 0, 99 og 100
- at en kamp som ender 0–0, regnes som spilt
- at resultatet fortsatt er 2–1 etter et forsøk på å endre det til 5–5

> **Tenk over:** Hvordan skiller du en kamp som ikke er spilt, fra en kamp som endte 0–0? Finnes det en måte der det er umulig å blande dem?

---

## Steg 3 – Turneringen

Nå trenger du en klasse som kjenner alle lagene og alle kampene.

**Krav**

1. Turneringen kan legge til et lag og sette opp en kamp mellom to lag.
2. Hver kamp får et nummer, fra 1 og oppover.
3. Resultatet registreres gjennom turneringen, med kampnummeret.
4. Avslag bruker disse feilkodene:

| Hva som er galt | Feilkode |
| --- | --- |
| Lagnavnet er i bruk | `conflict` |
| Lag legges til etter at første kamp er satt opp | `conflict` |
| Laget eller kampnummeret finnes ikke | `notfound` |
| Et lag møter seg selv | `invalid` |
| Lagene har allerede en kamp mot hverandre | `conflict` |

5. Kode utenfor turneringen kan lese lagene og kampene, men ikke legge til eller fjerne noe utenom reglene.

Skriv minst én test for hver rad i tabellen. Husk å teste `Elg – Falk` når `Falk – Elg` finnes fra før.

> **Prøv å bryte din egen kode:** Skriv en test som henter lista med lag og prøver å tømme den. Er lagene fortsatt med i turneringen etterpå?

<details>
<summary><b>Hint: lista kan leses, men ikke endres</b></summary>

`private set` hindrer at noen bytter ut lista. Hindrer det også `tournament.Teams.Add(...)`? Se på hvordan `Deck` fra økt 4 gir fra seg kortene, eller undersøk `IReadOnlyList<T>` og `AsReadOnly()`.
</details>

> **Tenk over:** Kan noen registrere et resultat direkte på en kamp de har hentet fra turneringen? Er det et problem? Begrunn valget ditt.

---

## Steg 4 – Tabellen

**Krav**

1. Turneringen kan gi deg en tabell. Hver rad har lag, antall spilte kamper, seire, uavgjorte, tap, scorede mål, innslupne mål og poeng.
2. Ingen av tallene lagres. De regnes ut fra kampene hver gang noen spør.
3. Rekkefølgen følger reglene øverst i oppgaven.
4. Lag uten spilte kamper er også med.

**Test med denne turneringen:** Legg til lagene Falk, Elg, Ulv og Rev. Før noen kamp er spilt, skal rekkefølgen være Elg, Falk, Rev, Ulv.

| Nr. | Kamp | Resultat |
| --- | --- | --- |
| 1 | Falk – Elg | 2–1 |
| 2 | Ulv – Rev | 0–0 |
| 3 | Falk – Ulv | 1–1 |
| 4 | Elg – Rev | 3–0 |
| 5 | Rev – Falk | 1–0 |
| 6 | Elg – Ulv | 2–2 |

Regn ut tabellen på papir før du ser på fasiten.

<details>
<summary><b>Fasit</b></summary>

| Lag | Spilt | S | U | T | Mål | Poeng |
| --- | --- | --- | --- | --- | --- | --- |
| Elg | 3 | 1 | 1 | 1 | 6–4 | 4 |
| Falk | 3 | 1 | 1 | 1 | 3–3 | 4 |
| Rev | 3 | 1 | 1 | 1 | 1–3 | 4 |
| Ulv | 3 | 0 | 3 | 0 | 3–3 | 3 |

Tre lag har like mange poeng, så målforskjellen avgjør.
</details>

> **Tenk over:** Hva kunne gått galt hvis hvert lag hadde et felt `Points` som ble økt etter hver kamp?

**Her er kjernen ferdig.** Du har et domene som virker og er testet, uten en eneste `Console.WriteLine`.

---

## Steg 5 – Konsollprogram

Lag prosjektet `ConsoleApp` med en referanse til `Domain`.

**Krav**

1. En meny lar brukeren legge til lag, sette opp kamper, registrere resultater og se tabellen.
2. Får brukeren et avslag, vises meldingen fra `Result<T>`. Programmet krasjer ikke, heller ikke når brukeren skriver bokstaver der det skal stå et tall.
3. Ingen av de åtte reglene sjekkes i `ConsoleApp`.

> **Undersøk:** Endre maksimal lengde på lagnavn fra 30 til 20. Hvor mange filer måtte du endre? Hvilken test skrev `FEIL`? Sett den tilbake.

---

## Steg 6 – API

Lag prosjektet `Api` (**ASP.NET Core Empty**) med en referanse til `Domain`.

| Hva | Endepunkt | Body | Statuskoder |
| --- | --- | --- | --- |
| Hent lagene | `GET /lag` | | 200 |
| Legg til lag | `POST /lag` | `{ "name": "Falk" }` | 204, 400, 409 |
| Hent kampene | `GET /kamper` | | 200 |
| Sett opp kamp | `POST /kamper` | `{ "home": "Falk", "away": "Elg" }` | 204, 400, 404, 409 |
| Registrer resultat | `POST /kamper/{number}/resultat` | `{ "homeGoals": 2, "awayGoals": 1 }` | 204, 400, 404, 409 |
| Hent tabellen | `GET /tabell` | | 200 |

**Krav**

1. Oversettelsen fra feilkode til statuskode står ett sted i koden: `invalid` → 400, `notfound` → 404, `conflict` → 409.
2. Alle svar med data bruker DTO-er.
3. En `.http`-fil har én forespørsel for hvert tilfelle, også feiltilfellene. Den skal kunne kjøres fra toppen rett etter at API-et er startet.

**Prøv** rett etter oppstart, med en tom turnering:

| Forespørsel | Forventet |
| --- | --- |
| `POST /lag` med `Falk`, og så med `Elg` | 204 begge gangene |
| `POST /lag` med `falk` | 409 |
| `POST /lag` med `F` | 400 |
| `POST /kamper` med Falk mot Falk | 400 |
| `POST /kamper` med Falk mot Ulv | 404 |
| `POST /kamper` med Falk mot Elg | 204 |
| `POST /kamper` med Elg mot Falk | 409 |
| `POST /lag` med `Ulv` | 409 |
| `POST /kamper/1/resultat` med `{ }` | 400 |
| `POST /kamper/1/resultat` med 2–1 | 204 |
| `POST /kamper/1/resultat` med 5–5 | 409 |
| `POST /kamper/9/resultat` med 2–1 | 404 |
| `GET /tabell` | 200, Falk først med 3 poeng |

> **Undersøk:** Får du 204 når du sender `{ }` som resultat? Hvilken verdi har en `int` som ikke er sendt med? Hvordan kan DTO-en skille mellom «0 mål» og «ikke oppgitt»?

---

## Steg 7 – Nettside

Lag en nettside i `wwwroot`, på samme måte som for Clicker.

**Krav**

1. Siden viser tabellen, kampene som er spilt, og kampene som gjenstår.
2. Brukeren kan legge til lag, sette opp kamper og registrere resultater.
3. Koden følger emne 2-måten med model, view og controller. Det brukeren skriver i skjemaene, ligger i **view state**.
4. Når API-et sier nei, vises meldingen, og det brukeren skrev, står fortsatt i skjemaet.
5. Nettsiden regner ikke ut poeng eller rekkefølge selv.

> **Undersøk:** Legg til et lag som heter `<b>Falk</b>`. Hva vises på siden? Finn ut hvorfor, og rett det. Se etter `escapeHtml` fra økt 6b.

---

## Steg 8 – Lagring

Turneringen skal overleve en omstart. Lagre den i `turnering.json`.

**Krav**

1. Etter omstart er lag, kamper, resultater og tabell som før.
2. `Domain` vet fortsatt ikke noe om JSON eller filer.
3. Tabellen lagres ikke.
4. Alt som leses fra fila, går gjennom de samme reglene som alt annet. Programmet får aldri en ugyldig turnering, selv om noen har endret fila for hånd.
5. Er fila ugyldig, får brukeren en melding som forklarer hva som er galt. Den ødelagte fila blir ikke overskrevet.

**Prøv å ødelegge fila,** én endring om gangen:

- sett antall mål til -1
- legg inn samme lag to ganger
- la et lag møte seg selv
- slett en `}` midt i fila

<details>
<summary><b>Hint: hvordan bygger du turneringen opp igjen?</b></summary>

Du trenger ikke å gjøre om JSON direkte til en `Tournament`. Les fila inn i enkle DTO-er først. Hvilke metoder har du allerede som legger til lag, kamper og resultater?
</details>

> **Tenk over:** Sammenlign med `clickers.json` i Clicker-prosjektet. Hvilke regler kunne fila omgå der? Hva er annerledes nå?

---

## Vil du ha mer?

- **NUnit:** Når vi har gått gjennom NUnit, kan du gjøre linjene i `Checks` om til ordentlige tester. Hva får du da som sjekkprogrammet ikke gir deg?
- **Kampoppsett:** La turneringen sette opp alle mot alle automatisk. Med 4 lag blir det 6 kamper. Hvor mange blir det med 5?
- **Innbyrdes oppgjør:** Står to lag helt likt, avgjør kampen mellom dem.
- **Sluttspill:** De fire beste går til semifinale. Hva må skje ved uavgjort?
- **SQL Server:** Bytt ut JSON-fila med en database, slik som i økt 8. Hvor mye måtte du endre i `Domain`?

---

## Til slutt

Finn fram planen fra steg 0, og svar kort:

1. Hvilken regel havnet i en annen klasse enn du trodde? Hvorfor?
2. Beskriv ett valg du tok. Hva var alternativet, og hva hadde blitt vanskeligere med det?
3. Hvilken test ga deg mest igjen?
4. Hva ville du gjort annerledes hvis du startet på nytt?

**Jeg kan**

- [ ] Jeg kan begrunne hvilken klasse som skal passe på en regel.
- [ ] Jeg kan lage et value object som ikke kan være ugyldig.
- [ ] Jeg kan la en klasse eie en liste uten at andre kan endre den.
- [ ] Jeg kan beregne data i stedet for å lagre dem, og forklare hvorfor.
- [ ] Jeg kan bruke samme domene i tester, konsoll og API.

**Står du fast?** Skriv hva du prøvde, hva du trodde skulle skje, og hva som skjedde. Ta så en pause, eller send det til meg.
