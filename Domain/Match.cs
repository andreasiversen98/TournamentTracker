namespace Domain;

// Match – én kamp mellom et hjemmelag og et bortelag.
// Passer på regel 3: et lag kan ikke møte seg selv.
// Passer på regel 8: et resultat registreres én gang.
// En ny kamp har ikke noe resultat.
public class Match
{
    public Team Home { get; }
    public Team Away { get; }

    public Goals? HomeGoals { get; private set; }
    public Goals? AwayGoals { get; private set; }

    public bool IsPlayed => HomeGoals != null;

    private Match(Team home, Team away)
    {
        Home = home;
        Away = away;
    }

    public static Result<Match> Create(Team home, Team away)
    {
        bool sameTeam = string.Equals(
            home.Name.Text, away.Name.Text, StringComparison.OrdinalIgnoreCase);

        if (sameTeam)
        {
            return Result<Match>.Fail("Et lag kan ikke møte seg selv.");
        }

        return Result<Match>.Success(new Match(home, away));
    }

    public Result<Match> RegisterResult(Goals homeGoals, Goals awayGoals)
    {
        if (IsPlayed)
        {
            return Result<Match>.Fail("Kampen har allerede et resultat.", "conflict");
        }

        HomeGoals = homeGoals;
        AwayGoals = awayGoals;
        return Result<Match>.Success(this);
    }
}
