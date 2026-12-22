namespace Domain;

// Team – ett lag i turneringen.
// Har et TeamName. Kan ikke lages uten et gyldig lagnavn.
public class Team
{
    public TeamName Name { get; }

    public Team(TeamName name)
    {
        Name = name;
    }
}
