namespace Domain;

// Team – ett lag i turneringen.
// Kan ikke lages uten et gyldig lagnavn.
public class Team
{
    public TeamName Name { get; }

    public Team(TeamName name)
    {
        Name = name;
    }
}
