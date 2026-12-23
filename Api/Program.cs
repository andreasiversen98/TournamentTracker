using Domain;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = file => file.Context.Response.Headers.CacheControl = "no-cache"
});

bool isSample = args.Contains("--sample");
var storage = new TournamentStorage(Path.Combine(app.Environment.ContentRootPath, "tournament.json"));

Result<Tournament> loaded = isSample
    ? Result<Tournament>.Success(SampleTournament.Create())
    : storage.Load();

if (!loaded.IsSuccess)
{
    Console.WriteLine($"Kunne ikke lese tournament.json: {loaded.ErrorMessage}");
    return;
}

Tournament tournament = loaded.Value!;

app.MapDelete("/tournament", () =>
{
    tournament = new Tournament();
    SaveTournament();
    return Results.NoContent();
});

app.MapGet("/teams", () =>
{
    var teams = new List<TeamDto>();
    foreach (Team team in tournament.Teams)
    {
        teams.Add(new TeamDto(team));
    }

    return teams;
});

app.MapPost("/teams", (CreateTeamRequest request) =>
{
    Result<TeamName> name = TeamName.Create(request.Name);
    if (!name.IsSuccess)
    {
        return ToHttpError(name);
    }

    Result<Team> team = tournament.AddTeam(name.Value!);
    if (!team.IsSuccess)
    {
        return ToHttpError(team);
    }

    SaveTournament();
    return Results.NoContent();
});

app.MapGet("/matches", () =>
{
    var matches = new List<MatchDto>();
    foreach (Match match in tournament.Matches)
    {
        matches.Add(new MatchDto(match));
    }

    return matches;
});

app.MapPost("/matches", (CreateMatchRequest request) =>
{
    Result<TeamName> homeName = TeamName.Create(request.Home);
    if (!homeName.IsSuccess)
    {
        return ToHttpError(homeName);
    }

    Result<TeamName> awayName = TeamName.Create(request.Away);
    if (!awayName.IsSuccess)
    {
        return ToHttpError(awayName);
    }

    Result<Match> match = tournament.AddMatch(homeName.Value!, awayName.Value!);
    if (!match.IsSuccess)
    {
        return ToHttpError(match);
    }

    SaveTournament();
    return Results.NoContent();
});

app.MapPost("/matches/{number}/result", (int number, RegisterResultRequest request) =>
{
    if (request.HomeGoals == null || request.AwayGoals == null)
    {
        return Results.BadRequest("Du må oppgi mål for begge lagene.");
    }

    Result<Goals> homeGoals = Goals.Create(request.HomeGoals.Value);
    if (!homeGoals.IsSuccess)
    {
        return ToHttpError(homeGoals);
    }

    Result<Goals> awayGoals = Goals.Create(request.AwayGoals.Value);
    if (!awayGoals.IsSuccess)
    {
        return ToHttpError(awayGoals);
    }

    Result<Match> match = tournament.RegisterResult(number, homeGoals.Value!, awayGoals.Value!, request.PictureSeed);
    if (!match.IsSuccess)
    {
        return ToHttpError(match);
    }

    SaveTournament();
    return Results.NoContent();
});

app.MapGet("/table", () =>
{
    var rows = new List<TableRowDto>();
    foreach (TableRow row in tournament.GetTable())
    {
        rows.Add(new TableRowDto(row));
    }

    return rows;
});

app.Run();

void SaveTournament()
{
    if (!isSample)
    {
        storage.Save(tournament);
    }
}

static IResult ToHttpError<T>(Result<T> result)
{
    return result.ErrorCode switch
    {
        "notfound" => Results.NotFound(result.ErrorMessage),
        "conflict" => Results.Conflict(result.ErrorMessage),
        _ => Results.BadRequest(result.ErrorMessage)
    };
}
