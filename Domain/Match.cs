namespace Domain;

// Match – én kamp mellom et hjemmelag og et bortelag.
// Passer på regel 3: et lag kan ikke møte seg selv.
// Passer på regel 8: et resultat registreres én gang.
// En ny kamp har ikke noe resultat.
public class Match
{
    public int Number { get; }
    public Team Home { get; }
    public Team Away { get; }

    public Score? Score { get; private set; }

    public bool IsPlayed => Score != null;

    private Match(int number, Team home, Team away)
    {
        Number = number;
        Home = home;
        Away = away;
    }

    public static Result<Match> Create(int number, Team home, Team away)
    {
        if (home.Name.IsSameAs(away.Name))
        {
            return Result<Match>.Fail("Et lag kan ikke møte seg selv.");
        }

        return Result<Match>.Success(new Match(number, home, away));
    }

    public Result<Match> RegisterResult(Goals homeGoals, Goals awayGoals, int? pictureSeed = null)
    {
        if (IsPlayed)
        {
            return Result<Match>.Fail("Kampen har allerede et resultat.", "conflict");
        }

        Score = new Score(homeGoals, awayGoals, pictureSeed);
        return Result<Match>.Success(this);
    }
}
