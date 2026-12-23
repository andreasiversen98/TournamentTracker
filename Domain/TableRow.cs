namespace Domain;

public class TableRow
{
    public Team Team { get; }
    public int Wins { get; }
    public int Draws { get; }
    public int Losses { get; }
    public int GoalsFor { get; }
    public int GoalsAgainst { get; }

    public string Name => Team.Name.Text;
    public int Played => Wins + Draws + Losses;
    public int GoalDifference => GoalsFor - GoalsAgainst;
    public int Points => Wins * 3 + Draws;

    public TableRow(Team team, int wins, int draws, int losses, int goalsFor, int goalsAgainst)
    {
        Team = team;
        Wins = wins;
        Draws = draws;
        Losses = losses;
        GoalsFor = goalsFor;
        GoalsAgainst = goalsAgainst;
    }
}
