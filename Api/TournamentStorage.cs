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

    public Result<Tournament> Load()
    {
        if (!File.Exists(_path))
        {
            return Result<Tournament>.Success(new Tournament());
        }

        try
        {
            string json = File.ReadAllText(_path);
            SavedTournament? saved = JsonSerializer.Deserialize<SavedTournament>(json, JsonOptions);

            if (saved?.Teams == null || saved.Matches == null)
            {
                return Result<Tournament>.Fail("Fila må ha både teams og matches.");
            }

            return Result<Tournament>.Success(CreateTournament(saved));
        }
        catch (JsonException exception)
        {
            return Result<Tournament>.Fail($"Fila har en skrivefeil ved linje {exception.LineNumber + 1}.");
        }
        catch (InvalidDataException exception)
        {
            return Result<Tournament>.Fail(exception.Message);
        }
    }

    private static Tournament CreateTournament(SavedTournament saved)
    {
        var tournament = new Tournament();

        foreach (string teamName in saved.Teams)
        {
            TeamName name = GetValue(TeamName.Create(teamName));
            GetValue(tournament.AddTeam(name));
        }

        foreach (SavedMatch savedMatch in saved.Matches)
        {
            AddMatch(tournament, savedMatch);
        }

        return tournament;
    }

    private static void AddMatch(Tournament tournament, SavedMatch savedMatch)
    {
        TeamName homeName = GetValue(TeamName.Create(savedMatch.Home));
        TeamName awayName = GetValue(TeamName.Create(savedMatch.Away));
        Match match = GetValue(tournament.AddMatch(homeName, awayName));

        if (savedMatch.HomeGoals == null && savedMatch.AwayGoals == null)
        {
            return;
        }

        if (savedMatch.HomeGoals == null || savedMatch.AwayGoals == null)
        {
            throw new InvalidDataException($"Kamp nummer {match.Number} mangler mål for ett av lagene.");
        }

        Goals homeGoals = GetValue(Goals.Create(savedMatch.HomeGoals.Value));
        Goals awayGoals = GetValue(Goals.Create(savedMatch.AwayGoals.Value));
        GetValue(match.RegisterResult(homeGoals, awayGoals, savedMatch.Seed));
    }

    private static T GetValue<T>(Result<T> result)
    {
        if (!result.IsSuccess)
        {
            throw new InvalidDataException(result.ErrorMessage);
        }

        return result.Value!;
    }

    private static SavedMatch CreateSavedMatch(Match match)
    {
        return new SavedMatch
        {
            Home = match.Home.Name.ToString(),
            Away = match.Away.Name.ToString(),
            HomeGoals = match.Score?.HomeGoals,
            AwayGoals = match.Score?.AwayGoals,
            Seed = match.Score?.Seed
        };
    }
}
