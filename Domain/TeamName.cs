namespace Domain;

// TeamName – value object for et lagnavn.
// Passer på regel 1: 2–30 tegn, mellomrom først og sist teller ikke med.
public class TeamName
{
    public string Text { get; }

    private TeamName(string text)
    {
        Text = text;
    }

    public static Result<TeamName> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Result<TeamName>.Fail("Lagnavnet kan ikke være tomt.");
        }

        string trimmed = input.Trim();

        if (trimmed.Length < 2)
        {
            return Result<TeamName>.Fail("Lagnavnet må ha minst 2 tegn.");
        }

        if (trimmed.Length > 30)
        {
            return Result<TeamName>.Fail("Lagnavnet kan ha høyst 30 tegn.");
        }

        if (trimmed.All(char.IsDigit))
        {
            return Result<TeamName>.Fail("Lagnavnet kan ikke bestå av bare tall.");
        }

        return Result<TeamName>.Success(new TeamName(trimmed));
    }

    public bool IsSameAs(TeamName other)
    {
        return string.Equals(Text, other.Text, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        return Text;
    }
}
