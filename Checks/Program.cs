using Domain;

Result<TeamName> oneChar = TeamName.Create("F");
Check("Navn med 1 tegn sier nei", oneChar.IsSuccess == false);
Check("Avslaget har feilkoden invalid", oneChar.ErrorCode == "invalid");

Result<TeamName> twoChars = TeamName.Create("FK");
Check("Navn med 2 tegn sier ja", twoChars.IsSuccess == true);

Result<TeamName> thirtyChars = TeamName.Create(new string('a', 30));
Check("Navn med 30 tegn sier ja", thirtyChars.IsSuccess == true);

Result<TeamName> thirtyOneChars = TeamName.Create(new string('a', 31));
Check("Navn med 31 tegn sier nei", thirtyOneChars.IsSuccess == false);

Result<TeamName> withSpaces = TeamName.Create("  Falk  ");
Check("Navn med mellomrom rundt sier ja", withSpaces.IsSuccess == true);
Check("Mellomrommene er fjernet", withSpaces.Value?.Text == "Falk");

Result<TeamName> onlySpaces = TeamName.Create("   ");
Check("Navn med bare mellomrom sier nei", onlySpaces.IsSuccess == false);

Result<TeamName> noName = TeamName.Create(null);
Check("null sier nei", noName.IsSuccess == false);

Result<TeamName> onlyDigits = TeamName.Create("123");
Check("Navn med bare tall sier nei", onlyDigits.IsSuccess == false);
Check("Navn med bare tall gir invalid", onlyDigits.ErrorCode == "invalid");

Result<TeamName> lettersAndDigits = TeamName.Create("Gaupe 07");
Check("Navn med bokstaver og tall sier ja", lettersAndDigits.IsSuccess == true);

Result<TeamName> name = TeamName.Create("Falk");
var team = new Team(name.Value!);
Check("Laget har navnet det ble laget med", team.Name.Text == "Falk");

Result<Goals> minusOne = Goals.Create(-1);
Check("-1 mål sier nei", minusOne.IsSuccess == false);
Check("Avslaget har feilkoden invalid", minusOne.ErrorCode == "invalid");

Result<Goals> zero = Goals.Create(0);
Check("0 mål sier ja", zero.IsSuccess == true);

Result<Goals> ninetyNine = Goals.Create(99);
Check("99 mål sier ja", ninetyNine.IsSuccess == true);

Result<Goals> hundred = Goals.Create(100);
Check("100 mål sier nei", hundred.IsSuccess == false);

Result<Match> newMatch = Match.Create(1, MakeTeam("Falk"), MakeTeam("Elg"));
Check("En kamp mellom to lag sier ja", newMatch.IsSuccess == true);
Check("En ny kamp er ikke spilt", newMatch.Value!.IsPlayed == false);

Result<Match> selfMatch = Match.Create(1, MakeTeam("Falk"), MakeTeam("Falk"));
Check("Et lag som møter seg selv sier nei", selfMatch.IsSuccess == false);
Check("Avslaget har feilkoden invalid", selfMatch.ErrorCode == "invalid");

Result<Match> sameNameMatch = Match.Create(1, MakeTeam("Falk"), MakeTeam("falk"));
Check("Falk mot falk sier nei", sameNameMatch.IsSuccess == false);

var drawMatch = Match.Create(1, MakeTeam("Falk"), MakeTeam("Elg")).Value!;
drawMatch.RegisterResult(Goals.Create(0).Value!, Goals.Create(0).Value!);
Check("En kamp som endte 0–0 er spilt", drawMatch.IsPlayed == true);

var match = Match.Create(1, MakeTeam("Falk"), MakeTeam("Elg")).Value!;
match.RegisterResult(Goals.Create(2).Value!, Goals.Create(1).Value!);
Result<Match> secondResult = match.RegisterResult(Goals.Create(5).Value!, Goals.Create(5).Value!);
Check("Et nytt resultat sier nei", secondResult.IsSuccess == false);
Check("Avslaget har feilkoden conflict", secondResult.ErrorCode == "conflict");
Check("Resultatet er fortsatt 2–1", match.Score!.HomeGoals == 2 && match.Score.AwayGoals == 1);

var teamTournament = new Tournament();
teamTournament.AddTeam(MakeName("Falk"));
Result<Team> sameName = teamTournament.AddTeam(MakeName("falk"));
Check("Lagnavn i bruk gir conflict", sameName.ErrorCode == "conflict");
Check("Laget med opptatt navn ble ikke lagt til", teamTournament.Teams.Count == 1);

Tournament startedTournament = MakeTournament("Falk", "Elg");
startedTournament.AddMatch(MakeName("Falk"), MakeName("Elg"));
Result<Team> lateTeam = startedTournament.AddTeam(MakeName("Ulv"));
Check("Nytt lag etter første kamp gir conflict", lateTeam.ErrorCode == "conflict");
Check("Det sene laget ble ikke lagt til", startedTournament.Teams.Count == 2);

Tournament matchTournament = MakeTournament("Falk", "Elg", "Ulv");
Result<Match> unknownHome = matchTournament.AddMatch(MakeName("Rev"), MakeName("Falk"));
Check("Ukjent hjemmelag gir notfound", unknownHome.ErrorCode == "notfound");

Result<Match> unknownAway = matchTournament.AddMatch(MakeName("Falk"), MakeName("Rev"));
Check("Ukjent bortelag gir notfound", unknownAway.ErrorCode == "notfound");

Result<Match> againstItself = matchTournament.AddMatch(MakeName("Falk"), MakeName("Falk"));
Check("Lag mot seg selv i turneringen gir invalid", againstItself.ErrorCode == "invalid");
Check("Avviste kamper ble ikke lagt til", matchTournament.Matches.Count == 0);

Result<Match> firstMatch = matchTournament.AddMatch(MakeName("Falk"), MakeName("Elg"));
Check("Første kamp får nummer 1", firstMatch.Value?.Number == 1);

Result<Match> sameMatch = matchTournament.AddMatch(MakeName("Falk"), MakeName("Elg"));
Check("Falk – Elg to ganger gir conflict", sameMatch.ErrorCode == "conflict");

Result<Match> reversedMatch = matchTournament.AddMatch(MakeName("Elg"), MakeName("Falk"));
Check("Elg – Falk etter Falk – Elg gir conflict", reversedMatch.ErrorCode == "conflict");

Result<Match> nextMatch = matchTournament.AddMatch(MakeName("Ulv"), MakeName("Falk"));
Check("Avslag bruker ikke opp kampnummer", nextMatch.Value?.Number == 2);

Tournament resultTournament = MakeTournament("Falk", "Elg");
resultTournament.AddMatch(MakeName("Falk"), MakeName("Elg"));
Result<Match> unknownMatch = resultTournament.RegisterResult(9, MakeGoals(2), MakeGoals(1));
Check("Ukjent kampnummer gir notfound", unknownMatch.ErrorCode == "notfound");

Result<Match> registered = resultTournament.RegisterResult(1, MakeGoals(2), MakeGoals(1));
Check("Resultat på kamp 1 sier ja", registered.IsSuccess == true);
Check("Kamp 1 i turneringen er spilt", resultTournament.Matches[0].IsPlayed == true);

Result<Match> registeredAgain = resultTournament.RegisterResult(1, MakeGoals(5), MakeGoals(5));
Check("Nytt resultat på kamp 1 gir conflict", registeredAgain.ErrorCode == "conflict");

Tournament lockedTournament = MakeTournament("Falk", "Elg");
try
{
    ((IList<Team>)lockedTournament.Teams).Clear();
}
catch (NotSupportedException)
{
}
Check("Lagene er med etter forsøk på å tømme lista", lockedTournament.Teams.Count == 2);

Tournament roundRobinTournament = MakeTournament("Falk", "Elg", "Ulv", "Rev");
Check("Tabellen er alfabetisk før første kamp", GetOrder(roundRobinTournament) == "Elg, Falk, Rev, Ulv");
Check("Lag uten kamper har spilt 0", roundRobinTournament.GetTable().All(row => row.Played == 0));

PlayMatch(roundRobinTournament, "Falk", "Elg", 2, 1);
PlayMatch(roundRobinTournament, "Ulv", "Rev", 0, 0);
PlayMatch(roundRobinTournament, "Falk", "Ulv", 1, 1);
PlayMatch(roundRobinTournament, "Elg", "Rev", 3, 0);
PlayMatch(roundRobinTournament, "Rev", "Falk", 1, 0);
PlayMatch(roundRobinTournament, "Elg", "Ulv", 2, 2);

IReadOnlyList<TableRow> table = roundRobinTournament.GetTable();
Check("Rekkefølgen stemmer med fasiten", GetOrder(roundRobinTournament) == "Elg, Falk, Rev, Ulv");
Check("Raden til Elg stemmer", HasNumbers(table[0], 3, 1, 1, 1, 6, 4, 4));
Check("Raden til Falk stemmer", HasNumbers(table[1], 3, 1, 1, 1, 3, 3, 4));
Check("Raden til Rev stemmer", HasNumbers(table[2], 3, 1, 1, 1, 1, 3, 4));
Check("Raden til Ulv stemmer", HasNumbers(table[3], 3, 0, 3, 0, 3, 3, 3));

Tournament pointsTournament = MakeTournament("Falk", "Elg", "Ulv", "Rev");
PlayMatch(pointsTournament, "Ulv", "Rev", 1, 0);
PlayMatch(pointsTournament, "Ulv", "Elg", 1, 0);
PlayMatch(pointsTournament, "Falk", "Rev", 5, 0);
Check("Poeng går foran målforskjell", GetOrder(pointsTournament) == "Ulv, Falk, Elg, Rev");

Tournament differenceTournament = MakeTournament("Falk", "Elg", "Ulv", "Rev");
PlayMatch(differenceTournament, "Ulv", "Rev", 2, 0);
PlayMatch(differenceTournament, "Falk", "Elg", 3, 2);
Check("Målforskjell går foran scorede mål", GetOrder(differenceTournament) == "Ulv, Falk, Elg, Rev");

Tournament goalsTournament = MakeTournament("Falk", "Elg", "Ulv", "Rev");
PlayMatch(goalsTournament, "Ulv", "Rev", 3, 2);
PlayMatch(goalsTournament, "Elg", "Falk", 1, 0);
Check("Scorede mål går foran navn", GetOrder(goalsTournament) == "Ulv, Elg, Rev, Falk");

Tournament unplayedTournament = MakeTournament("Falk", "Elg");
unplayedTournament.AddMatch(MakeName("Falk"), MakeName("Elg"));
Check("Kamp uten resultat teller ikke", unplayedTournament.GetTable().All(row => row.Played == 0));

static TeamName MakeName(string teamName)
{
    return TeamName.Create(teamName).Value!;
}

static Goals MakeGoals(int number)
{
    return Goals.Create(number).Value!;
}

static Tournament MakeTournament(params string[] teamNames)
{
    var tournament = new Tournament();

    foreach (string teamName in teamNames)
    {
        tournament.AddTeam(MakeName(teamName));
    }

    return tournament;
}

static void PlayMatch(Tournament tournament, string home, string away, int homeGoals, int awayGoals)
{
    Match match = tournament.AddMatch(MakeName(home), MakeName(away)).Value!;
    tournament.RegisterResult(match.Number, MakeGoals(homeGoals), MakeGoals(awayGoals));
}

static string GetOrder(Tournament tournament)
{
    return string.Join(", ", tournament.GetTable().Select(row => row.Name));
}

static bool HasNumbers(TableRow row, int played, int wins, int draws, int losses, int goalsFor, int goalsAgainst, int points)
{
    return row.Played == played
        && row.Wins == wins
        && row.Draws == draws
        && row.Losses == losses
        && row.GoalsFor == goalsFor
        && row.GoalsAgainst == goalsAgainst
        && row.Points == points;
}

static Team MakeTeam(string teamName)
{
    return new Team(TeamName.Create(teamName).Value!);
}

static void Check(string description, bool isOk)
{
    string status = isOk ? "OK  " : "FEIL";
    Console.WriteLine($"{status} {description}");
}
