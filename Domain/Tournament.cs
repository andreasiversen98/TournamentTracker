namespace Domain;

// Tournament – eier alle lagene og alle kampene.
// Passer på regel 2: to lag kan ikke ha samme navn.
// Passer på regel 4: begge lagene i en kamp må være med.
// Passer på regel 5: to lag møtes bare én gang.
// Passer på regel 6: ingen nye lag etter at første kamp er satt opp.
public class Tournament
{
    private readonly List<Team> _teams = new List<Team>();
    private readonly List<Match> _matches = new List<Match>();

    public IReadOnlyList<Team> Teams => _teams.AsReadOnly();
    public IReadOnlyList<Match> Matches => _matches.AsReadOnly();

    public Result<Team> AddTeam(TeamName name)
    {
        if (_matches.Count > 0)
        {
            return Result<Team>.Fail("Kan ikke legge til lag etter at første kamp er satt opp.", "conflict");
        }

        if (FindTeam(name) != null)
        {
            return Result<Team>.Fail($"Lagnavnet {name.Text} er allerede i bruk.", "conflict");
        }

        var team = new Team(name);
        _teams.Add(team);
        return Result<Team>.Success(team);
    }

    public Result<Match> AddMatch(TeamName homeName, TeamName awayName)
    {
        Team? home = FindTeam(homeName);
        if (home == null)
        {
            return Result<Match>.Fail($"Laget {homeName.Text} er ikke med i turneringen.", "notfound");
        }

        Team? away = FindTeam(awayName);
        if (away == null)
        {
            return Result<Match>.Fail($"Laget {awayName.Text} er ikke med i turneringen.", "notfound");
        }

        Result<Match> result = Match.Create(_matches.Count + 1, home, away);
        if (!result.IsSuccess)
        {
            return result;
        }

        if (HaveMatch(home, away))
        {
            return Result<Match>.Fail("Lagene har allerede en kamp mot hverandre.", "conflict");
        }

        _matches.Add(result.Value!);
        return result;
    }

    public Result<Match> RegisterResult(int matchNumber, Goals homeGoals, Goals awayGoals, int? pictureSeed = null)
    {
        Match? match = _matches.Find(m => m.Number == matchNumber);
        if (match == null)
        {
            return Result<Match>.Fail($"Kamp nummer {matchNumber} finnes ikke.", "notfound");
        }

        return match.RegisterResult(homeGoals, awayGoals, pictureSeed);
    }

    public IReadOnlyList<TableRow> GetTable()
    {
        var rows = new List<TableRow>();

        foreach (Team team in _teams)
        {
            rows.Add(CreateRow(team));
        }

        return rows
            .OrderByDescending(row => row.Points)
            .ThenByDescending(row => row.GoalDifference)
            .ThenByDescending(row => row.GoalsFor)
            .ThenBy(row => row.Name)
            .ToList();
    }

    private TableRow CreateRow(Team team)
    {
        int wins = 0;
        int draws = 0;
        int losses = 0;
        int goalsFor = 0;
        int goalsAgainst = 0;

        foreach (Match match in _matches)
        {
            bool isHome = match.Home == team;
            bool isAway = match.Away == team;

            if (match.Score == null || (!isHome && !isAway))
            {
                continue;
            }

            int ownGoals = isHome ? match.Score.HomeGoals : match.Score.AwayGoals;
            int otherGoals = isHome ? match.Score.AwayGoals : match.Score.HomeGoals;

            goalsFor += ownGoals;
            goalsAgainst += otherGoals;

            if (ownGoals > otherGoals)
            {
                wins++;
            }
            else if (ownGoals == otherGoals)
            {
                draws++;
            }
            else
            {
                losses++;
            }
        }

        return new TableRow(team, wins, draws, losses, goalsFor, goalsAgainst);
    }

    private Team? FindTeam(TeamName name)
    {
        return _teams.Find(t => t.Name.IsSameAs(name));
    }

    private bool HaveMatch(Team a, Team b)
    {
        return _matches.Exists(m =>
            (m.Home == a && m.Away == b) ||
            (m.Home == b && m.Away == a));
    }
}
