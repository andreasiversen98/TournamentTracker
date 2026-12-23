using Domain;

public class MatchDto
{
    public int Number { get; }
    public string Home { get; }
    public string Away { get; }
    public bool IsPlayed { get; }
    public int? HomeGoals { get; }
    public int? AwayGoals { get; }
    public int? PictureSeed { get; }

    public MatchDto(Match match)
    {
        Number = match.Number;
        Home = match.Home.Name.ToString();
        Away = match.Away.Name.ToString();
        IsPlayed = match.IsPlayed;
        HomeGoals = match.Score?.HomeGoals;
        AwayGoals = match.Score?.AwayGoals;
        PictureSeed = match.Score?.PictureSeed;
    }
}
