using Domain;

namespace ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        var tournament = new Tournament();
        string message = "";

        while (true)
        {
            Console.Clear();
            ShowTeams(tournament);
            Console.WriteLine();
            Console.WriteLine("1    Legg til lag");
            Console.WriteLine("Esc  Avslutt");
            Console.WriteLine();
            Console.WriteLine(message);

            ConsoleKey pressed = Console.ReadKey(true).Key;
            message = "";

            if (pressed == ConsoleKey.D1)
            {
                message = AddTeam(tournament);
            }

            if (pressed == ConsoleKey.Escape)
            {
                break;
            }
        }
    }

    static string AddTeam(Tournament tournament)
    {
        Console.Write("Lagnavn: ");
        Result<TeamName> name = TeamName.Create(Console.ReadLine());
        if (!name.IsSuccess)
        {
            return name.ErrorMessage!;
        }

        Result<Team> team = tournament.AddTeam(name.Value!);
        if (!team.IsSuccess)
        {
            return team.ErrorMessage!;
        }

        return $"{name.Value} er lagt til.";
    }

    static void ShowTeams(Tournament tournament)
    {
        Console.WriteLine("Lag:");

        if (tournament.Teams.Count == 0)
        {
            Console.WriteLine("Ingen lag er lagt til ennå.");
        }

        foreach (Team team in tournament.Teams)
        {
            Console.WriteLine(team.Name);
        }
    }
}
