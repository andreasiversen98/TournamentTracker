using System.Text.Encodings.Web;
using System.Text.Json;
using Domain;

public class TournamentStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _path;

    public TournamentStorage(string path)
    {
        _path = path;
    }

    public void Save(Tournament tournament)
    {
        var saved = new SavedTournament();

        foreach (Team team in tournament.Teams)
        {
            saved.Teams.Add(team.Name.ToString());
        }

        foreach (Match match in tournament.Matches)
        {
            saved.Matches.Add(CreateSavedMatch(match));
        }

        string json = JsonSerializer.Serialize(saved, JsonOptions);
        File.WriteAllText(_path, json);
    }

    private static SavedMatch CreateSavedMatch(Match match)
    {
        return new SavedMatch
        {
            Home = match.Home.Name.ToString(),
            Away = match.Away.Name.ToString(),
            HomeGoals = match.Score?.HomeGoals,
            AwayGoals = match.Score?.AwayGoals
        };
    }
}
