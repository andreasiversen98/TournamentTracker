using Domain;

Result<TeamName> oneChar = TeamName.Create("F");
Check("Navn med 1 tegn sier nei", oneChar.IsSuccess == false);
Check("Avslaget har feilkoden invalid", oneChar.ErrorCode == "invalid");

Result<TeamName> twoChars = TeamName.Create("FK");
Check("Navn med 2 tegn sier ja", twoChars.IsSuccess == true);

Result<TeamName> thirtyChars = TeamName.Create(new string('a', 30));
Check("Navn med 30 tegn sier ja", thirtyChars.IsSuccess == true);

Result<TeamName> thirtyOneChars = TeamName.Create(new string('a', 31));
Check("Navn med 31 tegn sier nei", thirtyOneChars.IsSuccess == false);

Result<TeamName> withSpaces = TeamName.Create("  Falk  ");
Check("Navn med mellomrom rundt sier ja", withSpaces.IsSuccess == true);
Check("Mellomrommene er fjernet", withSpaces.Value?.Text == "Falk");

Result<TeamName> onlySpaces = TeamName.Create("   ");
Check("Navn med bare mellomrom sier nei", onlySpaces.IsSuccess == false);

Result<TeamName> noName = TeamName.Create(null);
Check("null sier nei", noName.IsSuccess == false);

Result<TeamName> name = TeamName.Create("Falk");
var team = new Team(name.Value!);
Check("Laget har navnet det ble laget med", team.Name.Text == "Falk");

static void Check(string description, bool isOk)
{
    string status = isOk ? "OK  " : "FEIL";
    Console.WriteLine($"{status} {description}");
}
