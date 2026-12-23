using Domain;

namespace ConsoleApp;

class MatchAnimation
{
    private const int TrackWidth = 31;
    private const int Middle = TrackWidth / 2;

    private readonly Match _match;
    private readonly char[] _track = new char[TrackWidth];
    private int _position;
    private int _homeGoals;
    private int _awayGoals;

    public MatchAnimation(Match match)
    {
        _match = match;
    }

    public void Play()
    {
        Console.CursorVisible = false;
        Console.WriteLine();
        StartFromMiddle();

        foreach (bool isHomeGoal in GetGoalOrder())
        {
            Drift(12);
            MoveToGoal(isHomeGoal);
            StartFromMiddle();
        }

        Drift(20);
        Thread.Sleep(1000);

        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }

        Console.CursorVisible = true;
    }

    private bool[] GetGoalOrder()
    {
        Score score = _match.Score!;
        bool[] goals = new bool[score.HomeGoals + score.AwayGoals];
        Array.Fill(goals, true, 0, score.HomeGoals);
        Random.Shared.Shuffle(goals);
        return goals;
    }

    private void StartFromMiddle()
    {
        Array.Fill(_track, ' ');
        _position = Middle;
    }

    private void Drift(int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            int next = _position + Random.Shared.Next(-3, 4);
            MoveTo(Math.Clamp(next, 1, TrackWidth - 2));
        }
    }

    private void MoveToGoal(bool isHomeGoal)
    {
        int goal = isHomeGoal ? TrackWidth - 1 : 0;
        int direction = isHomeGoal ? 1 : -1;

        while (_position != goal)
        {
            MoveTo(_position + direction);
        }

        if (isHomeGoal)
        {
            _homeGoals++;
        }
        else
        {
            _awayGoals++;
        }

        Draw('*');
        Thread.Sleep(600);
    }

    private void MoveTo(int position)
    {
        _track[_position] = '.';
        _position = position;
        Draw('o');
        Thread.Sleep(50);
    }

    private void Draw(char point)
    {
        string track = new string(_track);

        Console.Write($"\r  {_match.Home.Name}  |{track.Substring(0, _position)}");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(point);
        Console.ResetColor();
        Console.Write($"{track.Substring(_position + 1)}|  {_match.Away.Name}  {_homeGoals} - {_awayGoals}");
    }
}
