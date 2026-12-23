namespace Domain;

public class Score
{
    public Goals Home { get; }
    public Goals Away { get; }
    public int? Seed { get; }

    public int HomeGoals => Home.Number;
    public int AwayGoals => Away.Number;

    public Score(Goals home, Goals away, int? seed = null)
    {
        Home = home;
        Away = away;
        Seed = seed;
    }
}
