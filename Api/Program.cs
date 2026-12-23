using Domain;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var tournament = new Tournament();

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

    return Results.NoContent();
});

app.Run();

static IResult ToHttpError<T>(Result<T> result)
{
    return result.ErrorCode switch
    {
        "notfound" => Results.NotFound(result.ErrorMessage),
        "conflict" => Results.Conflict(result.ErrorMessage),
        _ => Results.BadRequest(result.ErrorMessage)
    };
}
