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
            WriteColored("=== TURNERING ===", ConsoleColor.Cyan);
            Console.WriteLine();
            ShowTeams(tournament);
            Console.WriteLine();
            ShowMatches(tournament);
            Console.WriteLine();
            ShowMenu();
            Console.WriteLine();
            WriteColored(message, ConsoleColor.Yellow);

            ConsoleKey pressed = Console.ReadKey(true).Key;
            message = "";

            if (pressed == ConsoleKey.D1)
            {
                message = AddTeam(tournament);
            }

            if (pressed == ConsoleKey.D2)
            {
                message = AddMatch(tournament);
            }

            if (pressed == ConsoleKey.Escape)
            {
                break;
            }
        }
    }

    static string AddTeam(Tournament tournament)
    {
        Result<TeamName> name = ReadTeamName("Lagnavn: ");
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

    static string AddMatch(Tournament tournament)
    {
        Result<TeamName> homeName = ReadTeamName("Hjemmelag: ");
        if (!homeName.IsSuccess)
        {
            return homeName.ErrorMessage!;
        }

        Result<TeamName> awayName = ReadTeamName("Bortelag: ");
        if (!awayName.IsSuccess)
        {
            return awayName.ErrorMessage!;
        }

        Result<Match> match = tournament.AddMatch(homeName.Value!, awayName.Value!);
        if (!match.IsSuccess)
        {
            return match.ErrorMessage!;
        }

        return $"{DescribeMatch(match.Value!)} er satt opp.";
    }

    static Result<TeamName> ReadTeamName(string label)
    {
        Console.Write(label);
        return TeamName.Create(Console.ReadLine());
    }

    static void ShowTeams(Tournament tournament)
    {
        WriteColored($"LAG ({tournament.Teams.Count})", ConsoleColor.Green);

        if (tournament.Teams.Count == 0)
        {
            Console.WriteLine("  Ingen lag er lagt til ennå.");
        }

        foreach (Team team in tournament.Teams)
        {
            Console.WriteLine($"  {team.Name}");
        }
    }

    static void ShowMatches(Tournament tournament)
    {
        WriteColored($"KAMPER ({tournament.Matches.Count})", ConsoleColor.Green);

        if (tournament.Matches.Count == 0)
        {
            Console.WriteLine("  Ingen kamper er satt opp ennå.");
        }

        foreach (Match match in tournament.Matches)
        {
            Console.WriteLine($"  {match.Number}  {DescribeMatch(match)}");
        }
    }

    static string DescribeMatch(Match match)
    {
        return $"{match.Home.Name} - {match.Away.Name}";
    }

    static void ShowMenu()
    {
        WriteColored("MENY", ConsoleColor.Green);
        Console.WriteLine("  [1]   Legg til lag");
        Console.WriteLine("  [2]   Sett opp kamp");
        Console.WriteLine("  [Esc] Avslutt");
    }

    static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
