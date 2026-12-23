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
            WriteColored("=== TURNERING ===", ConsoleColor.Magenta);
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

            if (pressed == ConsoleKey.D3)
            {
                message = RegisterResult(tournament);
            }

            if (pressed == ConsoleKey.D4)
            {
                message = SimulateMatch(tournament);
            }

            if (pressed == ConsoleKey.D5)
            {
                ShowTable(tournament);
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

    static string RegisterResult(Tournament tournament)
    {
        Result<int> matchNumber = ReadNumber("Kampnummer: ");
        if (!matchNumber.IsSuccess)
        {
            return matchNumber.ErrorMessage!;
        }

        Result<Goals> homeGoals = ReadGoals("Hjemmemål: ");
        if (!homeGoals.IsSuccess)
        {
            return homeGoals.ErrorMessage!;
        }

        Result<Goals> awayGoals = ReadGoals("Bortemål: ");
        if (!awayGoals.IsSuccess)
        {
            return awayGoals.ErrorMessage!;
        }

        Result<Match> match = tournament.RegisterResult(matchNumber.Value, homeGoals.Value!, awayGoals.Value!);
        if (!match.IsSuccess)
        {
            return match.ErrorMessage!;
        }

        return DescribeResult(match.Value!);
    }

    static string SimulateMatch(Tournament tournament)
    {
        Result<int> matchNumber = ReadNumber("Kampnummer: ");
        if (!matchNumber.IsSuccess)
        {
            return matchNumber.ErrorMessage!;
        }

        Goals homeGoals = Goals.Create(Random.Shared.Next(0, 5)).Value!;
        Goals awayGoals = Goals.Create(Random.Shared.Next(0, 5)).Value!;

        Result<Match> match = tournament.RegisterResult(matchNumber.Value, homeGoals, awayGoals);
        if (!match.IsSuccess)
        {
            return match.ErrorMessage!;
        }

        var animation = new MatchAnimation(match.Value!);
        animation.Play();

        return DescribeResult(match.Value!);
    }

    static Result<Goals> ReadGoals(string label)
    {
        Result<int> number = ReadNumber(label);
        if (!number.IsSuccess)
        {
            return Result<Goals>.Fail(number.ErrorMessage!);
        }

        return Goals.Create(number.Value);
    }

    static Result<int> ReadNumber(string label)
    {
        Console.Write(label);
        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            return Result<int>.Fail("Du må skrive et helt tall.");
        }

        return Result<int>.Success(number);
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
            return;
        }

        int nameWidth = GetNameWidth(tournament);

        foreach (Match match in tournament.Matches)
        {
            string homeName = match.Home.Name.ToString().PadRight(nameWidth);
            string awayName = match.Away.Name.ToString().PadRight(nameWidth);
            string status = match.IsPlayed ? "" : "(ikke spilt)";

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"{match.Number,3}");
            Console.ResetColor();
            Console.WriteLine($"  {homeName}  {DescribeScore(match)}  {awayName}  {status}");
        }
    }

    static int GetNameWidth(Tournament tournament)
    {
        return tournament.Teams.Max(team => team.Name.ToString().Length);
    }

    static string DescribeMatch(Match match)
    {
        return $"{match.Home.Name} - {match.Away.Name}";
    }

    static string DescribeResult(Match match)
    {
        Score score = match.Score!;
        return $"{DescribeMatch(match)} endte {score.HomeGoals}-{score.AwayGoals}.";
    }

    static string DescribeScore(Match match)
    {
        if (match.Score == null)
        {
            return "   -   ";
        }

        return $"{match.Score.HomeGoals,2} - {match.Score.AwayGoals,-2}";
    }

    static void ShowTable(Tournament tournament)
    {
        Console.Clear();
        WriteColored("=== TABELL ===", ConsoleColor.Magenta);
        Console.WriteLine();

        if (tournament.Teams.Count == 0)
        {
            Console.WriteLine("  Ingen lag er lagt til ennå.");
        }
        else
        {
            ShowRows(tournament);
        }

        Console.WriteLine();
        Console.WriteLine("Trykk en tast for å gå tilbake.");
        Console.ReadKey(true);
    }

    static void ShowRows(Tournament tournament)
    {
        int nameWidth = Math.Max(GetNameWidth(tournament), "Lag".Length);
        string teamHeader = "Lag".PadRight(nameWidth);
        WriteColored($"     {teamHeader}   K   S   U   T     Mål   P", ConsoleColor.Green);

        int place = 1;
        foreach (TableRow row in tournament.GetTable())
        {
            string teamName = row.Name.PadRight(nameWidth);
            string goals = $"{row.GoalsFor}-{row.GoalsAgainst}";
            Console.WriteLine($"{place,3}  {teamName} {row.Played,3} {row.Wins,3} {row.Draws,3} {row.Losses,3} {goals,7} {row.Points,3}");
            place++;
        }
    }

    static void ShowMenu()
    {
        WriteColored("MENY", ConsoleColor.Green);
        Console.WriteLine("  [1]   Legg til lag");
        Console.WriteLine("  [2]   Sett opp kamp");
        Console.WriteLine("  [3]   Registrer resultat");
        Console.WriteLine("  [4]   Simuler kamp");
        Console.WriteLine("  [5]   Se tabellen");
        Console.WriteLine("  [Esc] Avslutt");
    }

    static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
