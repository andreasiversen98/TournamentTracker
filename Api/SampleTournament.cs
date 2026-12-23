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
        AddTeam(tournament, "Bjørn");
        AddTeam(tournament, "Gaupe");
        AddTeam(tournament, "Ørn");
        AddTeam(tournament, "Hare");

        AddMatch(tournament, "Falk", "Elg");
        AddMatch(tournament, "Ulv", "Rev");
        AddMatch(tournament, "Bjørn", "Gaupe");
        AddMatch(tournament, "Ørn", "Hare");
        AddMatch(tournament, "Falk", "Ulv");
        AddMatch(tournament, "Elg", "Rev");
        AddMatch(tournament, "Bjørn", "Ørn");
        AddMatch(tournament, "Gaupe", "Hare");
        AddMatch(tournament, "Rev", "Falk");
        AddMatch(tournament, "Elg", "Ulv");
        AddMatch(tournament, "Hare", "Bjørn");
        AddMatch(tournament, "Ørn", "Gaupe");

        AddResult(tournament, 1, 2, 1);
        AddResult(tournament, 2, 2, 2);
        AddResult(tournament, 3, 1, 3);
        AddResult(tournament, 4, 3, 0);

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

    private static void AddResult(Tournament tournament, int matchNumber, int home, int away)
    {
        Goals homeGoals = Goals.Create(home).Value!;
        Goals awayGoals = Goals.Create(away).Value!;
        tournament.RegisterResult(matchNumber, homeGoals, awayGoals);
    }
}
