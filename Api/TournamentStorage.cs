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

        string json = JsonSerializer.Serialize(saved, JsonOptions);
        File.WriteAllText(_path, json);
    }
}
