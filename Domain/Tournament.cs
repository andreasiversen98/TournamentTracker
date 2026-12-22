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

        Result<Match> result = Match.Create(home, away);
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

    public Result<Match> RegisterResult(int matchNumber, Goals homeGoals, Goals awayGoals)
    {
        if (matchNumber < 1 || matchNumber > _matches.Count)
        {
            return Result<Match>.Fail($"Kamp nummer {matchNumber} finnes ikke.", "notfound");
        }

        Match match = _matches[matchNumber - 1];
        return match.RegisterResult(homeGoals, awayGoals);
    }

    private Team? FindTeam(TeamName name)
    {
        return _teams.Find(t =>
            string.Equals(t.Name.Text, name.Text, StringComparison.OrdinalIgnoreCase));
    }

    private bool HaveMatch(Team a, Team b)
    {
        return _matches.Exists(m =>
            (m.Home == a && m.Away == b) ||
            (m.Home == b && m.Away == a));
    }
}
