namespace Domain;

public class Score
{
    public Goals Home { get; }
    public Goals Away { get; }
    public int? PictureSeed { get; }

    public int HomeGoals => Home.Number;
    public int AwayGoals => Away.Number;

    public Score(Goals home, Goals away, int? pictureSeed = null)
    {
        Home = home;
        Away = away;
        PictureSeed = pictureSeed;
    }
}
