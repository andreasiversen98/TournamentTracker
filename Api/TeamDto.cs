using Domain;

public class TeamDto
{
    public string Name { get; }

    public TeamDto(Team team)
    {
        Name = team.Name.ToString();
    }
}
