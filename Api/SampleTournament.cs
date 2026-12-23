using Domain;

public static class SampleTournament
{
    public static Tournament Create()
    {
        var tournament = new Tournament();

        AddTeam(tournament, "Falk");
        AddTeam(tournament, "Elg");
        AddTeam(tournament, "Ulv");
        AddTeam(tournament, "Rev");

        AddMatch(tournament, "Falk", "Elg");
        AddMatch(tournament, "Ulv", "Rev");
        AddMatch(tournament, "Falk", "Ulv");
        AddMatch(tournament, "Elg", "Rev");
        AddMatch(tournament, "Rev", "Falk");
        AddMatch(tournament, "Elg", "Ulv");

        return tournament;
    }

    private static void AddTeam(Tournament tournament, string teamName)
    {
        TeamName name = TeamName.Create(teamName).Value!;
        tournament.AddTeam(name);
    }

    private static void AddMatch(Tournament tournament, string home, string away)
    {
        TeamName homeName = TeamName.Create(home).Value!;
        TeamName awayName = TeamName.Create(away).Value!;
        tournament.AddMatch(homeName, awayName);
    }
}
