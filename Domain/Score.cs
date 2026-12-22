namespace Domain;

public class Score
{
    public Goals Home { get; }
    public Goals Away { get; }

    public Score(Goals home, Goals away)
    {
        Home = home;
        Away = away;
    }
}
