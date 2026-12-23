using Domain;

public class TableRowDto
{
    public string Team { get; }
    public int Played { get; }
    public int Wins { get; }
    public int Draws { get; }
    public int Losses { get; }
    public int GoalsFor { get; }
    public int GoalsAgainst { get; }
    public int Points { get; }

    public TableRowDto(TableRow row)
    {
        Team = row.Name;
        Played = row.Played;
        Wins = row.Wins;
        Draws = row.Draws;
        Losses = row.Losses;
        GoalsFor = row.GoalsFor;
        GoalsAgainst = row.GoalsAgainst;
        Points = row.Points;
    }
}
